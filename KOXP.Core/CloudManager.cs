using System.Threading.Tasks;

namespace KOXP.Core;

// Dışa bağımlılık / tracker KALDIRILDI.
// Orijinal (cracked) sürüm burada:
//   - pointer'ları bir GitHub deposundan çekip yerel pointers.json değerlerini eziyordu,
//   - HWID + karakter adı + HP + zone + konum bilgisini bir Firebase trackera (phone-home) gönderiyordu.
// Bu sürümde her şey lokal ve senin kontrolünde; sınıf yalnızca çağrı imzalarını korumak için no-op.
public static class CloudManager
{
    public static string HWID = "LOCAL";

    public static Task FetchPointersFromCloud() => Task.CompletedTask;

    public static Task SendCloudHeartbeat() => Task.CompletedTask;
}
