using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace DOC_Project.PointerScanner;

public static class PointerScannerEndpoints
{
    public static IEndpointRouteBuilder MapPointerScannerEndpoints(
        this IEndpointRouteBuilder endpoints,
        PointerScannerService service)
    {
        endpoints.MapGet("/api/pointer-scanner/profile", () => Results.Ok(service.GetProfile()));

        endpoints.MapGet("/api/pointer-scanner/migrations", () => Results.Ok(service.GetAddressMigrations()));

        endpoints.MapPut("/api/pointer-scanner/profile", (PointerProfile request) =>
        {
            try
            {
                return Results.Ok(service.SaveProfile(request));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        endpoints.MapGet("/api/pointer-scanner/dumps", () => Results.Ok(service.ListDumps()));

        endpoints.MapPost("/api/pointer-scanner/analyze", (AnalyzeDumpRequest request) =>
        {
            try
            {
                return Results.Ok(service.AnalyzeDump(request.FullPath));
            }
            catch (Exception ex) when (ex is InvalidOperationException or FileNotFoundException or InvalidDataException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Stage 4: auto-generate the migration table by diffing two builds' symbol tables.
        endpoints.MapPost("/api/pointer-scanner/diff", (DiffDumpRequest request) =>
        {
            try
            {
                return Results.Ok(service.DiffDumps(request.OldPath, request.NewPath));
            }
            catch (Exception ex) when (ex is InvalidOperationException or FileNotFoundException or InvalidDataException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Stage 4: verify the stored profile against the running client.
        endpoints.MapPost("/api/pointer-scanner/verify-live", () =>
        {
            try
            {
                return Results.Ok(service.VerifyLive());
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Offset Tracker: single-build self-validation of every KO_OFF_* by access frequency.
        endpoints.MapPost("/api/pointer-scanner/offsets/validate", (AnalyzeDumpRequest request) =>
        {
            try
            {
                return Results.Ok(service.ValidateOffsets(request.FullPath));
            }
            catch (Exception ex) when (ex is InvalidOperationException or FileNotFoundException or InvalidDataException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Offset Tracker: dışarıdan verilen keyfi offset setini bu build'de sorgula (salt-okunur).
        endpoints.MapPost("/api/pointer-scanner/offsets/query", (OffsetQueryRequest request) =>
        {
            try
            {
                return Results.Ok(service.QueryOffsets(request.Values ?? new Dictionary<string, string>(), request.FullPath));
            }
            catch (Exception ex) when (ex is InvalidOperationException or FileNotFoundException or InvalidDataException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Offset Tracker: base'e özel analiz — offset gerçekten KO_PTR_CHR base'inden mi okunuyor?
        endpoints.MapPost("/api/pointer-scanner/offsets/query-base", (BaseQueryRequest request) =>
        {
            try
            {
                return Results.Ok(service.QueryOffsetsByBase(
                    request.Values ?? new Dictionary<string, string>(),
                    request.BasePointer, request.BaseVa, request.FullPath));
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or FileNotFoundException or InvalidDataException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Offset Tracker: iki base'e (CHR + FLDB) göre sınıflandırma — common/chr-only/fldb-only.
        endpoints.MapPost("/api/pointer-scanner/offsets/query-dual", (DualQueryRequest request) =>
        {
            try
            {
                return Results.Ok(service.QueryOffsetsDual(
                    request.Values ?? new Dictionary<string, string>(),
                    request.ChrPointer, request.ChrVa, request.FldbPointer, request.FldbVa, request.FullPath));
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or FileNotFoundException or InvalidDataException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Offset Tracker: cross-build tracking (unchanged / shifted-by-Δ / missing).
        endpoints.MapPost("/api/pointer-scanner/offsets/track", (DiffDumpRequest request) =>
        {
            try
            {
                return Results.Ok(service.TrackOffsets(request.OldPath, request.NewPath));
            }
            catch (Exception ex) when (ex is InvalidOperationException or FileNotFoundException or InvalidDataException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Bulunan değerleri botla paylaşılan pointers.json'a yaz.
        endpoints.MapPost("/api/pointer-scanner/apply", (ApplyRequest request) =>
        {
            try
            {
                var requested = request.Values ?? new Dictionary<string, string>();
                var applied = service.ApplyValues(requested);
                // pointers.json'a yazdıktan sonra botun bellekteki Address alanlarını dosyadan
                // tazele: [00] sekmesi anında yeni değerleri gösterir ve [00] "Kaydet" eski
                // değerleri geri yazıp scanner'ın yazdıklarını EZMEZ.
                KOXP.Constants.Address.LoadPointers();

                // Hangi adlar bota GERÇEKTEN uygulandı (Address.cs'te karşılığı olan) vs
                // dosyaya yazıldı ama bot tanımıyor (Address'te yok -> eşleme gerekiyor)?
                var addressFields = new HashSet<string>(
                    typeof(KOXP.Constants.Address)
                        .GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public)
                        .Where(f => f.FieldType == typeof(int))
                        .Select(f => f.Name),
                    StringComparer.Ordinal);
                var appliedToBot = requested.Keys.Where(addressFields.Contains).OrderBy(k => k).ToArray();
                var unmapped = requested.Keys.Where(k => !addressFields.Contains(k)).OrderBy(k => k).ToArray();

                return Results.Ok(new { profile = applied, appliedToBot, unmapped });
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        return endpoints;
    }

    public sealed record AnalyzeDumpRequest(string? FullPath);

    public sealed record OffsetQueryRequest(Dictionary<string, string>? Values, string? FullPath);

    public sealed record BaseQueryRequest(
        Dictionary<string, string>? Values, string? BasePointer, string? BaseVa, string? FullPath);

    public sealed record DualQueryRequest(
        Dictionary<string, string>? Values, string? ChrPointer, string? ChrVa,
        string? FldbPointer, string? FldbVa, string? FullPath);

    public sealed record DiffDumpRequest(string? OldPath, string? NewPath);

    public sealed record ApplyRequest(Dictionary<string, string>? Values);
}
