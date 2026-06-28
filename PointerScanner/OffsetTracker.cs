using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace DOC_Project.PointerScanner;

/// <summary>
/// Tracks struct field offsets (the <c>KO_OFF_*</c> family) across builds.
/// Unlike absolute addresses, offsets are stable struct positions: they survive most patches
/// and, when they do change, a whole cluster shifts by a constant. We mine the frequency of every
/// <c>[reg+disp]</c> displacement from the code (a layout fingerprint) and compare builds:
///   Layer 1 — does the offset still appear with similar frequency? → unchanged/validated.
///   Layer 2 — did it vanish but reappear at offset+Δ with the same frequency? → shifted by Δ.
/// Mining is heuristic (a partial ModRM decoder) but applied identically to both builds, so the
/// frequency comparison stays valid.
/// </summary>
public sealed class OffsetTracker
{
    // Struct-field displacement window. Below 0x8 collides with everything (and packet len/data
    // live there); above 0x8000 is past any character struct we care about.
    private const uint MinOffset = 0x8;
    private const uint MaxOffset = 0x8000;

    private const int UsedThreshold = 3;   // appears this many times → confidently a live field
    private const int RareThreshold = 1;   // 1-2 times → present but weak

    private static readonly ConcurrentDictionary<string, (DateTime Stamp, Dictionary<uint, int> Hist)> Cache = new();

    // One-byte opcodes that take a ModR/M r/m32 memory operand (field reads/writes/ALU).
    private static readonly bool[] OneByteModRm = BuildOneByteTable();

    // Two-byte 0F opcodes worth mining: movzx/movsx/imul r32, r/m.
    private static readonly HashSet<byte> TwoByteModRm = [0xAF, 0xB6, 0xB7, 0xBE, 0xBF];

    public OffsetValidationResult Validate(PointerProfile profile, string imagePath)
    {
        var warnings = new List<string>();
        Dictionary<uint, int> hist = MineCached(imagePath, warnings);

        var rows = new List<OffsetUsage>();
        foreach (PointerValue value in profile.Values.Where(v => v.Kind == PointerValueKind.Offset))
        {
            if (!TryParseOffset(value.HexValue, out uint offset))
            {
                rows.Add(new OffsetUsage(value.Name, 0, 0, "bad-hex", value.HexValue));
                continue;
            }

            if (offset < MinOffset)
            {
                rows.Add(new OffsetUsage(value.Name, offset, 0, "too-small", "0x8 altı; madenlenmez (çakışma)."));
                continue;
            }

            int freq = hist.TryGetValue(offset, out int f) ? f : 0;
            string status = freq >= UsedThreshold ? "used" : freq >= RareThreshold ? "rare" : "absent";
            string? note = freq == 0 ? "Bu build'de hiç [reg+offset] erişimi yok — şüpheli." : null;
            rows.Add(new OffsetUsage(value.Name, offset, freq, status, note));
        }

        int used = rows.Count(r => r.Status == "used");
        int rare = rows.Count(r => r.Status == "rare");
        int absent = rows.Count(r => r.Status == "absent");
        if (absent > 0)
            warnings.Add($"{absent} offset bu build'de hiç kullanılmıyor; yanlış ya da sürüm dışı olabilir.");

        return new OffsetValidationResult(
            Path.GetFileName(imagePath), rows.Count, used, rare, absent,
            rows.OrderBy(r => StatusRank(r.Status)).ThenByDescending(r => r.Frequency).ToArray(),
            warnings);
    }

    // Dışarıdan verilen keyfi offset setini (ad->hex) bu build'in histogramında sorgular.
    // Validate ile aynı mantık; fark: profildeki offset'ler yerine verilen çiftler kullanılır.
    // Sadece OKUR — pointers.json'a hiçbir şey yazmaz.
    public OffsetValidationResult Query(IReadOnlyDictionary<string, string> offsets, string imagePath)
    {
        var warnings = new List<string>();
        Dictionary<uint, int> hist = MineCached(imagePath, warnings);

        var rows = new List<OffsetUsage>();
        foreach ((string name, string hex) in offsets)
        {
            if (!TryParseOffset(hex, out uint offset))
            {
                rows.Add(new OffsetUsage(name, 0, 0, "bad-hex", hex));
                continue;
            }
            if (offset < MinOffset)
            {
                rows.Add(new OffsetUsage(name, offset, 0, "too-small", "0x8 altı; madenlenmez (çakışma)."));
                continue;
            }
            int freq = hist.TryGetValue(offset, out int f) ? f : 0;
            string status = freq >= UsedThreshold ? "used" : freq >= RareThreshold ? "rare" : "absent";
            string? note = freq == 0 ? "Bu build'de hiç [reg+offset] erişimi yok — bu build'e ait değil." : null;
            rows.Add(new OffsetUsage(name, offset, freq, status, note));
        }

        int used = rows.Count(r => r.Status == "used");
        int rare = rows.Count(r => r.Status == "rare");
        int absent = rows.Count(r => r.Status == "absent");

        return new OffsetValidationResult(
            Path.GetFileName(imagePath), rows.Count, used, rare, absent,
            rows.OrderBy(r => StatusRank(r.Status)).ThenByDescending(r => r.Frequency).ToArray(),
            warnings);
    }

