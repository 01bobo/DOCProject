using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Text;

namespace DOC_Project.PointerScanner;

public sealed class DumpAnalyzer
{
    private const int DetailCap = 4000;

    // Reference-kind bit flags (Stage 2). A single address can be reached several ways.
    private const byte RefAbsRead = 1;
    private const byte RefAbsWrite = 2;
    private const byte RefAbsCall = 4;
    private const byte RefAbsJmp = 8;
    private const byte RefImmLoad = 16;
    private const byte RefRelCall = 32;
    private const byte RefRelJmp = 64;

    private static readonly string[] Registers =
        ["EAX", "ECX", "EDX", "EBX", "ESP", "EBP", "ESI", "EDI"];

    private sealed class RefAgg
    {
        public int Count;
        public uint FirstOffset;
        public byte Kinds;
    }

    public IReadOnlyList<DumpFileInfo> ListDumps(string dumpDirectory)
    {
        if (!Directory.Exists(dumpDirectory)) return [];
        return Directory.GetFiles(dumpDirectory, "*", SearchOption.AllDirectories)
            .Select(path => new FileInfo(path))
            .Where(file => file.Length > 0)
            .OrderByDescending(file => file.LastWriteTimeUtc)
            .Select(file => new DumpFileInfo(
                file.Name,
                file.FullName,
                file.Length,
                file.LastWriteTime))
            .ToArray();
    }

    public DumpAnalysisResult Analyze(string dumpPath)
    {
        FileInfo file = new(dumpPath);
        if (!file.Exists) throw new FileNotFoundException("Dump dosyası bulunamadı.", dumpPath);

        byte[] data = File.ReadAllBytes(file.FullName);
        var warnings = new List<string>();
        var sections = new List<PeSectionInfo>();
        ushort machine = 0;
        uint imageBase = 0;
        uint sizeOfImage = 0;
        bool isPe = data.Length > 0x40 && data[0] == 'M' && data[1] == 'Z';
        string fileType = isPe ? "PE/MZ executable image" : "Raw memory dump or unknown";

        if (isPe)
        {
            try
            {
                ParsePe(data, sections, out machine, out imageBase, out sizeOfImage);
            }
            catch (Exception ex)
            {
                warnings.Add("PE başlığı kısmen okunabildi: " + ex.Message);
            }
        }
        else
        {
            warnings.Add("Dosya PE başlığı taşımıyor; raw dump gibi ele alınacak.");
        }

        if (imageBase == 0) imageBase = 0x00400000;

        // Stage 1: load the IDA symbol table that ships beside the dump.
        SymbolIndex symbols = SymbolIndex.LoadForImage(file.FullName);

        // Stage 2: single pass that understands code/data/immediate/relative references.
        var scan = ScanReferences(data, sections, imageBase, sizeOfImage, symbols);

        IReadOnlyList<PointerCandidate> candidates = BuildCandidateList(scan, symbols);
        IReadOnlyList<AddressReferenceSummary> addressSummary = BuildAddressReferenceSummary(scan.Aggregates, symbols);
        IReadOnlyList<MigrationValidation> migrationValidations = ValidateMigrations(scan.Aggregates, symbols, warnings);
        IReadOnlyList<TopReferencedAddress> topReferenced = BuildTopReferenced(scan.Aggregates, symbols);
        IReadOnlyList<StringReference> referencedStrings = ExtractReferencedStrings(data, sections, imageBase, scan.Aggregates, symbols);
        IReadOnlyList<string> hints = referencedStrings.Count > 0
            ? referencedStrings.Take(40).Select(s => $"{s.Text}  @VA=0x{s.Va:X}  xref={s.XrefCount}{(s.Symbol is null ? "" : $"  [{s.Symbol}]")}").ToArray()
            : ExtractStringHintsFallback(data);
        IReadOnlyList<DumpCompanionInfo> companionFiles = AnalyzeCompanionFiles(file);

        if (candidates.Count == 0)
            warnings.Add("Instruction pattern taramasında bilinen adrese referans bulunamadı.");
        if (sections.Count == 0 && isPe)
            warnings.Add("PE section listesi çıkarılamadı; file-offset→VA çevrimi imageBase'e indirgendi.");
        if (symbols.Count == 0)
            warnings.Add("Companion .idc sembol tablosu bulunamadı; adaylar otomatik isimlendirilemedi.");
        else
            warnings.Add($"IDA sembol tablosu yüklendi: {symbols.Count} isim ({Path.GetFileName(symbols.Source)}).");

        return new DumpAnalysisResult(
            new DumpFileInfo(file.Name, file.FullName, file.Length, file.LastWriteTime),
            fileType,
            machine,
            isPe,
            imageBase,
            sizeOfImage,
            sections,
            candidates,
            AddressMigrationCatalog.KnownMigrations,
            KnownAddressCatalog.Entries,
            addressSummary,
            migrationValidations,
            topReferenced,
            referencedStrings,
            companionFiles,
            hints,
            symbols.Count,
            symbols.Source is null ? null : Path.GetFileName(symbols.Source),
            warnings);
    }

