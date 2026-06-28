using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace DOC_Project.PointerScanner;

public sealed class PointerScannerService
{
    private readonly PointerProfileStore _store;
    private readonly DumpAnalyzer _dumpAnalyzer;
    private readonly DumpDiffService _diffService;
    private readonly LiveMemoryVerifier _liveVerifier;
    private readonly OffsetTracker _offsetTracker;
    private readonly string _dumpDirectory;

    public PointerScannerService(
        PointerProfileStore store,
        DumpAnalyzer dumpAnalyzer,
        string dumpDirectory)
    {
        _store = store;
        _dumpAnalyzer = dumpAnalyzer;
        _diffService = new DumpDiffService();
        _liveVerifier = new LiveMemoryVerifier();
        _offsetTracker = new OffsetTracker();
        _dumpDirectory = dumpDirectory;
    }

    public PointerProfile GetProfile() => _store.Load();

    public IReadOnlyList<AddressMigrationEntry> GetAddressMigrations() =>
        AddressMigrationCatalog.KnownMigrations;

    public PointerProfile SaveProfile(PointerProfile profile)
    {
        _store.Save(profile with
        {
            Source = string.IsNullOrWhiteSpace(profile.Source) ? "manual-web-edit" : profile.Source
        });
        return _store.Load();
    }