    // Base'e ÖZEL offset sorgusu: kodda `mov reg, [baseVa]` (global pointer yükleme) bulup,
    // o register'dan okunan [reg+disp] alanlarını sayar. Böylece bir offset'in GERÇEKTEN bu
    // base struct'ından mı okunduğu (yoksa sadece kodda başka bir yerde mi geçtiği) ayrılır.
    // Salt-okunur, statik (canlı analiz değil).
    public BaseOffsetResult QueryBaseRelative(
        IReadOnlyDictionary<string, string> offsets, string imagePath, uint baseVa, string basePointerName)
    {
        var warnings = new List<string>();
        Dictionary<uint, int> global = MineCached(imagePath, warnings);
        Dictionary<uint, int> baseHist = File.Exists(imagePath)
            ? MineBaseRelative(File.ReadAllBytes(imagePath), baseVa)
            : new Dictionary<uint, int>();

        if (baseHist.Values.Sum() == 0)
            warnings.Add($"{basePointerName} (0x{baseVa:X}) base'inden hiç [reg+disp] erişimi bulunamadı — base VA yanlış ya da bu dump'a ait değil olabilir.");

        var rows = new List<BaseOffsetUsage>();
        foreach ((string name, string hex) in offsets)
        {
            if (!TryParseOffset(hex, out uint offset))
            {
                rows.Add(new BaseOffsetUsage(name, 0, 0, 0, "bad-hex", hex));
                continue;
            }
            if (offset < MinOffset)
            {
                rows.Add(new BaseOffsetUsage(name, offset, 0, 0, "too-small", "0x8 altı; madenlenmez."));
                continue;
            }
            int bf = baseHist.GetValueOrDefault(offset);
            int gf = global.GetValueOrDefault(offset);
            string status = bf > 0 ? "base-used" : gf > 0 ? "global-only" : "absent";
            string note = bf > 0
                ? $"Gerçekten {basePointerName} base'inden okunuyor — bu struct'ın alanı."
                : gf > 0
                    ? "Kodda var ama bu base'den okunmuyor — muhtemelen başka struct'a ait."
                    : "Bu build'de hiç kullanılmıyor.";
            rows.Add(new BaseOffsetUsage(name, offset, bf, gf, status, note));
        }

        return new BaseOffsetResult(
            Path.GetFileName(imagePath), basePointerName, baseVa, rows.Count,
            rows.Count(r => r.Status == "base-used"),
            rows.Count(r => r.Status == "global-only"),
            rows.Count(r => r.Status == "absent"),
            rows.OrderByDescending(r => r.BaseFrequency).ThenByDescending(r => r.GlobalFrequency).ToArray(),
            warnings);
    }

