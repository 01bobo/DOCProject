using System;
using System.Windows.Forms;
using KOXP.Win32;

namespace KOXP.Constants;

public class Handle : Win32Api
{
	public static int GamePID { get; set; }

	public static IntPtr GameProcessHandle { get; set; }

	public static bool AttachProccess(string WindowsName)
	{
		GameProcessHandle = GetHandle(WindowsName);
		if (GameProcessHandle == IntPtr.Zero)
		{
			MessageBox.Show("Handle error.");
			return false;
		}
		return true;
	}

	public static IntPtr GetHandle(string title)
	{
		Win32Api.GetWindowThreadProcessId(Win32Api.FindWindow(null, title), out var lpdwProcessId);
		GamePID = lpdwProcessId;
		return Win32Api.OpenProcess(ProcessAccessFlags.All, bInheritHandle: false, lpdwProcessId);
	}
}
