namespace KOXP.Core.Processor;

// Dışa bağımlılık kaldırıldı. Orijinal (cracked) sürüm bir sunucudan version.json çekip
// güncellemeyi indirerek çalışan exe'yi değiştiren bir auto-updater içeriyordu.
// Bu sürümde tamamen lokaliz; metot no-op.
public static class VersionManager
{
    public static void CheckVersion(string currentVersion)
    {
    }
}