    // İki base'e (örn. KO_PTR_CHR + KO_PTR_FLDB) göre offset sınıflandırması:
    //   common    → ikisinden de okunuyor (oyuncu+entity ortak alanı)
    //   chr-only  → sadece CHR'den (oyuncuya özel: level/class/mp/nation…)
    //   fldb-only → sadece FLDB'den (entity/mob struct alanı)
    //   neither   → ikisinden de değil (float ya da başka struct). Salt-okunur, statik.
    public DualOffsetResult QueryDual(
        IReadOnlyDictionary<string, string> offsets, string imagePath,
        uint chrVa, string chrName, uint fldbVa, string fldbName)
    {
        var warnings = new List<string>();
        Dictionary<uint, int> global = MineCached(imagePath, warnings);
        byte[] data = File.Exists(imagePath) ? File.ReadAllBytes(imagePath) : [];
        Dictionary<uint, int> chrHist = MineBaseRelative(data, chrVa);
        Dictionary<uint, int> fldbHist = MineBaseRelative(data, fldbVa);

        if (chrHist.Values.Sum() == 0)
            warnings.Add($"{chrName} (0x{chrVa:X}) base'inden hiç [reg+disp] erişimi yok — VA yanlış olabilir.");
        if (fldbHist.Values.Sum() == 0)
            warnings.Add($"{fldbName} (0x{fldbVa:X}) base'inden hiç [reg+disp] erişimi yok — VA yanlış olabilir.");

        var rows = new List<DualOffsetUsage>();
        foreach ((string name, string hex) in offsets)
        {
            if (!TryParseOffset(hex, out uint offset))
            {
                rows.Add(new DualOffsetUsage(name, 0, 0, 0, 0, "bad-hex", hex));
                continue;
            }
            if (offset < MinOffset)
            {
                rows.Add(new DualOffsetUsage(name, offset, 0, 0, 0, "too-small", "0x8 altı; madenlenmez."));
                continue;
            }
            int cf = chrHist.GetValueOrDefault(offset);
            int ff = fldbHist.GetValueOrDefault(offset);
            int gf = global.GetValueOrDefault(offset);
            string cls = cf > 0 && ff > 0 ? "common" : cf > 0 ? "chr-only" : ff > 0 ? "fldb-only" : "neither";
            string note = cls switch
            {
                "common" => "İki base'de de okunuyor — ortak alan (oyuncu + entity/mob).",
                "chr-only" => $"Sadece {chrName} base'inden — oyuncuya özel alan.",
                "fldb-only" => $"Sadece {fldbName} base'inden — entity/mob struct alanı.",
                _ => gf > 0 ? "Hiçbir base'den okunmuyor; kodda var (başka struct ya da float alan)." : "Bu build'de hiç kullanılmıyor."
            };
            rows.Add(new DualOffsetUsage(name, offset, cf, ff, gf, cls, note));
        }

        static int Rank(string c) => c switch { "common" => 0, "chr-only" => 1, "fldb-only" => 2, "neither" => 3, _ => 4 };

        return new DualOffsetResult(
            Path.GetFileName(imagePath), chrName, chrVa, fldbName, fldbVa, rows.Count,
            rows.Count(r => r.Class == "common"), rows.Count(r => r.Class == "chr-only"),
            rows.Count(r => r.Class == "fldb-only"), rows.Count(r => r.Class == "neither"),
            rows.OrderBy(r => Rank(r.Class)).ThenByDescending(r => r.ChrFrequency + r.FldbFrequency).ToArray(),
            warnings);
    }

    public OffsetTrackResult Track(PointerProfile profile, string oldImagePath, string newImagePath)
    {
        var warnings = new List<string>();
        Dictionary<uint, int> oldHist = MineCached(oldImagePath, warnings);
        Dictionary<uint, int> newHist = MineCached(newImagePath, warnings);

        var rows = new List<OffsetShift>();
        var shiftVotes = new Dictionary<long, int>();

        foreach (PointerValue value in profile.Values.Where(v => v.Kind == PointerValueKind.Offset))
        {
            if (!TryParseOffset(value.HexValue, out uint offset) || offset < MinOffset)
            {
                rows.Add(new OffsetShift(value.Name, 0, null, 0, 0, null, "skipped"));
                continue;
            }

            int oldFreq = oldHist.TryGetValue(offset, out int of) ? of : 0;
            int newFreq = newHist.TryGetValue(offset, out int nf) ? nf : 0;

            // Layer 1: still present with comparable frequency → unchanged.
            if (newFreq > 0 && newFreq >= Math.Max(1, oldFreq / 3))
            {
                rows.Add(new OffsetShift(value.Name, offset, offset, oldFreq, newFreq, 0, "unchanged"));
                continue;
            }

            // Layer 2: vanished — look for the same field at offset+Δ (a cluster shift).
            (long delta, int candFreq) = FindShift(offset, oldFreq, oldHist, newHist);
            if (delta != 0 && candFreq > 0)
            {
                shiftVotes[delta] = shiftVotes.GetValueOrDefault(delta) + 1;
                rows.Add(new OffsetShift(value.Name, offset, (uint)(offset + delta), oldFreq, candFreq, delta, "shifted"));
            }
            else
            {
                rows.Add(new OffsetShift(value.Name, offset, null, oldFreq, newFreq, null,
                    newFreq > 0 ? "weak" : "missing"));
            }
        }

        long? dominant = shiftVotes.Count > 0
            ? shiftVotes.OrderByDescending(p => p.Value).First().Key
            : null;

        int unchanged = rows.Count(r => r.Status == "unchanged");
        int shifted = rows.Count(r => r.Status == "shifted");
        int missing = rows.Count(r => r.Status == "missing");

        if (dominant is not null && shifted >= 2)
            warnings.Add($"Baskın küme kayması: Δ=0x{Math.Abs(dominant.Value):X}{(dominant < 0 ? " (geri)" : "")} — {shifted} offset birlikte kaydı, struct'a alan eklenmiş/çıkmış olabilir.");
        if (missing > 0)
            warnings.Add($"{missing} offset yeni build'de bulunamadı; canlı differential scan gerekebilir.");

        return new OffsetTrackResult(
            Path.GetFileName(oldImagePath), Path.GetFileName(newImagePath),
            dominant, unchanged, shifted, missing,
            rows.OrderBy(r => StatusRank2(r.Status)).ThenBy(r => r.OldOffset).ToArray(),
            warnings);
    }