    private static void ParsePe(
        byte[] data,
        List<PeSectionInfo> sections,
        out ushort machine,
        out uint imageBase,
        out uint sizeOfImage)
    {
        int peOffset = BitConverter.ToInt32(data, 0x3C);
        if (peOffset <= 0 || peOffset + 0x108 >= data.Length)
            throw new InvalidDataException("PE offset geçersiz.");
        if (data[peOffset] != 'P' || data[peOffset + 1] != 'E')
            throw new InvalidDataException("PE imzası bulunamadı.");

        machine = BitConverter.ToUInt16(data, peOffset + 4);
        ushort sectionCount = BitConverter.ToUInt16(data, peOffset + 6);
        ushort optionalHeaderSize = BitConverter.ToUInt16(data, peOffset + 20);
        int optionalHeader = peOffset + 24;
        ushort magic = BitConverter.ToUInt16(data, optionalHeader);
        imageBase = magic == 0x10B
            ? BitConverter.ToUInt32(data, optionalHeader + 28)
            : (uint)BitConverter.ToUInt64(data, optionalHeader + 24);
        sizeOfImage = BitConverter.ToUInt32(data, optionalHeader + 56);

        int sectionOffset = optionalHeader + optionalHeaderSize;
        for (int i = 0; i < sectionCount; i++)
        {
            int offset = sectionOffset + i * 40;
            if (offset + 40 > data.Length) break;
            string name = Encoding.ASCII.GetString(data, offset, 8).TrimEnd('\0');
            sections.Add(new PeSectionInfo(
                name,
                BitConverter.ToUInt32(data, offset + 12),
                BitConverter.ToUInt32(data, offset + 8),
                BitConverter.ToUInt32(data, offset + 20),
                BitConverter.ToUInt32(data, offset + 16),
                BitConverter.ToUInt32(data, offset + 36)));
        }
    }

    private sealed class ScanResult
    {
        public Dictionary<uint, RefAgg> Aggregates;
        public List<PointerCandidate> Details;
        public uint ImageBase;
        public List<PeSectionInfo> Sections;
    }

