using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;
using System.Text.Json;

namespace DOC_Project.PointerScanner;

public sealed class PointerProfileStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _path;

    public PointerProfileStore(string path) => _path = Path.GetFullPath(path);

    public PointerProfile Load()
    {
        if (!File.Exists(_path))
        {
            // pointers.json yoksa dosyayı OLUŞTURMA (botun dosyasını ezmemek için); bellekte varsayılan döndür.
            return DefaultPointerCatalog.CreateFromRecoveredDefaults();
        }

        string json = File.ReadAllText(_path);
        PointerProfile? rich = null;
        try { rich = JsonSerializer.Deserialize<PointerProfile>(json, JsonOptions); } catch { }
        if (rich is not null && rich.Values is { Count: > 0 }) return rich;

        Dictionary<string, string>? flat = JsonSerializer.Deserialize<Dictionary<string, string>>(json, JsonOptions);
        return new PointerProfile(
            "flat-import",
            DateTimeOffset.Now,
            _path,
            (flat ?? []).Select(pair => new PointerValue(
                pair.Key,
                NormalizeHex(pair.Value),
                GuessKind(pair.Key),
                "flat-json",
                "unvalidated")).ToArray());
    }

    public void Save(PointerProfile profile)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path) ?? ".");
        // DOC_Project'in pointers.json'u ile uyumlu DÜZ format (name -> HEX). Address.LoadPointers bunu okur,
        // [00] sekmesi de aynı dosyayı kullanır → tek doğruluk kaynağı.
        var flat = profile.Values.ToDictionary(
            value => value.Name,
            value => NormalizeHex(value.HexValue),
            StringComparer.Ordinal);
        string temporaryPath = _path + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(flat, JsonOptions));
        File.Move(temporaryPath, _path, true);
    }

    public IReadOnlyDictionary<string, int> ExportFlat()
    {
        return Load().Values.ToDictionary(
            value => value.Name,
            // Parse as uint then reinterpret: addresses >= 0x80000000 overflow a signed int.
            value => unchecked((int)uint.Parse(NormalizeHex(value.HexValue), NumberStyles.HexNumber, CultureInfo.InvariantCulture)),
            StringComparer.Ordinal);
    }

    private static PointerValueKind GuessKind(string name)
    {
        if (name.Contains("_OFF_", StringComparison.OrdinalIgnoreCase)) return PointerValueKind.Offset;
        if (name.Contains("FNC", StringComparison.OrdinalIgnoreCase)) return PointerValueKind.SendFunction;
        if (name.Contains("PTR", StringComparison.OrdinalIgnoreCase)) return PointerValueKind.PointerBase;
        return PointerValueKind.Unknown;
    }

    private static string NormalizeHex(string value)
    {
        string trimmed = value.Trim();
        if (trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) trimmed = trimmed[2..];
        if (trimmed.Length == 0) return "0";
        if (!trimmed.All(Uri.IsHexDigit))
            throw new ArgumentException($"Geçersiz hex değer: {value}");
        return trimmed.ToUpperInvariant();
    }
}