    private static (long Delta, int Freq) FindShift(
        uint offset, int oldFreq, Dictionary<uint, int> oldHist, Dictionary<uint, int> newHist)
    {
        long best = 0;
        int bestFreq = 0;
        int bestScore = int.MaxValue;

        // Field insert/remove sizes are small multiples of 4; search a tight window both ways.
        for (long delta = -0x80; delta <= 0x80; delta += 4)
        {
            if (delta == 0) continue;
            long candidate = offset + delta;
            if (candidate < MinOffset || candidate > MaxOffset) continue;

            // The candidate must be "free" in the old build (the field genuinely moved here),
            // and used in the new build with a frequency close to the old one.
            int oldAtCandidate = oldHist.GetValueOrDefault((uint)candidate);
            int newAtCandidate = newHist.GetValueOrDefault((uint)candidate);
            if (newAtCandidate == 0 || oldAtCandidate > oldFreq / 2) continue;

            int score = Math.Abs(newAtCandidate - oldFreq) + (int)Math.Abs(delta);
            if (score < bestScore)
            {
                bestScore = score;
                best = delta;
                bestFreq = newAtCandidate;
            }
        }

        return (best, bestFreq);
    }

    private Dictionary<uint, int> MineCached(string imagePath, List<string> warnings)
    {
        if (!File.Exists(imagePath))
        {
            warnings.Add($"Dosya bulunamadı: {Path.GetFileName(imagePath)}");
            return [];
        }

        DateTime stamp = File.GetLastWriteTimeUtc(imagePath);
        if (Cache.TryGetValue(imagePath, out var cached) && cached.Stamp == stamp)
            return cached.Hist;

        Dictionary<uint, int> hist = Mine(File.ReadAllBytes(imagePath));
        Cache[imagePath] = (stamp, hist);
        return hist;
    }

    /// <summary>Heuristic [reg+disp8]/[reg+disp32] frequency histogram.</summary>
    private static Dictionary<uint, int> Mine(byte[] data)
    {
        var hist = new Dictionary<uint, int>();
        int n = data.Length;

        for (int i = 0; i + 2 < n; i++)
        {
            byte b = data[i];
            int modrmPos;

            if (b == 0x0F && TwoByteModRm.Contains(data[i + 1]))
                modrmPos = i + 2;
            else if (OneByteModRm[b])
                modrmPos = i + 1;
            else
                continue;

            if (modrmPos >= n) continue;
            byte modrm = data[modrmPos];
            int mod = modrm >> 6;
            int rm = modrm & 7;
            if (mod == 3) continue;                 // register-direct, no memory operand
            if (mod == 0 && rm != 4) continue;      // no displacement (rm==5 is absolute, handled elsewhere)

            int dispPos = modrmPos + 1;
            if (rm == 4) dispPos++;                  // skip SIB byte

            if (mod == 1)
            {
                if (dispPos >= n) continue;
                byte d = data[dispPos];
                if (d is >= 0x08 and < 0x80) Bump(hist, d);   // small positive field
            }
            else if (mod == 2)
            {
                if (dispPos + 4 > n) continue;
                uint d = BitConverter.ToUInt32(data, dispPos);
                if (d is >= MinOffset and <= MaxOffset) Bump(hist, d);
            }
        }

        return hist;
    }