    private static ScanResult ScanReferences(
        byte[] data,
        List<PeSectionInfo> sections,
        uint imageBase,
        uint sizeOfImage,
        SymbolIndex symbols)
    {
        uint imageStart = imageBase;
        uint imageEnd = sizeOfImage > 0 ? imageBase + sizeOfImage : imageBase + (uint)data.Length;

        // Targets we want a fully detailed candidate row for (everything from the catalogs).
        var interesting = new HashSet<uint>();
        foreach (AddressMigrationEntry m in AddressMigrationCatalog.KnownMigrations)
        {
            interesting.Add(m.NewAddress);
            interesting.Add(m.OldAddress);
        }
        foreach (KnownAddressEntry k in KnownAddressCatalog.Entries)
            if (k.Address >= imageStart) interesting.Add(k.Address);

        var aggregates = new Dictionary<uint, RefAgg>();
        var details = new List<PointerCandidate>();
        int n = data.Length;

        uint Va(int fileOffset) => FileOffsetToVa(sections, imageBase, fileOffset);

        void Note(uint target, int fileOffset, byte kind, string pattern)
        {
            if (target < imageStart || target >= imageEnd) return;

            if (!aggregates.TryGetValue(target, out RefAgg? agg))
            {
                agg = new RefAgg { Count = 0, FirstOffset = (uint)fileOffset, Kinds = 0 };
                aggregates[target] = agg;
            }
            agg.Count++;
            agg.Kinds |= kind;

            if (interesting.Contains(target) && details.Count < DetailCap)
            {
                details.Add(new PointerCandidate(
                    Pattern: pattern,
                    FileOffset: (uint)fileOffset,
                    ReferencedAddress: target,
                    Confidence: "candidate",
                    Notes: "Instruction pattern taramasıyla bulundu.",
                    MatchedMigration: null,
                    InstructionVa: Va(fileOffset),
                    RefType: RefTypeName(kind),
                    TargetSymbol: symbols.Describe(target)));
            }
        }

        for (int i = 0; i < n; i++)
        {
            byte b = data[i];
            switch (b)
            {
                case 0xA1 when i + 5 <= n: // MOV EAX,[disp32]
                    Note(U32(data, i + 1), i, RefAbsRead, "MOV EAX,[addr]");
                    break;
                case 0xA3 when i + 5 <= n: // MOV [disp32],EAX
                    Note(U32(data, i + 1), i, RefAbsWrite, "MOV [addr],EAX");
                    break;
                case 0x8B when i + 6 <= n && (data[i + 1] & 0xC7) == 0x05: // MOV r32,[disp32]
                    Note(U32(data, i + 2), i, RefAbsRead, $"MOV {Reg(data[i + 1] >> 3)},[addr]");
                    break;
                case 0x89 when i + 6 <= n && (data[i + 1] & 0xC7) == 0x05: // MOV [disp32],r32
                    Note(U32(data, i + 2), i, RefAbsWrite, $"MOV [addr],{Reg(data[i + 1] >> 3)}");
                    break;
                case 0xFF when i + 6 <= n && data[i + 1] == 0x35: // PUSH dword [addr]
                    Note(U32(data, i + 2), i, RefAbsRead, "PUSH [addr]");
                    break;
                case 0xFF when i + 6 <= n && data[i + 1] == 0x15: // CALL dword [addr]
                    Note(U32(data, i + 2), i, RefAbsCall, "CALL [addr]");
                    break;
                case 0xFF when i + 6 <= n && data[i + 1] == 0x25: // JMP dword [addr]
                    Note(U32(data, i + 2), i, RefAbsJmp, "JMP [addr]");
                    break;
                case 0x83 when i + 7 <= n && data[i + 1] == 0x3D: // CMP dword [addr],imm8
                    Note(U32(data, i + 2), i, RefAbsRead, "CMP [addr],imm8");
                    break;
                case 0x81 when i + 10 <= n && data[i + 1] == 0x3D: // CMP dword [addr],imm32
                    Note(U32(data, i + 2), i, RefAbsRead, "CMP [addr],imm32");
                    break;
                case 0xC7 when i + 10 <= n && data[i + 1] == 0x05: // MOV dword [addr],imm32
                    Note(U32(data, i + 2), i, RefAbsWrite, "MOV [addr],imm32");
                    Note(U32(data, i + 6), i, RefImmLoad, "imm32 -> [addr]");
                    break;
                case 0x68 when i + 5 <= n: // PUSH imm32 (often an address)
                    Note(U32(data, i + 1), i, RefImmLoad, "PUSH imm32");
                    break;
                case >= 0xB8 and <= 0xBF when i + 5 <= n: // MOV r32,imm32 (often an address)
                    Note(U32(data, i + 1), i, RefImmLoad, $"MOV {Reg(b - 0xB8)},imm32");
                    break;
                case 0xE8 when i + 5 <= n: // CALL rel32
                    Note((uint)(Va(i) + 5 + (int)U32(data, i + 1)), i, RefRelCall, "CALL rel32");
                    break;
                case 0xE9 when i + 5 <= n: // JMP rel32
                    Note((uint)(Va(i) + 5 + (int)U32(data, i + 1)), i, RefRelJmp, "JMP rel32");
                    break;
            }
        }

        return new ScanResult
        {
            Aggregates = aggregates,
            Details = details,
            ImageBase = imageBase,
            Sections = sections
        };
    }

