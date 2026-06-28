using System;
using System.Globalization;
using System.Text;

namespace KOXP.Core;

public class Helper
{
	public static string StringToHex(string Value)
	{
		byte[] bytes = Encoding.Default.GetBytes(Value);
		string text = "";
		byte[] array = bytes;
		foreach (byte b in array)
		{
			text += b.ToString("X2").ToUpper();
		}
		return text;
	}

	public static string AlignDWORD(IntPtr Value)
	{
		return AlignDWORD(Value.ToInt32());
	}

	public static string AlignDWORD(long Value)
	{
		string text = Convert.ToString(Value, 16);
		string text2 = "";
		int length = text.Length;
		int i;
		for (i = 0; i < 8 - length; i++)
		{
			text2 = text2.Insert(i, "0");
		}
		int num = 0;
		int num2 = i;
		for (i = num2; i < 8; i++)
		{
			text2 = text2.Insert(i, text[num].ToString());
			num++;
		}
		string text3 = "";
		text3 = text3.Insert(0, text2[6].ToString());
		text3 = text3.Insert(1, text2[7].ToString());
		text3 = text3.Insert(2, text2[4].ToString());
		text3 = text3.Insert(3, text2[5].ToString());
		text3 = text3.Insert(4, text2[2].ToString());
		text3 = text3.Insert(5, text2[3].ToString());
		text3 = text3.Insert(6, text2[0].ToString());
		text3 = text3.Insert(7, text2[1].ToString());
		return text3.ToUpper();
	}

	public static byte[] StringToByte(string text)
	{
		byte[] array = new byte[text.Length / 2];
		int num = 0;
		for (int i = 0; i < text.Length; i += 2)
		{
			byte b = 0;
			try
			{
				if (text.Substring(i, 2) != "XX")
				{
					b = byte.Parse(text.Substring(i, 2), NumberStyles.HexNumber);
				}
				array[num] = b;
				num++;
			}
			catch (Exception)
			{
			}
		}
		return array;
	}
}
