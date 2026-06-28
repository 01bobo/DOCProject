using System;
using System.Text;
using System.Threading.Tasks;
using KOXP.Core;
using KOXP.Core.Processor;
using KOXP.Win32;

namespace KOXP.Constants.Addresses;

public class AddressHandler : Handle
{
	public static void WriteFloat(IntPtr Handle, IntPtr Address, float Value)
	{
		Win32Api.WriteProcessMemory(Handle, Address, BitConverter.GetBytes(Value), 4L, 0u);
	}

	public static void Write4Byte(IntPtr Handle, IntPtr Address, int Value)
	{
		Win32Api.WriteProcessMemory(Handle, Address, BitConverter.GetBytes(Value), 4L, 0u);
	}

	public static void WriteFloat(long Address, float Value)
	{
		if (Functions.DEBUG)
		{
			Functions.log($"Address: {Address}, Value: {Value}");
		}
		WriteFloat(Handle.GameProcessHandle, new IntPtr(Address), Value);
	}

	public static void Write4Byte(long Address, int Value)
	{
		if (Functions.DEBUG)
		{
			Functions.log($"Address: {Address}, Value: {Value}");
		}
		Write4Byte(Handle.GameProcessHandle, new IntPtr(Address), Value);
	}

	public static async Task WriteByte(int address, int val)
	{
		try
		{
			byte[] bytes = BitConverter.GetBytes(val);
			Win32Api.VirtualProtectEx(Handle.GameProcessHandle, (IntPtr)address, (int)(uint)(UIntPtr)(ulong)bytes.Length, 64u, out var lpflOldProtect);
			Win32Api.WriteProcessMemory(Handle.GameProcessHandle, (IntPtr)address, bytes, 1, out var _);
			Win32Api.VirtualProtectEx(Handle.GameProcessHandle, (IntPtr)address, (int)(uint)(UIntPtr)(ulong)bytes.Length, lpflOldProtect, out lpflOldProtect);
		}
		catch (Exception)
		{
		}
		await Task.CompletedTask;
	}

	public static void WriteString(IntPtr Address, string Value)
	{
		byte[] bytes = Encoding.Default.GetBytes(Value + "\0");
		IntPtr zero = IntPtr.Zero;
		Win32Api.WriteProcessMemory(Handle.GameProcessHandle, Address, bytes, bytes.Length, (uint)(int)zero);
	}

	public static void ExecuteRemoteCode(string Code)
	{
		IntPtr intPtr = Win32Api.VirtualAllocEx(Handle.GameProcessHandle, IntPtr.Zero, 1, 4096, 64);
		byte[] array = Helper.StringToByte(Code);
		Win32Api.WriteProcessMemory(Handle.GameProcessHandle, intPtr, array, array.Length, 0u);
		IntPtr intPtr2 = Win32Api.CreateRemoteThread(Handle.GameProcessHandle, IntPtr.Zero, 0u, intPtr, IntPtr.Zero, 0u, IntPtr.Zero);
		if (intPtr2 != IntPtr.Zero)
		{
			Win32Api.WaitForSingleObject(intPtr2, uint.MaxValue);
		}
		Win32Api.CloseHandle(intPtr2);
		Win32Api.VirtualFreeEx(Handle.GameProcessHandle, intPtr, 0, 32768);
	}

	public static async Task SendPacket(byte[] Packet)
	{
		IntPtr intPtr = Win32Api.VirtualAllocEx(Handle.GameProcessHandle, IntPtr.Zero, 1, 4096, 64);
		if (Functions.DEBUG)
		{
			Functions.log("VAM Address: " + Helper.AlignDWORD(intPtr));
		}
		Win32Api.WriteProcessMemory(Handle.GameProcessHandle, intPtr, Packet, Packet.Length, 0u);
		ExecuteRemoteCode("608B0D" + Helper.AlignDWORD(Address.KO_PTR_PKT) + "68" + Helper.AlignDWORD(Packet.Length) + "68" + Helper.AlignDWORD(intPtr) + "BF" + Helper.AlignDWORD(Address.KO_SND_FNC) + "FFD761C3");
		if (intPtr == IntPtr.Zero)
		{
			if (Functions.DEBUG)
			{
				Functions.log(">>> Error commiting memory: " + Helper.AlignDWORD(intPtr));
			}
			Win32Api.VirtualFreeEx(Handle.GameProcessHandle, intPtr, 0, 32768);
		}
		else
		{
			Win32Api.VirtualFreeEx(Handle.GameProcessHandle, intPtr, 0, 32768);
			await Task.CompletedTask;
		}
	}

	public static async void SendPacket(string Packet)
	{
		Functions.logPacket(Packet);
		await SendPacket(Helper.StringToByte(Packet));
	}
}