    private static IReadOnlyList<PointerCandidate> BuildCandidateList(ScanResult scan, SymbolIndex symbols)
    {
        var migrationsByNewAddress = AddressMigrationCatalog.KnownMigrations
            .GroupBy(item => item.NewAddress)
            .ToDictionary(group => group.Key, group => group.First());

        return scan.Details
            .Select(candidate =>
            {
                int refs = scan.Aggregates.TryGetValue(candidate.ReferencedAddress, out RefAgg? agg) ? agg.Count : 0;
                int score = Score(refs);
                if (migrationsByNewAddress.TryGetValue(candidate.ReferencedAddress, out AddressMigrationEntry? match))
                {
                    return candidate with
                    {
                        Confidence = "migration-match",
                        Score = score,
                        MatchedMigration = $"{match.Name}: 0x{match.OldAddress:X8}->0x{match.NewAddress:X8}",
                        Notes = candidate.Notes + " Bilinen eski->yeni adres migration eşleşmesi."
                    };
                }
                return candidate with { Score = score };
            })
            .OrderByDescending(candidate => candidate.Confidence == "migration-match")
            .ThenByDescending(candidate => candidate.Score)
            .ThenBy(candidate => candidate.FileOffset)
            .Take(250)
            .ToArray();
    }

    private static IReadOnlyList<AddressReferenceSummary> BuildAddressReferenceSummary(
        Dictionary<uint, RefAgg> aggregates,
        SymbolIndex symbols)
    {
        var summaries = new List<AddressReferenceSummary>();

        void Add(string name, uint address, string category, string source, string notes)
        {
            int refs = aggregates.TryGetValue(address, out RefAgg? agg) ? agg.Count : 0;
            uint? first = agg is not null ? agg.FirstOffset : null;
            summaries.Add(new AddressReferenceSummary(
                name, address, category, refs, first, source, notes,
                Symbol: symbols.Describe(address),
                Confidence: ConfidenceLabel(refs),
                Score: Score(refs)));
        }

        foreach (AddressMigrationEntry migration in AddressMigrationCatalog.KnownMigrations)
            Add(migration.Name, migration.NewAddress, migration.Category, "migration",
                $"Old address: 0x{migration.OldAddress:X8}. {migration.Notes}");

        foreach (KnownAddressEntry known in KnownAddressCatalog.Entries.Where(item => item.Address >= 0x00400000))
            Add(known.Name, known.Address, known.Category, known.Source, known.Notes);

        return summaries
            .OrderByDescending(summary => summary.ReferenceCount)
            .ThenBy(summary => summary.Address)
            .ToArray();
    }

