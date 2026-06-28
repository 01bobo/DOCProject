using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace DOC_Project.PointerScanner;

/// <summary>
/// Stage 4: aligns two builds by their IDA symbol names and emits the old→new address table
/// automatically, so the hand-maintained <see cref="AddressMigrationCatalog"/> can be regenerated
/// instead of typed by hand after every client patch.
/// </summary>
public sealed class DumpDiffService
{
    public DumpDiffResult Diff(string oldImagePath, string newImagePath)
    {
        var warnings = new List<string>();
        SymbolIndex oldSymbols = SymbolIndex.LoadForImage(oldImagePath);
        SymbolIndex newSymbols = SymbolIndex.LoadForImage(newImagePath);

        if (oldSymbols.Count == 0)
            warnings.Add($"Eski sürüm için .idc bulunamadı: {Path.GetFileName(oldImagePath)}.idc");
        if (newSymbols.Count == 0)
            warnings.Add($"Yeni sürüm için .idc bulunamadı: {Path.GetFileName(newImagePath)}.idc");

        var entries = new List<DumpDiffEntry>();
        int moved = 0, same = 0, compared = 0;

        foreach ((string name, uint oldAddress) in oldSymbols.ByName)
        {
            if (!SymbolIndex.IsStableName(name)) continue;
            if (!newSymbols.ByName.TryGetValue(name, out uint newAddress)) continue;

            compared++;
            if (oldAddress == newAddress)
            {
                same++;
                continue;
            }

            moved++;
            entries.Add(new DumpDiffEntry(
                name,
                oldAddress,
                newAddress,
                (long)newAddress - oldAddress,
                "moved"));
        }

        if (compared == 0 && oldSymbols.Count > 0 && newSymbols.Count > 0)
            warnings.Add("İki sürümde ortak kararlı sembol bulunamadı; isimlendirme şemaları farklı olabilir.");

        var ordered = entries
            .OrderBy(e => e.NewAddress)
            .ToArray();

        IReadOnlyList<string> generated = ordered
            .Take(800)
            .Select(e => $"        M(\"{Escape(e.Symbol)}\", \"{e.OldAddress:X8}\", \"{e.NewAddress:X8}\", \"{Categorize(e.Symbol)}\", \"auto-diff: {Path.GetFileName(oldImagePath)} -> {Path.GetFileName(newImagePath)}\"),")
            .ToArray();

        return new DumpDiffResult(
            Path.GetFileName(oldImagePath),
            Path.GetFileName(newImagePath),
            oldSymbols.Count,
            newSymbols.Count,
            compared,
            moved,
            same,
            ordered.Take(500).ToArray(),
            generated,
            warnings);
    }

    private static string Categorize(string symbol)
    {
        if (symbol.StartsWith("??_7", StringComparison.Ordinal)) return "vtable";
        if (symbol.StartsWith("?", StringComparison.Ordinal)) return "function";
        if (symbol.StartsWith("a", StringComparison.Ordinal) && symbol.Length > 1 && char.IsUpper(symbol[1])) return "string/data";
        return "symbol";
    }

    private static string Escape(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal);
}
