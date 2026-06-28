#define TRACE
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace KOXP.Data;

public class TableService
{
	private static class ColumnTypes
	{
		public const int SignedByte = 1;

		public const int UnsignedByte = 2;

		public const int SignedShort = 3;

		public const int UnsignedShort = 4;

		public const int SignedInteger = 5;

		public const int UnsignedInteger = 6;

		public const int String = 7;

		public const int Float = 8;

		public const int Double = 9;

		public const int SignedLong = 10;

		public const int UnsignedLong = 11;

		public static string GetColumnTypeNameFromFullName(string name)
		{
			return name switch
			{
				"System.UInt64" => "(unsigned long)", 
				"System.Int64" => "(signed long)", 
				"System.Double" => "(double)", 
				"System.Single" => "(float)", 
				"System.UInt32" => "(unsigned integer)", 
				"System.Int32" => "(signed integer)", 
				"System.UInt16" => "(unsigned short)", 
				"System.Int16" => "(signed short)", 
				"System.SByte" => "(signed byte)", 
				"System.Byte" => "(unsigned byte)", 
				"System.String" => "(string)", 
				_ => "(unknown)", 
			};
		}

		public static int GetColumnTypeFromFullName(string name)
		{
			switch (name)
			{
			case "System.UInt64":
				return 11;
			case "System.Int64":
				return 10;
			case "System.Double":
				return 9;
			case "System.Single":
				return 8;
			case "System.UInt32":
				return 6;
			case "System.Int32":
				return 5;
			case "System.UInt16":
				return 4;
			case "System.Int16":
				return 3;
			case "System.SByte":
				return 1;
			case "System.Byte":
				return 2;
			case "System.String":
				return 7;
			default:
				Trace.Assert(condition: false, "GetColumnTypeFromFullName() - Unknown type.");
				return -1;
			}
		}
	}

	private static ushort _volatileKey = 1048;

	private const ushort CipherKey1 = 32833;

	private const ushort CipherKey2 = 6148;