    private static IReadOnlyList<MigrationValidation> ValidateMigrations(
        Dictionary<uint, RefAgg> aggregates,
        SymbolIndex symbols,
        List<string> warnings)
    {
        var results = new List<MigrationValidation>();
        int stale = 0, absent = 0, ambiguous = 0;

        foreach (AddressMigrationEntry m in AddressMigrationCatalog.KnownMigrations)
        {
            int newRefs = aggregates.TryGetValue(m.NewAddress, out RefAgg? na) ? na.Count : 0;
            int oldRefs = aggregates.TryGetValue(m.OldAddress, out RefAgg? oa) ? oa.Count : 0;

            string status;
            if (m.OldAddress == m.NewAddress)
                status = newRefs > 0 ? "verified-same" : "absent-same";
            else if (newRefs > 0 && oldRefs == 0)
                status = "verified";
            else if (newRefs > 0 && oldRefs > 0)
                status = "ambiguous";
            else if (newRefs == 0 && oldRefs > 0)
                status = "stale";
            else
                status = "absent";

            if (status == "stale") stale++;
            else if (status == "absent" || status == "absent-same") absent++;
            else if (status == "ambiguous") ambiguous++;

            results.Add(new MigrationValidation(
                m.Name, m.OldAddress, m.NewAddress, m.Category,
                newRefs, oldRefs, status, Score(newRefs),
                symbols.Describe(m.NewAddress), m.Notes));
        }

        if (stale > 0)
            warnings.Add($"{stale} migration STALE: yeni adres bu build'de hiç referans almıyor ama eski adres alıyor — yeni adres muhtemelen yanlış/değişmiş.");
        if (ambiguous > 0)
            warnings.Add($"{ambiguous} migration AMBIGUOUS: hem eski hem yeni adres referans alıyor — biri yanlış olabilir.");
        if (absent > 0)
            warnings.Add($"{absent} migration ABSENT: ne eski ne yeni adres referans alıyor (fonksiyon ise rel-call ile çözülmüş olabilir).");

        return results
            .OrderBy(r => StatusRank(r.Status))
            .ThenByDescending(r => r.NewAddressRefs)
            .ToArray();
    }

    private static IReadOnlyList<TopReferencedAddress> BuildTopReferenced(
        Dictionary<uint, RefAgg> aggregates,
        SymbolIndex symbols)
    {
        var migrationByNew = AddressMigrationCatalog.KnownMigrations
            .GroupBy(m => m.NewAddress).ToDictionary(g => g.Key, g => g.First().Name);
        var knownByAddress = KnownAddressCatalog.Entries
            .GroupBy(k => k.Address).ToDictionary(g => g.Key, g => g.First().Name);

        return aggregates
            .OrderByDescending(pair => pair.Value.Count)
            .Take(60)
            .Select(pair =>
            {
                string? matched = migrationByNew.TryGetValue(pair.Key, out string? mn) ? mn
                    : knownByAddress.TryGetValue(pair.Key, out string? kn) ? kn
                    : null;
                return new TopReferencedAddress(
                    pair.Key,
                    pair.Value.Count,
                    pair.Value.FirstOffset,
                    RefKindList(pair.Value.Kinds),
                    symbols.Describe(pair.Key),
                    matched);
            })
            .ToArray();
    }

    private static IReadOnlyList<StringReference> ExtractReferencedStrings(
        byte[] data,
        List<PeSectionInfo> sections,
        uint imageBase,
        Dictionary<uint, RefAgg> aggregates,
        SymbolIndex symbols)
    {
        var results = new List<StringReference>();
        int start = -1;
        for (int i = 0; i <= data.Length; i++)
        {
            bool printable = i < data.Length && data[i] is >= 32 and <= 126;
            if (printable)
            {
                if (start < 0) start = i;
                continue;
            }

            int length = i - start;
            if (start >= 0 && length >= 4)
            {
                uint va = FileOffsetToVa(sections, imageBase, start);
                if (aggregates.TryGetValue(va, out RefAgg? agg))
                {
                    string text = Encoding.ASCII.GetString(data, start, Math.Min(length, 160));
                    results.Add(new StringReference(text, va, agg.Count, symbols.Exact(va)));
                }
            }
            start = -1;
        }

        return results
            .GroupBy(s => s.Va)
            .Select(g => g.First())
            .OrderByDescending(s => s.XrefCount)
            .ThenBy(s => s.Va)
            .Take(120)
            .ToArray();
    }

