using System;
using System.Text;
using KOXP.Win32;

namespace KOXP.Constants.Addresses;

public class AddressExtensions : Win32Api
{
	public static byte[] ReadByteArray(IntPtr Handle, int address, int length)
	{
		byte[] array = new byte[length];
		Win32Api.ReadProcessMemory(Handle, new IntPtr(address), array, length, 0);
		return array;
	}

	public static int Read4Byte(IntPtr Handle, IntPtr Address)
	{
		byte[] array = new byte[4];
		Win32Api.ReadProcessMemory(Handle, Address, array, 4, 0);
		return BitConverter.ToInt32(array, 0);
	}

	public static int Read4Byte(IntPtr Handle, long Address)
	{
		return Read4Byte(Handle, new IntPtr(Address));
	}

	public static int Read2Byte(IntPtr Handle, IntPtr Address)
	{
		byte[] array = new byte[2];
		Win32Api.ReadProcessMemory(Handle, Address, array, 2, 0);
		return BitConverter.ToInt32(array, 0);
	}

	public static int Read2Byte(IntPtr Handle, long Address)
	{
		return Read2Byte(Handle, new IntPtr(Address));
	}

	public static short ReadByte(IntPtr Handle, IntPtr Address)
	{
		byte[] array = new byte[2];
		Win32Api.ReadProcessMemory(Handle, Address, array, 1, 0);
		return BitConverter.ToInt16(array, 0);
	}

	public static float ReadFloat(IntPtr Handle, IntPtr Address)
	{
		byte[] array = new byte[4];
		Win32Api.ReadProcessMemory(Handle, Address, array, 4, 0);
		return BitConverter.ToSingle(array, 0);
	}

	public static string ReadString(IntPtr Handle, IntPtr Address, int Size)
	{
		byte[] array = new byte[Size];
		Win32Api.ReadProcessMemory(Handle, Address, array, Size, 0);
		return Encoding.Default.GetString(array);
	}

	public static string ReadString(IntPtr Handle, long Address, int Size)
	{
		return ReadString(Handle, new IntPtr(Address), Size);
	}

	public static byte[] ReadByteArray(int address, int length)
	{
		return ReadByteArray(Handle.GameProcessHandle, address, length);
	}

	public static int Read4Byte(IntPtr Address)
	{
		return Read4Byte(Handle.GameProcessHandle, Address);
	}

	public static int Read4Byte(long Address)
	{
		return Read4Byte(new IntPtr(Address));
	}

	public static int Read2Byte(IntPtr Address)
	{
		return Read4Byte(Handle.GameProcessHandle, Address);
	}

	public static int Read2Byte(long Address)
	{
		return Read4Byte(new IntPtr(Address));
	}

	public static short ReadByte(IntPtr Address)
	{
		return ReadByte(Handle.GameProcessHandle, Address);
	}

	public static short ReadByte(long Address)
	{
		return ReadByte(new IntPtr(Address));
	}

	public static float ReadFloat(IntPtr Address)
	{
		return ReadFloat(Handle.GameProcessHandle, Address);
	}

	public static float ReadFloat(long Address)
	{
		return ReadFloat(new IntPtr(Address));
	}

	public static string ReadString(IntPtr Address, int Size)
	{
		return ReadString(Handle.GameProcessHandle, Address, Size);
	}

	public static string ReadString(long Address, int Size)
	{
		return ReadString(new IntPtr(Address), Size);
	}
}
