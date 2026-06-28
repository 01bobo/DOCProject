using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace DOC_Project.PointerScanner;

/// <summary>
/// Stage 4: closes the "canlı doğrulama gerekir" loop. Attaches to the running client and
/// reads each absolute pointer/function/patch address to confirm it is valid in the live process,
/// rebasing for ASLR via the real main-module base address.
/// </summary>
public sealed class LiveMemoryVerifier
{
    private const int PROCESS_VM_READ = 0x0010;
    private const int PROCESS_QUERY_INFORMATION = 0x0400;
    private const uint PreferredImageBase = 0x00400000;

    private static readonly string[] ProcessNameHints =
        ["KnightOnLine", "KnightOnLine2613", "Knight", "KO", "KnightOnLine_unpacked"];

    public LiveVerifyResult Verify(PointerProfile profile)
    {
        var warnings = new List<string>();
        Process? target = FindClientProcess(warnings);

        if (target is null)
        {
            warnings.Add("Çalışan Knight Online istemcisi bulunamadı. Oyunu açıp tekrar deneyin.");
            return new LiveVerifyResult(false, null, null, "0", 0, 0, [], warnings);
        }

        long moduleBase;
        try
        {
            moduleBase = target.MainModule?.BaseAddress.ToInt64() ?? PreferredImageBase;
        }
        catch (Exception ex)
        {
            moduleBase = PreferredImageBase;
            warnings.Add("Modül tabanı okunamadı, 0x00400000 varsayıldı: " + ex.Message);
        }

        long rebase = moduleBase - PreferredImageBase;
        IntPtr handle = OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, target.Id);
        if (handle == IntPtr.Zero)
        {
            warnings.Add("OpenProcess başarısız (yönetici hakkı gerekebilir). Win32 hata: " + Marshal.GetLastWin32Error());
            return new LiveVerifyResult(true, target.Id, target.ProcessName, $"0x{moduleBase:X}", 0, 0, [], warnings);
        }

        var entries = new List<LiveVerifyEntry>();
        int readable = 0;
        try
        {
            foreach (PointerValue value in profile.Values)
            {
                if (value.Kind == PointerValueKind.Offset)
                {
                    entries.Add(new LiveVerifyEntry(value.Name, value.HexValue, value.Kind, false, null, "skipped-offset"));
                    continue;
                }

                if (!TryParseHex(value.HexValue, out uint va))
                {
                    entries.Add(new LiveVerifyEntry(value.Name, value.HexValue, value.Kind, false, null, "bad-hex"));
                    continue;
                }

                long actual = va + rebase;
                if (ReadDword(handle, actual, out uint word))
                {
                    readable++;
                    entries.Add(new LiveVerifyEntry(value.Name, value.HexValue, value.Kind, true, word, ClassifyRead(value.Kind, word)));
                }
                else
                {
                    entries.Add(new LiveVerifyEntry(value.Name, value.HexValue, value.Kind, false, null, "unreadable"));
                }
            }
        }
        finally
        {
            CloseHandle(handle);
        }

        int considered = entries.Count(e => e.Kind != PointerValueKind.Offset);
        return new LiveVerifyResult(true, target.Id, target.ProcessName, $"0x{moduleBase:X}", considered, readable, entries, warnings);
    }

    private static string ClassifyRead(PointerValueKind kind, uint word) => kind switch
    {
        PointerValueKind.PointerBase => word is >= 0x00010000 and < 0x80000000 ? "valid-pointer" : "readable-nonptr",
        PointerValueKind.SendFunction => "readable-code",
        PointerValueKind.PatchAddress => "readable-code",
        _ => "readable"
    };

    private static Process? FindClientProcess(List<string> warnings)
    {
        Process[] all = Process.GetProcesses();
        foreach (Process p in all)
        {
            string name = p.ProcessName;
            if (ProcessNameHints.Any(hint => name.Contains(hint, StringComparison.OrdinalIgnoreCase)))
                return p;
        }
        return null;
    }

    private static bool TryParseHex(string value, out uint result)
    {
        string trimmed = value.Trim();
        if (trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) trimmed = trimmed[2..];
        return uint.TryParse(trimmed, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result);
    }

    private static bool ReadDword(IntPtr handle, long address, out uint value)
    {
        byte[] buffer = new byte[4];
        bool ok = ReadProcessMemory(handle, new IntPtr(address), buffer, buffer.Length, out int read) && read == 4;
        value = ok ? BitConverter.ToUInt32(buffer, 0) : 0;
        return ok;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(int access, bool inheritHandle, int processId);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr handle, IntPtr baseAddress, byte[] buffer, int size, out int bytesRead);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);
}