    private static IReadOnlyList<string> ExtractStringHintsFallback(byte[] data)
    {
        var hints = new List<string>();
        var current = new List<byte>();
        foreach (byte b in data)
        {
            if (b is >= 32 and <= 126) { current.Add(b); continue; }
            Flush();
        }
        Flush();
        return hints
            .Where(text => text.Contains("Knight", StringComparison.OrdinalIgnoreCase)
                || text.Contains("KO_", StringComparison.OrdinalIgnoreCase)
                || text.Contains("Packet", StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(100)
            .ToArray();

        void Flush()
        {
            if (current.Count >= 5) hints.Add(Encoding.ASCII.GetString(current.ToArray()));
            current.Clear();
        }
    }

    private static IReadOnlyList<DumpCompanionInfo> AnalyzeCompanionFiles(FileInfo dumpFile)
    {
        string directory = dumpFile.DirectoryName ?? "";
        string baseName = dumpFile.Name;
        var result = new List<DumpCompanionInfo>();

        AddIfExists(Path.Combine(directory, baseName + ".c"), "hex-rays-c");
        AddIfExists(Path.Combine(directory, baseName + ".idc"), "ida-idc");
        return result;

        void AddIfExists(string path, string kind)
        {
            FileInfo file = new(path);
            if (!file.Exists) return;
            result.Add(new DumpCompanionInfo(
                file.Name,
                file.FullName,
                file.Length,
                kind,
                ExtractTextFileHints(file.FullName)));
        }
    }

    private static IReadOnlyList<string> ExtractTextFileHints(string path)
    {
        string[] patterns =
        [
            "CN3Chr", "CAPISocket", "CUIInventory", "CUIOTPSEND", "CUIOtp", "CUICharSelect",
            "GetItemByIDToInventory", "vftable", "Inventory", "Recv", "Parse_GetString"
        ];
        var hints = new List<string>();

        foreach (string line in File.ReadLines(path))
        {
            if (!patterns.Any(pattern => line.Contains(pattern, StringComparison.OrdinalIgnoreCase)))
                continue;

            string normalized = line.Trim();
            if (normalized.Length > 220) normalized = normalized[..220] + "...";
            if (!hints.Contains(normalized, StringComparer.OrdinalIgnoreCase)) hints.Add(normalized);
            if (hints.Count >= 40) break;
        }

        return hints;
    }

    // --- helpers -----------------------------------------------------------

    private static uint FileOffsetToVa(List<PeSectionInfo> sections, uint imageBase, int fileOffset)
    {
        foreach (PeSectionInfo s in sections)
        {
            if (s.RawSize == 0) continue;
            if (fileOffset >= s.RawPointer && fileOffset < s.RawPointer + s.RawSize)
                return imageBase + s.VirtualAddress + (uint)(fileOffset - s.RawPointer);
        }
        return imageBase + (uint)fileOffset;
    }

    private static uint U32(byte[] data, int offset) => BitConverter.ToUInt32(data, offset);

    private static string Reg(int index) => Registers[index & 7];

    private static string RefTypeName(byte kind) => kind switch
    {
        RefAbsRead => "abs-read",
        RefAbsWrite => "abs-write",
        RefAbsCall => "abs-call",
        RefAbsJmp => "abs-jmp",
        RefImmLoad => "imm-load",
        RefRelCall => "rel-call",
        RefRelJmp => "rel-jmp",
        _ => "ref"
    };

    private static string RefKindList(byte kinds)
    {
        var parts = new List<string>();
        if ((kinds & RefAbsRead) != 0) parts.Add("read");
        if ((kinds & RefAbsWrite) != 0) parts.Add("write");
        if ((kinds & RefAbsCall) != 0) parts.Add("call[]");
        if ((kinds & RefAbsJmp) != 0) parts.Add("jmp[]");
        if ((kinds & RefImmLoad) != 0) parts.Add("imm");
        if ((kinds & RefRelCall) != 0) parts.Add("call");
        if ((kinds & RefRelJmp) != 0) parts.Add("jmp");
        return parts.Count > 0 ? string.Join("+", parts) : "ref";
    }

    private static int Score(int refs) => refs switch
    {
        0 => 0,
        <= 3 => 25,
        <= 50 => 60,
        <= 500 => 85,
        _ => 100
    };

    private static string ConfidenceLabel(int refs) => refs switch
    {
        0 => "unreferenced",
        <= 3 => "weak",
        <= 50 => "moderate",
        _ => "strong"
    };

    private static int StatusRank(string status) => status switch
    {
        "stale" => 0,
        "ambiguous" => 1,
        "absent" => 2,
        "absent-same" => 3,
        "verified" => 4,
        "verified-same" => 5,
        _ => 6
    };
}
