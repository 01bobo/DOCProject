using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace DOC_Project.PointerScanner;

/// <summary>
/// Stage 1: parses an IDA <c>.idc</c> companion file (<c>set_name(0xADDR, "name");</c> lines)
/// into an address→symbol map so dump candidates can be auto-named instead of guessed.
/// Results are cached per file path + last-write-time because the .idc files are large (50-60 MB).
/// </summary>
public sealed class SymbolIndex
{
    private static readonly ConcurrentDictionary<string, (DateTime Stamp, SymbolIndex Index)> Cache = new();

    private readonly Dictionary<uint, string> _byAddress;
    private readonly uint[] _sortedAddresses;
    private readonly Dictionary<string, uint> _byName;

    public string? Source { get; }
    public int Count => _byAddress.Count;
    public IReadOnlyDictionary<string, uint> ByName => _byName;

    private SymbolIndex(Dictionary<uint, string> byAddress, Dictionary<string, uint> byName, string? source)
    {
        _byAddress = byAddress;
        _byName = byName;
        _sortedAddresses = byAddress.Keys.ToArray();
        Array.Sort(_sortedAddresses);
        Source = source;
    }

    public static SymbolIndex Empty { get; } = new([], [], null);

    /// <summary>Finds and loads the <c>&lt;image&gt;.idc</c> sitting next to a dumped executable.</summary>
    public static SymbolIndex LoadForImage(string imagePath)
    {
        string idcPath = imagePath + ".idc";
        if (!File.Exists(idcPath)) return Empty;

        DateTime stamp = File.GetLastWriteTimeUtc(idcPath);
        if (Cache.TryGetValue(idcPath, out var cached) && cached.Stamp == stamp)
            return cached.Index;

        SymbolIndex index = Parse(idcPath);
        Cache[idcPath] = (stamp, index);
        return index;
    }

    private static SymbolIndex Parse(string idcPath)
    {
        var byAddress = new Dictionary<uint, string>();
        var byName = new Dictionary<string, uint>(StringComparer.Ordinal);
        Regex pattern = SetNameRegex;

        foreach (string line in File.ReadLines(idcPath))
        {
            if (!line.Contains("_name(", StringComparison.Ordinal)) continue;
            Match match = pattern.Match(line);
            if (!match.Success) continue;
            if (!uint.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.HexNumber, null, out uint address))
                continue;

            string name = match.Groups[2].Value;
            byAddress[address] = name;
            byName[name] = address;
        }

        return new SymbolIndex(byAddress, byName, idcPath);
    }

    public string? Exact(uint address) => _byAddress.TryGetValue(address, out string? name) ? name : null;

    /// <summary>
    /// Returns the symbol exactly at <paramref name="address"/>, or the nearest one below it
    /// within <paramref name="window"/> bytes formatted as <c>name+0xNN</c>. Null if nothing close.
    /// </summary>
    public string? Describe(uint address, uint window = 0x80)
    {
        if (_byAddress.TryGetValue(address, out string? exact)) return exact;
        if (_sortedAddresses.Length == 0) return null;

        int lo = 0, hi = _sortedAddresses.Length - 1, found = -1;
        while (lo <= hi)
        {
            int mid = (lo + hi) >> 1;
            if (_sortedAddresses[mid] <= address) { found = mid; lo = mid + 1; }
            else hi = mid - 1;
        }

        if (found < 0) return null;
        uint baseAddress = _sortedAddresses[found];
        uint delta = address - baseAddress;
        if (delta == 0) return _byAddress[baseAddress];
        if (delta > window) return null;
        return $"{_byAddress[baseAddress]}+0x{delta:X}";
    }

    /// <summary>Auto-generated symbol names (sub_, loc_, def_, jpt_, byte_, dword_, …) are not stable
    /// across game builds, so the diff/migration generator skips them.</summary>
    public static bool IsStableName(string name)
    {
        ReadOnlySpan<string> autoPrefixes =
        [
            "sub_", "loc_", "locret_", "def_", "jpt_", "unk_", "byte_", "word_", "dword_", "qword_",
            "off_", "flt_", "dbl_", "stru_", "asc_", "j_", "nullsub_", "algn_", "xmmword_", "unknown_libname_"
        ];
        foreach (string prefix in autoPrefixes)
            if (name.StartsWith(prefix, StringComparison.Ordinal))
                return false;
        return name.Length > 2;
    }

    private static readonly Regex SetNameRegex = new(
        @"(?:set_name|MakeName(?:Ex)?)\s*\(\s*0x([0-9A-Fa-f]+)\s*,\s*""((?:\\.|[^""\\])*)""",
        RegexOptions.Compiled);
}