    // Bulunan pointer/offset değerlerini paylaşılan pointers.json'a yazar (botla aynı dosya).
    // Geçersiz hex'leri sessizce atlar — yanlış değer yazmaktansa atlamak güvenli.
    public PointerProfile ApplyValues(IReadOnlyDictionary<string, string> values)
    {
        PointerProfile profile = _store.Load();
        var byName = profile.Values.ToDictionary(v => v.Name, v => v, StringComparer.Ordinal);
        foreach ((string name, string hex) in values)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(hex) || !IsHex(hex)) continue;
            byName[name] = byName.TryGetValue(name, out PointerValue? existing)
                ? existing with { HexValue = hex, Source = "scanner-apply", ValidationState = "applied" }
                : new PointerValue(name, hex, PointerValueKind.Unknown, "scanner-apply", "applied");
        }
        _store.Save(profile with { Values = byName.Values.ToArray(), Source = "scanner-apply" });
        return _store.Load();
    }

    private static bool IsHex(string value)
    {
        string t = value.Trim();
        if (t.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) t = t[2..];
        return t.Length > 0 && t.All(Uri.IsHexDigit);
    }

    public IReadOnlyList<DumpFileInfo> ListDumps() => _dumpAnalyzer.ListDumps(_dumpDirectory);

    public DumpAnalysisResult AnalyzeDump(string? fullPath = null)
    {
        IReadOnlyList<DumpFileInfo> dumps = ListDumps();
        string path = fullPath
            ?? dumps.FirstOrDefault(dump => Path.GetExtension(dump.FullPath).Equals(".exe", StringComparison.OrdinalIgnoreCase))?.FullPath
            ?? dumps.FirstOrDefault()?.FullPath
            ?? throw new InvalidOperationException("Analiz edilecek dump dosyasi bulunamadi.");

        return _dumpAnalyzer.Analyze(EnsureInsideDumpDirectory(path));
    }

    public DumpDiffResult DiffDumps(string? oldPath = null, string? newPath = null)
    {
        if (oldPath is null || newPath is null)
        {
            DumpFileInfo[] exes = ListDumps()
                .Where(dump => Path.GetExtension(dump.FullPath).Equals(".exe", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(dump => dump.LastWriteTime)
                .ToArray();

            if (exes.Length < 2)
                throw new InvalidOperationException("Karşılaştırma için en az iki .exe dump dosyası gerekli.");

            newPath ??= exes[0].FullPath;
            oldPath ??= exes.First(dump => !dump.FullPath.Equals(newPath, StringComparison.OrdinalIgnoreCase)).FullPath;
        }

        return _diffService.Diff(
            EnsureInsideDumpDirectory(oldPath),
            EnsureInsideDumpDirectory(newPath));
    }

    public LiveVerifyResult VerifyLive() => _liveVerifier.Verify(_store.Load());

    public OffsetValidationResult ValidateOffsets(string? fullPath = null)
    {
        IReadOnlyList<DumpFileInfo> dumps = ListDumps();
        string path = fullPath
            ?? dumps.FirstOrDefault(dump => Path.GetExtension(dump.FullPath).Equals(".exe", StringComparison.OrdinalIgnoreCase))?.FullPath
            ?? dumps.FirstOrDefault()?.FullPath
            ?? throw new InvalidOperationException("Offset doğrulaması için dump dosyası bulunamadı.");

        return _offsetTracker.Validate(_store.Load(), EnsureInsideDumpDirectory(path));
    }

    // Harici (dışarıdan yapıştırılan) offset setini bu build'de sorgular — botun profilini değiştirmez.
    public OffsetValidationResult QueryOffsets(IReadOnlyDictionary<string, string> offsets, string? fullPath = null)
    {
        IReadOnlyList<DumpFileInfo> dumps = ListDumps();
        string path = fullPath
            ?? dumps.FirstOrDefault(dump => Path.GetExtension(dump.FullPath).Equals(".exe", StringComparison.OrdinalIgnoreCase))?.FullPath
            ?? dumps.FirstOrDefault()?.FullPath
            ?? throw new InvalidOperationException("Offset sorgusu için dump dosyası bulunamadı.");

        return _offsetTracker.Query(offsets ?? new Dictionary<string, string>(), EnsureInsideDumpDirectory(path));
    }

    // Base'e özel (örn. KO_PTR_CHR) offset analizi: hangi offset'ler gerçekten o pointer'dan okunuyor?
    // Base VA kaynağı: baseVaHex verilirse o; yoksa pointers.json'daki basePointer adının değeri.
    public BaseOffsetResult QueryOffsetsByBase(
        IReadOnlyDictionary<string, string> offsets, string? basePointer, string? baseVaHex, string? fullPath = null)
    {
        IReadOnlyList<DumpFileInfo> dumps = ListDumps();
        string path = fullPath
            ?? dumps.FirstOrDefault(dump => Path.GetExtension(dump.FullPath).Equals(".exe", StringComparison.OrdinalIgnoreCase))?.FullPath
            ?? dumps.FirstOrDefault()?.FullPath
            ?? throw new InvalidOperationException("Offset sorgusu için dump dosyası bulunamadı.");

        string baseName = string.IsNullOrWhiteSpace(basePointer) ? "KO_PTR_CHR" : basePointer.Trim();

        uint baseVa;
        if (!string.IsNullOrWhiteSpace(baseVaHex))
        {
            if (!TryParseHexVa(baseVaHex, out baseVa))
                throw new ArgumentException($"Geçersiz base VA: {baseVaHex}");
        }
        else
        {
            PointerValue? pv = _store.Load().Values
                .FirstOrDefault(v => string.Equals(v.Name, baseName, StringComparison.Ordinal));
            if (pv is null || !TryParseHexVa(pv.HexValue, out baseVa))
                throw new InvalidOperationException($"{baseName} pointers.json'da bulunamadı; base VA'yı elle gir.");
        }

        return _offsetTracker.QueryBaseRelative(
            offsets ?? new Dictionary<string, string>(), EnsureInsideDumpDirectory(path), baseVa, baseName);
    }

    // İki base'e (CHR + FLDB) göre offset sınıflandırması — diğer kullanıcıların offset'leri
    // bu iki pointer'dan çekildiği için, bir offset'in hangi struct'a (ya da ikisine birden) ait
    // olduğunu otomatik ayırır.
    public DualOffsetResult QueryOffsetsDual(
        IReadOnlyDictionary<string, string> offsets,
        string? chrPointer, string? chrVa, string? fldbPointer, string? fldbVa, string? fullPath = null)
    {
        IReadOnlyList<DumpFileInfo> dumps = ListDumps();
        string path = fullPath
            ?? dumps.FirstOrDefault(dump => Path.GetExtension(dump.FullPath).Equals(".exe", StringComparison.OrdinalIgnoreCase))?.FullPath
            ?? dumps.FirstOrDefault()?.FullPath
            ?? throw new InvalidOperationException("Offset sorgusu için dump dosyası bulunamadı.");

        string chrName = string.IsNullOrWhiteSpace(chrPointer) ? "KO_PTR_CHR" : chrPointer.Trim();
        string fldbName = string.IsNullOrWhiteSpace(fldbPointer) ? "KO_PTR_FLDB" : fldbPointer.Trim();
        uint chr = ResolveBaseVa(chrName, chrVa);
        uint fldb = ResolveBaseVa(fldbName, fldbVa);

        return _offsetTracker.QueryDual(
            offsets ?? new Dictionary<string, string>(), EnsureInsideDumpDirectory(path), chr, chrName, fldb, fldbName);
    }

    // Base VA çözümü: hexOverride verilirse onu, yoksa pointers.json'daki pointer adının değerini kullanır.
    private uint ResolveBaseVa(string name, string? hexOverride)
    {
        if (!string.IsNullOrWhiteSpace(hexOverride))
        {
            if (!TryParseHexVa(hexOverride, out uint va)) throw new ArgumentException($"Geçersiz base VA: {hexOverride}");
            return va;
        }
        PointerValue? pv = _store.Load().Values.FirstOrDefault(v => string.Equals(v.Name, name, StringComparison.Ordinal));
        if (pv is null || !TryParseHexVa(pv.HexValue, out uint resolved))
            throw new InvalidOperationException($"{name} pointers.json'da bulunamadı; base VA'yı elle gir.");
        return resolved;
    }

    private static bool TryParseHexVa(string s, out uint va)
    {
        s = s.Trim();
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s[2..];
        return uint.TryParse(s, System.Globalization.NumberStyles.HexNumber, null, out va);
    }

    public OffsetTrackResult TrackOffsets(string? oldPath = null, string? newPath = null)
    {
        if (oldPath is null || newPath is null)
        {
            DumpFileInfo[] exes = ListDumps()
                .Where(dump => Path.GetExtension(dump.FullPath).Equals(".exe", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(dump => dump.LastWriteTime)
                .ToArray();

            if (exes.Length < 2)
                throw new InvalidOperationException("Offset takibi için en az iki .exe dump dosyası gerekli.");

            newPath ??= exes[0].FullPath;
            oldPath ??= exes.First(dump => !dump.FullPath.Equals(newPath, StringComparison.OrdinalIgnoreCase)).FullPath;
        }

        return _offsetTracker.Track(
            _store.Load(),
            EnsureInsideDumpDirectory(oldPath),
            EnsureInsideDumpDirectory(newPath));
    }

    private string EnsureInsideDumpDirectory(string path)
    {
        string root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(_dumpDirectory))
            + Path.DirectorySeparatorChar;
        string full = Path.GetFullPath(path);
        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Dump yolu izin verilen klasörün dışında.");
        return full;
    }
}