    /// <summary>
    /// Base-relative [reg+disp] histogram: yalnızca <paramref name="baseVa"/> global pointer'ından
    /// yüklenen register üzerinden okunan alanları sayar. Heuristik tek-geçiş + pencere takibi:
    ///   - `8B /r` (mod=00,rm=101, disp32==baseVa) veya `A1` (mov eax,[moffs32]==baseVa) → base yükleme.
    ///   - Sonraki ~Window bayt içinde aynı register'dan `[reg+disp]` → o offset base'e ait sayılır.
    ///   - call/jmp/ret/leave görülünce register clobber kabul edilir (takip sıfırlanır).
    /// Tam disassembler değil; küme ayırt etmeye yeter (gürültü tüm offset'lere eşit yansır).
    /// </summary>
    private static Dictionary<uint, int> MineBaseRelative(byte[] data, uint baseVa)
    {
        var hist = new Dictionary<uint, int>();
        int n = data.Length;
        int baseReg = -1;     // base pointer'ı tutan register (-1 = yok)
        int basePos = 0;
        const int Window = 160;

        for (int i = 0; i + 2 < n; i++)
        {
            byte b = data[i];

            // Kontrol akışı: base register'ın bozulduğunu varsay.
            if (b is 0xE8 or 0xE9 or 0xEB or 0xC3 or 0xC2 or 0xC9 or 0xCC)
                baseReg = -1;

            // Base yükleme: mov r32, dword [disp32]  (8B /r, mod=00 rm=101)
            if (b == 0x8B && i + 5 < n && (data[i + 1] & 0xC7) == 0x05)
            {
                if (BitConverter.ToUInt32(data, i + 2) == baseVa)
                {
                    baseReg = (data[i + 1] >> 3) & 7;
                    basePos = i;
                }
            }
            // Base yükleme: mov eax, dword [moffs32]  (A1)
            else if (b == 0xA1 && i + 4 < n && BitConverter.ToUInt32(data, i + 1) == baseVa)
            {
                baseReg = 0;   // eax
                basePos = i;
            }

            if (baseReg < 0 || i - basePos > Window) continue;

            // [reg+disp] çöz ve reg == baseReg mi bak.
            int modrmPos;
            if (b == 0x0F && TwoByteModRm.Contains(data[i + 1])) modrmPos = i + 2;
            else if (OneByteModRm[b]) modrmPos = i + 1;
            else continue;
            if (modrmPos >= n) continue;

            byte modrm = data[modrmPos];
            int mod = modrm >> 6;
            int rm = modrm & 7;
            if (mod is 3 or 0) continue;     // disp gerek (mod 1 ya da 2)

            int memReg, dispPos;
            if (rm == 4)                      // SIB: base alanı düşük 3 bit
            {
                int sibPos = modrmPos + 1;
                if (sibPos >= n) continue;
                memReg = data[sibPos] & 7;
                dispPos = sibPos + 1;
            }
            else
            {
                memReg = rm;
                dispPos = modrmPos + 1;
            }
            if (memReg != baseReg) continue;

            if (mod == 1)
            {
                if (dispPos >= n) continue;
                byte d = data[dispPos];
                if (d is >= 0x08 and < 0x80) Bump(hist, d);
            }
            else // mod == 2
            {
                if (dispPos + 4 > n) continue;
                uint d = BitConverter.ToUInt32(data, dispPos);
                if (d is >= MinOffset and <= MaxOffset) Bump(hist, d);
            }
        }

        return hist;
    }

    private static void Bump(Dictionary<uint, int> hist, uint key) =>
        hist[key] = hist.GetValueOrDefault(key) + 1;

    private static bool[] BuildOneByteTable()
    {
        var table = new bool[256];
        // MOV r/m,r ; MOV r,r/m (byte+dword), LEA, TEST
        foreach (byte op in new byte[] { 0x88, 0x89, 0x8A, 0x8B, 0x8D, 0x84, 0x85, 0xC6, 0xC7 })
            table[op] = true;
        // ALU groups ADD/OR/ADC/SBB/AND/SUB/XOR/CMP in their r/m,r and r,r/m forms (00..3B).
        foreach (byte baseOp in new byte[] { 0x00, 0x08, 0x10, 0x18, 0x20, 0x28, 0x30, 0x38 })
            for (byte k = 0; k < 4; k++)
                table[(byte)(baseOp + k)] = true;
        // ALU with immediate (80/81/83), unary/test/mul (F6/F7), inc/dec/call/push group (FF).
        foreach (byte op in new byte[] { 0x80, 0x81, 0x83, 0xF6, 0xF7, 0xFF })
            table[op] = true;
        return table;
    }

    private static bool TryParseOffset(string hex, out uint result)
    {
        string trimmed = hex.Trim();
        if (trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) trimmed = trimmed[2..];
        return uint.TryParse(trimmed, System.Globalization.NumberStyles.HexNumber, null, out result);
    }

    private static int StatusRank(string status) => status switch
    {
        "absent" => 0, "rare" => 1, "too-small" => 2, "bad-hex" => 3, "used" => 4, _ => 5
    };

    private static int StatusRank2(string status) => status switch
    {
        "missing" => 0, "weak" => 1, "shifted" => 2, "skipped" => 3, "unchanged" => 4, _ => 5
    };
}