	private static readonly byte[] _key = new byte[768]
	{
		0, 0, 1, 1, 1, 0, 0, 0, 1, 1,
		0, 1, 1, 1, 0, 1, 1, 1, 1, 1,
		1, 0, 0, 0, 0, 1, 0, 1, 0, 1,
		1, 1, 1, 0, 0, 0, 0, 0, 1, 1,
		0, 0, 0, 0, 1, 1, 1, 1, 1, 1,
		0, 1, 0, 1, 1, 1, 1, 1, 1, 1,
		1, 0, 0, 0, 1, 0, 0, 1, 0, 0,
		0, 0, 0, 0, 1, 0, 0, 1, 0, 0,
		1, 0, 0, 0, 0, 1, 1, 1, 1, 0,
		0, 1, 1, 1, 1, 0, 0, 0, 0, 1,
		1, 1, 1, 0, 1, 0, 1, 0, 1, 1,
		1, 1, 1, 1, 1, 1, 0, 1, 1, 0,
		0, 1, 0, 1, 1, 1, 0, 1, 0, 0,
		1, 1, 0, 1, 0, 0, 1, 1, 0, 0,
		0, 1, 1, 1, 1, 1, 1, 1, 1, 1,
		1, 0, 0, 1, 1, 1, 0, 1, 0, 0,
		0, 0, 0, 0, 1, 1, 1, 1, 0, 1,
		1, 0, 1, 1, 1, 0, 1, 1, 0, 0,
		0, 0, 0, 0, 1, 1, 1, 0, 1, 0,
		0, 1, 0, 1, 1, 0, 1, 0, 1, 1,
		1, 0, 0, 0, 0, 1, 1, 1, 0, 1,
		1, 0, 1, 1, 0, 0, 0, 0, 0, 0,
		0, 0, 1, 0, 1, 1, 1, 1, 1, 1,
		0, 1, 0, 1, 0, 0, 1, 1, 1, 1,
		1, 1, 0, 0, 1, 0, 0, 0, 1, 1,
		0, 1, 1, 0, 0, 0, 1, 0, 1, 1,
		1, 1, 1, 1, 1, 0, 1, 0, 1, 1,
		1, 0, 1, 0, 0, 1, 0, 1, 0, 1,
		1, 0, 1, 1, 0, 0, 0, 0, 1, 0,
		1, 1, 0, 1, 0, 1, 1, 0, 1, 0,
		1, 0, 1, 1, 0, 1, 1, 1, 1, 0,
		1, 0, 1, 1, 0, 0, 1, 0, 0, 1,
		0, 1, 0, 0, 1, 1, 1, 1, 0, 1,
		1, 0, 0, 0, 1, 1, 1, 0, 1, 0,
		0, 1, 1, 0, 0, 1, 1, 1, 1, 1,
		1, 0, 1, 0, 1, 0, 0, 0, 1, 1,
		0, 1, 0, 1, 1, 1, 1, 0, 1, 1,
		0, 0, 1, 0, 1, 0, 0, 0, 0, 1,
		1, 0, 0, 0, 0, 0, 1, 1, 1, 1,
		0, 0, 1, 0, 1, 1, 0, 0, 1, 1,
		0, 1, 0, 0, 0, 1, 1, 1, 1, 0,
		0, 1, 0, 0, 0, 0, 1, 0, 0, 0,
		1, 1, 0, 0, 0, 1, 1, 1, 1, 1,
		1, 0, 0, 0, 1, 0, 0, 0, 1, 1,
		0, 1, 0, 1, 1, 1, 0, 0, 0, 1,
		1, 1, 1, 1, 1, 1, 1, 1, 0, 0,
		1, 1, 0, 1, 1, 0, 0, 1, 1, 1,
		1, 0, 1, 0, 0, 1, 0, 1, 0, 0,
		1, 1, 1, 0, 1, 1, 0, 1, 0, 1,
		1, 0, 0, 0, 0, 1, 1, 1, 1, 1,
		0, 1, 0, 0, 0, 0, 0, 1, 1, 0,
		0, 1, 0, 1, 1, 0, 0, 1, 1, 0,
		1, 1, 1, 1, 1, 0, 0, 1, 1, 0,
		0, 1, 0, 1, 1, 0, 1, 1, 0, 0,
		1, 1, 1, 1, 1, 0, 1, 1, 1, 0,
		0, 1, 0, 0, 1, 1, 1, 0, 1, 1,
		1, 1, 0, 1, 1, 0, 0, 0, 0, 0,
		0, 0, 0, 1, 0, 1, 1, 1, 0, 1,
		1, 1, 1, 1, 0, 0, 1, 1, 0, 0,
		1, 1, 0, 0, 1, 1, 0, 0, 1, 1,
		1, 0, 0, 0, 0, 0, 1, 0, 0, 1,
		1, 0, 0, 1, 0, 1, 1, 0, 1, 1,
		0, 1, 1, 0, 1, 0, 1, 0, 1, 1,
		1, 1, 1, 0, 0, 1, 1, 1, 1, 0,
		1, 1, 0, 0, 1, 1, 0, 1, 1, 0,
		1, 0, 1, 1, 0, 1, 0, 0, 1, 0,
		1, 0, 1, 1, 1, 0, 0, 0, 0, 1,
		0, 1, 0, 1, 0, 1, 1, 0, 1, 1,
		0, 1, 1, 1, 0, 0, 1, 0, 1, 1,
		0, 0, 1, 1, 1, 0, 1, 1, 1, 1,
		0, 0, 1, 0, 0, 1, 0, 0, 0, 0,
		1, 0, 1, 1, 0, 1, 0, 0, 1, 1,
		0, 1, 1, 1, 0, 1, 0, 1, 0, 0,
		0, 0, 1, 1, 1, 0, 1, 1, 1, 1,
		1, 1, 0, 1, 1, 1, 1, 1, 0, 0,
		1, 1, 1, 0, 1, 0, 1, 0, 0, 1,
		0, 1, 0, 0, 0, 1, 1, 0
	};

	private static readonly byte[] ExpansionOperationMatrix = new byte[48]
	{
		32, 1, 2, 3, 4, 5, 4, 5, 6, 7,
		8, 9, 8, 9, 10, 11, 12, 13, 12, 13,
		14, 15, 16, 17, 16, 17, 18, 19, 20, 21,
		20, 21, 22, 23, 24, 25, 24, 25, 26, 27,
		28, 29, 28, 29, 30, 31, 32, 1
	};

	private static readonly byte[] Permutation = new byte[32]
	{
		16, 7, 20, 21, 29, 12, 28, 17, 1, 15,
		23, 26, 5, 18, 31, 10, 2, 8, 24, 14,
		32, 27, 3, 9, 19, 13, 30, 6, 22, 11,
		4, 25
	};

	private static int UnknownInteger { get; set; }

	private static byte UnknownByte { get; set; }

	public List<List<string>> GetList(DataTable dataTable)
	{
		return (from x in dataTable.AsEnumerable()
			select x.ItemArray?.Select((object y) => y?.ToString())?.ToList()).ToList();
	}

	public DataTable GetTable(string path)
	{
		FileInfo fileInfo = new FileInfo(path);
		if (!fileInfo.Exists)
		{
			return null;
		}
		byte[] data = File.ReadAllBytes(fileInfo.FullName);
		Decode(ref data);
		return GetTableFromDecodedBytes(data, fileInfo.Name);
	}

	public List<string> GetTables(string path)
	{
		return (from x in Directory.GetFiles(path)
			where x.EndsWith(".tbl")
			select new FileInfo(x).Name).ToList();
	}

	public bool SaveTable(DataTable data, string path)
	{
		return Save(data, path);
	}

	private static bool Save(DataTable data, string path)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
		fileStream.Seek(0L, SeekOrigin.Begin);
		using BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		if (NewTableStructure())
		{
			binaryWriter.Write(UnknownInteger);
			binaryWriter.Write(UnknownByte);
		}
		binaryWriter.Write(BitConverter.GetBytes(data.Columns.Count));
		foreach (DataColumn column in data.Columns)
		{
			binaryWriter.Write(ColumnTypes.GetColumnTypeFromFullName(column.DataType.FullName));
		}
		binaryWriter.Write(BitConverter.GetBytes(data.Rows.Count));
		foreach (DataRow row in data.Rows)
		{
			int num = 0;
			object[] itemArray = row.ItemArray;
			foreach (object obj in itemArray)
			{
				DataColumn dataColumn2 = data.Columns[num++];
				switch (dataColumn2.DataType.FullName)
				{
				case "System.UInt64":
					binaryWriter.Write(BitConverter.GetBytes((ulong)obj));
					break;
				case "System.Int64":
					binaryWriter.Write(BitConverter.GetBytes((long)obj));
					break;
				case "System.Double":
					binaryWriter.Write(BitConverter.GetBytes((double)obj));
					break;
				case "System.Single":
					binaryWriter.Write(BitConverter.GetBytes((float)obj));
					break;
				case "System.UInt32":
					binaryWriter.Write(BitConverter.GetBytes((uint)obj));
					break;
				case "System.Int32":
					binaryWriter.Write(BitConverter.GetBytes((int)obj));
					break;
				case "System.UInt16":
					binaryWriter.Write(BitConverter.GetBytes((ushort)obj));
					break;
				case "System.Int16":
					binaryWriter.Write(BitConverter.GetBytes((short)obj));
					break;
				case "System.SByte":
					binaryWriter.Write((sbyte)obj);
					break;
				case "System.Byte":
					binaryWriter.Write((byte)obj);
					break;
				case "System.String":
					if (!(obj is string text))
					{
						binaryWriter.Write(0);
					}
					else if (!string.IsNullOrEmpty(text))
					{
						byte[] bytes = Encoding.Default.GetBytes(text);
						binaryWriter.Write(bytes.Length);
						byte[] array = bytes;
						foreach (byte value in array)
						{
							binaryWriter.Write(value);
						}
					}
					else
					{
						binaryWriter.Write(0);
					}
					break;
				default:
					Trace.Assert(condition: false, "KOTableFile::Save() - Unknown type.");
					break;
				}
			}
		}
		Encode(fileStream);
		return true;
	}

	private static void EncodeStandart(FileStream plainStream)
	{
		plainStream.Seek(0L, SeekOrigin.Begin);
		int num = plainStream.ReadByte();
		_volatileKey = 1048;
		while (num != -1)
		{
			plainStream.Seek(-1L, SeekOrigin.Current);
			byte b = (byte)((uint)num & 0xFFu);
			byte b2 = (byte)((_volatileKey & 0xFF00) >> 8);
			byte b3 = (byte)(b2 ^ b);
			_volatileKey = (ushort)((b3 + _volatileKey) * 32833 + 6148);
			plainStream.WriteByte(b3);
			num = plainStream.ReadByte();
		}
	}

	private static bool NewTableStructure()
	{
		return true;
	}

	private static void Encode(FileStream plainStream)
	{
		byte[] array = new byte[16]
		{
			76, 38, 67, 127, 128, 241, 87, 152, 121, 252,
			175, 38, 134, 214, 32, 142
		};
		long length = plainStream.Length;
		byte[] array2 = new byte[4];
		array2[3] = (byte)(length & 0xFF);
		array2[2] = (byte)((length & 0xFF00) >> 8);
		array2[1] = (byte)((length & 0xFF0000) >> 16);
		array2[0] = (byte)((length & 0xFF000000u) >> 24);
		GetRealLength(array2, 0);
		EncodeStandart(plainStream);
		plainStream.Seek(0L, SeekOrigin.Begin);
		long length2 = plainStream.Length;
		byte[] array3 = new byte[length2];
		plainStream.Read(array3, 0, (int)length2);
		byte[] outputBuffer = new byte[length2 + (8 - length2 % 8)];
		EncodeLayer1(_key, array3, (int)length2, ref outputBuffer);
		plainStream.Flush();
		plainStream.Seek(0L, SeekOrigin.Begin);
		byte[] array4 = array;
		foreach (byte value in array4)
		{
			plainStream.WriteByte(value);
		}
		byte[] array5 = array2;
		foreach (byte value2 in array5)
		{
			plainStream.WriteByte(value2);
		}
		plainStream.Write(outputBuffer, 0, outputBuffer.Length);
	}

	private static void Decode(ref byte[] data)
	{
		int num = data.Length;
		byte[] array = new byte[num];
		using (Stream stream = new MemoryStream(data))
		{
			stream.Read(array, 0, data.Length);
		}
		BitConverter.ToInt32(array, 16);
		int realLength = GetRealLength(array, 16);
		byte[] outputBuffer = new byte[num - 20];
		DecodeLayer1(_key, array, num, ref outputBuffer);
		using (FileStream output = File.Create("DEBUG_decrypted_l1.bin"))
		{
			using BinaryWriter binaryWriter = new BinaryWriter(output);
			for (int i = 0; i < outputBuffer.Length; i++)
			{
				binaryWriter.Write(outputBuffer[i]);
			}
		}
		_volatileKey = 1048;
		for (int j = 0; j < outputBuffer.Length; j++)
		{
			byte b = outputBuffer[j];
			byte b2 = (byte)((_volatileKey & 0xFF00) >> 8);
			byte b3 = (byte)(b2 ^ b);
			_volatileKey = (ushort)((b + _volatileKey) * 32833 + 6148);
			outputBuffer[j] = b3;
		}
		using (FileStream output2 = File.Create("DEBUG_decrypted_full.bin"))
		{
			using BinaryWriter binaryWriter2 = new BinaryWriter(output2);
			for (int k = 0; k < outputBuffer.Length; k++)
			{
				binaryWriter2.Write(outputBuffer[k]);
			}
		}
		data = new byte[realLength];
		Array.Copy(outputBuffer, 0, data, 0, realLength);
		_ = realLength + 20;
	}

	private static int GetRealLength(byte[] buffer, int p1)
	{
		return (buffer[p1] << 24) + (buffer[p1 + 1] << 16) + (buffer[p1 + 2] << 8) + buffer[p1 + 3];
	}

	private static void DecodeLayer1(byte[] key, byte[] inputBuffer, int bufferLen, ref byte[] outputBuffer)
	{
		int num = bufferLen - 20;
		int num2 = num + 7 >> 3;
		int num3 = 0;
		int num4 = 0;
		byte[] array = new byte[64];
		Array.Copy(inputBuffer, 20, outputBuffer, 0, num);
		do
		{
			Array.Clear(array, 0, 64);
			int num5 = 0;
			int num6 = 8;
			do
			{
				byte b = outputBuffer[num3++];
				array[num5] = (byte)((uint)(b >> 7) & 1u);
				int num7 = num5 + 1;
				array[num7++] = (byte)((uint)(b >> 6) & 1u);
				array[num7++] = (byte)((uint)(b >> 5) & 1u);
				array[num7++] = (byte)((uint)(b >> 4) & 1u);
				array[num7++] = (byte)((uint)(b >> 3) & 1u);
				array[num7++] = (byte)((uint)(b >> 2) & 1u);
				array[num7++] = (byte)((uint)(b >> 1) & 1u);
				array[num7] = (byte)(b & 1u);
				num5 = num7 + 1;
				num6--;
			}
			while (num6 > 0);
			InitialDecode_Sub(ref key, array, 0);
			int num8 = 0;
			do
			{
				byte b2 = (byte)(array[num8 + 7] | (2 * (array[num8 + 6] | (2 * (array[num8 + 5] | (2 * (array[num8 + 4] | (2 * (array[num8 + 3] | (2 * (array[num8 + 2] | (2 * (array[num8 + 1] | (2 * array[num8]))))))))))))));
				num8 += 8;
				outputBuffer[num4++] = b2;
			}
			while (num8 < 64);
		}
		while (num2-- != 1);
	}

	private static void InitialDecode_Sub(ref byte[] p0, byte[] p1, int p2)
	{
		int num = 0;
		int num2 = 15;
		uint[] array = new uint[8];
		byte[] array2 = new byte[48];
		uint[] array3 = new uint[64]
		{
			65793u, 256u, 16777473u, 16777216u, 65536u, 16843009u, 16842753u, 1u, 16842752u, 65537u,
			65792u, 257u, 16777472u, 16777217u, 0u, 16843008u, 0u, 16843009u, 16843008u, 256u,
			65793u, 65536u, 16777473u, 16777216u, 65537u, 65792u, 257u, 16842753u, 16777217u, 16777472u,
			16842752u, 1u, 256u, 16777216u, 65793u, 1u, 16777473u, 65792u, 65536u, 16842753u,
			16843009u, 257u, 16777217u, 16843008u, 16842752u, 65537u, 16777472u, 0u, 16843009u, 257u,
			1u, 65536u, 256u, 16777217u, 16777216u, 16843008u, 16777472u, 16842753u, 16842752u, 65793u,
			65537u, 0u, 65792u, 16777473u
		};
		uint[] array4 = new uint[64]
		{
			16843009u, 16777216u, 1u, 65793u, 65792u, 16842753u, 16842752u, 256u, 16777217u, 16843008u,
			65536u, 16777473u, 257u, 0u, 16777472u, 65537u, 16842752u, 16777473u, 256u, 16843008u,
			16843009u, 65536u, 1u, 65793u, 257u, 0u, 16777216u, 65537u, 65792u, 16777217u,
			16842753u, 16777472u, 0u, 65793u, 16843008u, 16842753u, 65537u, 256u, 16777473u, 16777216u,
			16777472u, 1u, 257u, 65792u, 16777217u, 16842752u, 65536u, 16843009u, 16777473u, 1u,
			65537u, 16777216u, 16842752u, 16843009u, 256u, 65536u, 16842753u, 65792u, 16843008u, 257u,
			0u, 16777472u, 65793u, 16777217u
		};
		uint[] array5 = new uint[64]
		{
			65537u, 0u, 16777217u, 65793u, 65792u, 16842752u, 16843009u, 16777472u, 16777216u, 16777473u,
			257u, 16843008u, 16842753u, 256u, 65536u, 1u, 16777473u, 16843008u, 0u, 16777217u,
			16842752u, 256u, 65792u, 65537u, 65536u, 1u, 16777472u, 65793u, 257u, 16842753u,
			16843009u, 16777216u, 16777473u, 65792u, 256u, 16777217u, 1u, 16843009u, 16842752u, 0u,
			16842753u, 16777216u, 65536u, 257u, 16777472u, 65537u, 65793u, 16843008u, 16777216u, 65537u,
			16777473u, 0u, 65792u, 16777217u, 1u, 16843008u, 256u, 16843009u, 65793u, 16842752u,
			16842753u, 16777472u, 65536u, 257u
		};
		uint[] array6 = new uint[64]
		{
			16843008u, 16777473u, 65793u, 16842752u, 0u, 65792u, 16777217u, 65537u, 16777216u, 65536u,
			1u, 16777472u, 16842753u, 257u, 256u, 16843009u, 16777473u, 1u, 16842753u, 16777472u,
			65792u, 16843009u, 0u, 16842752u, 256u, 16843008u, 65536u, 257u, 16777216u, 65537u,
			65793u, 16777217u, 65537u, 65792u, 16777217u, 0u, 257u, 16842753u, 16843008u, 16777473u,
			16843009u, 16777216u, 16842752u, 65793u, 16777472u, 65536u, 1u, 256u, 16842752u, 16843009u,
			0u, 65792u, 65537u, 16777216u, 16777473u, 1u, 16777217u, 256u, 16777472u, 16842753u,
			257u, 16843008u, 65536u, 65793u
		};
		uint[] array7 = new uint[64]
		{
			65536u, 257u, 256u, 16777216u, 16843008u, 65537u, 16842753u, 65792u, 1u, 16777472u,
			16842752u, 16843009u, 16777473u, 0u, 65793u, 16777217u, 65793u, 16842753u, 65536u, 257u,
			256u, 16843008u, 16777473u, 16777216u, 16777472u, 0u, 16843009u, 65537u, 16842752u, 16777217u,
			1u, 65792u, 256u, 65536u, 16777216u, 16842753u, 65537u, 16777473u, 16843008u, 1u,
			16843009u, 16777217u, 257u, 16777472u, 65792u, 16842752u, 0u, 65793u, 16842753u, 1u,
			257u, 16843008u, 16777216u, 65793u, 65536u, 16777473u, 65792u, 16843009u, 0u, 16777217u,
			65537u, 256u, 16777472u, 16842752u
		};
		uint[] array8 = new uint[64]
		{
			257u, 16777216u, 65537u, 16843009u, 16777217u, 65536u, 65792u, 1u, 0u, 16777473u,
			16842752u, 256u, 65793u, 16843008u, 16777472u, 16842753u, 65537u, 16843009u, 256u, 65536u,
			16843008u, 257u, 16777217u, 16777472u, 65792u, 16777216u, 16777473u, 65793u, 0u, 16842753u,
			16842752u, 1u, 16777217u, 65793u, 16843009u, 16777472u, 65536u, 1u, 257u, 16842752u,
			16843008u, 0u, 256u, 65537u, 16777216u, 16777473u, 16842753u, 65792u, 256u, 16842752u,
			65536u, 257u, 16777217u, 16777472u, 16843009u, 65537u, 16842753u, 65793u, 16777216u, 16843008u,
			65792u, 0u, 1u, 16777473u
		};
		uint[] array9 = new uint[64]
		{
			256u, 16842753u, 65536u, 65793u, 16843009u, 0u, 1u, 16777473u, 16842752u, 257u,
			16777217u, 16843008u, 16777472u, 65537u, 65792u, 16777216u, 16777473u, 0u, 16842753u, 16843008u,
			256u, 16777217u, 16777216u, 65537u, 65793u, 16842752u, 16777472u, 257u, 65536u, 16843009u,
			1u, 65792u, 16777216u, 256u, 16842753u, 16777473u, 257u, 16842752u, 16843008u, 65793u,
			65537u, 16843009u, 65792u, 1u, 0u, 16777472u, 16777217u, 65536u, 65792u, 16842753u,
			16777473u, 1u, 16777216u, 256u, 65537u, 16843008u, 16777217u, 16777472u, 0u, 16843009u,
			65793u, 65536u, 16842752u, 257u
		};
		uint[] array10 = new uint[64]
		{
			16777473u, 65536u, 1u, 256u, 65792u, 16843009u, 16842753u, 16777216u, 65537u, 16777217u,
			16842752u, 65793u, 16777472u, 0u, 257u, 16843008u, 16777216u, 16843009u, 16777473u, 1u,
			65537u, 16842752u, 16843008u, 256u, 257u, 16777472u, 65792u, 16842753u, 0u, 65793u,
			16777217u, 65536u, 16843008u, 16842753u, 256u, 16777216u, 16777217u, 257u, 65793u, 65536u,
			0u, 65792u, 65537u, 16777473u, 16843009u, 16842752u, 16777472u, 1u, 65536u, 16777216u,
			65793u, 16843008u, 256u, 65537u, 1u, 16777473u, 16843009u, 257u, 16777217u, 0u,
			16842752u, 16777472u, 65792u, 16842753u
		};
		do
		{
			int num3 = 0;
			do
			{
				int num4 = num;
				if (p2 == 0)
				{
					num4 = num2;
				}
				byte b = (byte)(p0[48 * num4 + num3] ^ p1[ExpansionOperationMatrix[num3] + 31]);
				num3++;
				array2[num3 - 1] = b;
			}
			while (num3 < 48);
			array[0] = array3[array2[4] | (2 * (array2[3] | (2 * (array2[2] | (2 * (array2[1] | (2 * (array2[5] | (2 * array2[0])))))))))];
			array[1] = array4[array2[10] | (2 * (array2[9] | (2 * (array2[8] | (2 * (array2[7] | (2 * (array2[11] | (2 * array2[6])))))))))];
			array[2] = array5[array2[16] | (2 * (array2[15] | (2 * (array2[14] | (2 * (array2[13] | (2 * (array2[17] | (2 * array2[12])))))))))];
			array[3] = array6[array2[22] | (2 * (array2[21] | (2 * (array2[20] | (2 * (array2[19] | (2 * (array2[23] | (2 * array2[18])))))))))];
			array[4] = array7[array2[28] | (2 * (array2[27] | (2 * (array2[26] | (2 * (array2[25] | (2 * (array2[29] | (2 * array2[24])))))))))];
			array[5] = array8[array2[34] | (2 * (array2[33] | (2 * (array2[32] | (2 * (array2[31] | (2 * (array2[35] | (2 * array2[30])))))))))];
			array[6] = array9[array2[40] | (2 * (array2[39] | (2 * (array2[38] | (2 * (array2[37] | (2 * (array2[41] | (2 * array2[36])))))))))];
			array[7] = array10[array2[46] | (2 * (array2[45] | (2 * (array2[44] | (2 * (array2[43] | (2 * (array2[47] | (2 * array2[42])))))))))];
			byte[] array11 = new byte[32];
			for (int i = 0; i < 8; i++)
			{
				Array.Copy(BitConverter.GetBytes(array[i]), 0, array11, i * 4, 4);
			}
			int num5 = 0;
			if (num2 <= 0)
			{
				int num6 = 32;
				do
				{
					p1[num5] ^= array11[Permutation[num5] - 1];
					num5++;
					num6--;
				}
				while (num6 > 0);
			}
			else
			{
				int num7 = 32;
				do
				{
					byte b2 = p1[num5 + 32];
					byte b3 = (byte)(p1[num5] ^ array11[Permutation[num5] - 1]);
					num5++;
					num7--;
					p1[num5 + 31] = b3;
					p1[num5 - 1] = b2;
				}
				while (num7 > 0);
			}
			num2--;
			num++;
		}
		while (num2 > -1);
	}

	private static void EncodeLayer1(byte[] key, byte[] inputBuffer, int bufferLen, ref byte[] outputBuffer)
	{
		int num = bufferLen + 7 >> 3;
		int num2 = 0;
		int num3 = 0;
		byte[] array = new byte[64];
		Array.Copy(inputBuffer, 0, outputBuffer, 0, bufferLen);
		do
		{
			Array.Clear(array, 0, 64);
			int num4 = 0;
			int num5 = 8;
			do
			{
				byte b = outputBuffer[num2++];
				array[num4] = (byte)((uint)(b >> 7) & 1u);
				int num6 = num4 + 1;
				array[num6++] = (byte)((uint)(b >> 6) & 1u);
				array[num6++] = (byte)((uint)(b >> 5) & 1u);
				array[num6++] = (byte)((uint)(b >> 4) & 1u);
				array[num6++] = (byte)((uint)(b >> 3) & 1u);
				array[num6++] = (byte)((uint)(b >> 2) & 1u);
				array[num6++] = (byte)((uint)(b >> 1) & 1u);
				array[num6] = (byte)(b & 1u);
				num4 = num6 + 1;
				num5--;
			}
			while (num5 > 0);
			InitialDecode_Sub(ref key, array, 1);
			int num7 = 0;
			do
			{
				byte b2 = (byte)(array[num7 + 7] | (2 * (array[num7 + 6] | (2 * (array[num7 + 5] | (2 * (array[num7 + 4] | (2 * (array[num7 + 3] | (2 * (array[num7 + 2] | (2 * (array[num7 + 1] | (2 * array[num7]))))))))))))));
				num7 += 8;
				outputBuffer[num3++] = b2;
			}
			while (num7 < 64);
		}
		while (num-- != 1);
	}

	private static DataTable GetTableFromDecodedBytes(byte[] fileData, string tableName)
	{
		using MemoryStream input = new MemoryStream(fileData);
		using BinaryReader binaryReader = new BinaryReader(input);
		if (NewTableStructure())
		{
			UnknownInteger = binaryReader.ReadInt32();
			UnknownByte = binaryReader.ReadByte();
		}
		int num = binaryReader.ReadInt32();
		if (num <= 0)
		{
			throw new Exception("Invalid column count value. Probably the specified table is corrupt.");
		}
		int[] array = new int[num];
		DataTable dataTable = new DataTable(tableName);
		for (int i = 0; i < num; i++)
		{
			int num2 = (array[i] = binaryReader.ReadInt32());
			string text = "";
			Type typeFromHandle = typeof(void);
			switch (num2)
			{
			case 1:
				typeFromHandle = typeof(sbyte);
				text += "(signed byte)";
				break;
			case 2:
				typeFromHandle = typeof(byte);
				text += "(unsigned byte)";
				break;
			case 3:
				typeFromHandle = typeof(short);
				text += "(signed short)";
				break;
			case 4:
				typeFromHandle = typeof(ushort);
				text += "(unsigned short)";
				break;
			case 5:
				typeFromHandle = typeof(int);
				text += "(signed integer)";
				break;
			case 6:
				typeFromHandle = typeof(uint);
				text += "(unsigned integer)";
				break;
			case 7:
				typeFromHandle = typeof(string);
				text += "(string)";
				break;
			case 8:
				typeFromHandle = typeof(float);
				text += "(float)";
				break;
			case 9:
				typeFromHandle = typeof(double);
				text += "(double)";
				break;
			case 10:
				typeFromHandle = typeof(long);
				text += "(signed long)";
				break;
			case 11:
				typeFromHandle = typeof(ulong);
				text += "(unsigned long)";
				break;
			default:
				throw new Exception($"Invalid column type ({num2})");
			}
			string text2 = $"[{i}]\n{text}";
			DataColumn column = new DataColumn(text2, typeFromHandle)
			{
				DefaultValue = GetDefault(typeFromHandle),
				Caption = text2
			};
			dataTable.Columns.Add(column);
		}
		int num3 = binaryReader.ReadInt32();
		if (num3 <= 0)
		{
			throw new Exception("Invalid row count value. Probably the specified table is corrupt.");
		}
		for (int j = 0; j < num3; j++)
		{
			DataRow dataRow = dataTable.NewRow();
			for (int k = 0; k < num; k++)
			{
				switch (array[k])
				{
				case 1:
					dataRow[k] = binaryReader.ReadSByte();
					break;
				case 2:
					dataRow[k] = binaryReader.ReadByte();
					break;
				case 3:
					dataRow[k] = binaryReader.ReadInt16();
					break;
				case 4:
					dataRow[k] = binaryReader.ReadUInt16();
					break;
				case 5:
					dataRow[k] = binaryReader.ReadInt32();
					break;
				case 6:
					dataRow[k] = binaryReader.ReadUInt32();
					break;
				case 7:
				{
					int num4 = binaryReader.ReadInt32();
					if (num4 > 0)
					{
						char[] chars = Encoding.Default.GetChars(binaryReader.ReadBytes(num4));
						dataRow[k] = new string(chars);
					}
					break;
				}
				case 8:
					dataRow[k] = binaryReader.ReadSingle();
					break;
				case 9:
					dataRow[k] = binaryReader.ReadDouble();
					break;
				case 10:
					dataRow[k] = binaryReader.ReadInt64();
					break;
				case 11:
					dataRow[k] = binaryReader.ReadUInt64();
					break;
				default:
					throw new Exception($"Invalid column type ({array[k]})");
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private static object GetDefault(Type type)
	{
		if (type == null || !type.IsValueType || type == typeof(void))
		{
			return null;
		}
		if (type.ContainsGenericParameters)
		{
			throw new ArgumentException("{" + MethodBase.GetCurrentMethod()?.ToString() + "} Error:\n\nThe supplied value type <" + type?.ToString() + "> contains generic parameters, so the default value cannot be retrieved");
		}
		if (type.IsPrimitive || !type.IsNotPublic)
		{
			try
			{
				return Activator.CreateInstance(type);
			}
			catch (Exception ex)
			{
				throw new ArgumentException("{" + MethodBase.GetCurrentMethod()?.ToString() + "} Error:\n\nThe Activator.CreateInstance method could not create a default instance of the supplied value type <" + type?.ToString() + "> (Inner Exception message: \"" + ex.Message + "\")", ex);
			}
		}
		throw new ArgumentException("{" + MethodBase.GetCurrentMethod()?.ToString() + "} Error:\n\nThe supplied value type <" + type?.ToString() + "> is not a publicly-visible type, so the default value cannot be retrieved");
	}
}
