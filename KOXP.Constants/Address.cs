using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace KOXP.Constants;

public class Address
{
	public static int KO_PTR_MSGBOX = 15952112;

	public static int KO_PTR_CHR = 15984736;

	public static int KO_PTR_DLG = 15952140;

	public static int KO_PTR_PKT = 15952088;

	public static int KO_SND_FNC = 4872432;

	public static int KO_PTR_FNCZ = 5500448;

	public static int KO_PTR_SMMB = 15984460;

	public static int KO_PTR_SMMBFNC = 5376624;

	public static int KO_PTR_FLDB = 15984732;

	public static int KO_PTR_FMBS = 5301136;

	public static int KO_PERI_PTR = 8161376;

	public static int KO_DEATH_EFFECT = 5884937;

	public static int KO_FAKE_ITEM = 5866528;

	public static int KO_OFF_MSGBOX = 40;

	public static int KO_OFF_INV = 424;

	public static int KO_OFF_INV_START = 556;

	public static int KO_OFF_DURABILITY = 116;

	public static int KO_OFF_INV_COUNT = 112;

	public static int KO_OFF_INV_ITEM_ID = 104;

	public static int KO_OFF_INV_ITEM_EX = 108;

	public static int KO_OFF_ID = 1816;

	public static int KO_OFF_NAME = 1824;

	public static int KO_OFF_NAME_LEN = 1840;

	public static int KO_OFF_HP = 1876;

	public static int KO_OFF_MAX_HP = 1872;

	public static int KO_OFF_MP = 3144;

	public static int KO_OFF_MAX_MP = 3140;

	public static int KO_OFF_CLASS = 1864;

	public static int KO_OFF_EXP = 3168;

	public static int KO_OFF_MAX_EXP = 3160;

	public static int KO_OFF_LVL = 1868;

	public static int KO_OFF_GOLD = 3156;

	public static int KO_OFF_WEIGHT = 3192;

	public static int KO_OFF_MAX_WEIGHT = 3184;

	public static int KO_OFF_ATTACK = 3244;

	public static int KO_OFF_DEFENCE = 3252;

	public static int KO_OFF_STATP = 3140;

	public static int KO_OFF_HPP = 3212;

	public static int KO_OFF_MPP = 3236;

	public static int KO_OFF_STRP = 3204;

	public static int KO_OFF_INTP = 3228;

	public static int KO_OFF_DEXP = 3220;

	public static int KO_OFF_MOVE = 4280;

	public static int KO_OFF_MOVETYPE = 1092;

	public static int KO_OFF_MOUSE_X = 4292;

	public static int KO_OFF_MOUSE_Y = 4300;

	public static int KO_OFF_MOUSE_Z = 4296;

	public static int KO_OFF_X = 236;

	public static int KO_OFF_Y = 244;

	public static int KO_OFF_Z = 240;

	public static int KO_OFF_STATE = 1080;

	public static int KO_OFF_TARGET_MOVE = 940;

	public static int KO_OFF_TARGET_STATU = 624;

	public static int KO_OFF_STEALTH = 1000;

	public static int KO_FNCZ = 5500640;

	public static int KO_OFF_WH = 1880;

	public static int KO_OFF_MOB = 1748;

	public static int KO_OFF_ZONE = 3304;

	public static int KO_OFF_NATION = 1912;

	public static int KO_OFF_LOOT = 2376;

	public static int KO_OFF_SKILL_BASE = 540;

	public static int KO_OFF_USE_SKILL_BASE = 540;

	public static int KO_OFF_USE_SKILL_ID = 332;

	public static int KO_OFF_PT = 832;

	public static int KO_OFF_PTBASE = 568;

	public static int KO_OFF_PTCOUNT = 836;

	public static int KO_OFF_PTHP = 24;

	public static int KO_OFF_DC = 160;

	public static int KO_OFF_PET_ID = 3956;

	public static void LoadPointers()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pointers.json");
			if (!File.Exists(path))
			{
				return;
			}
			string json = File.ReadAllText(path);
			Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
			if (dictionary == null)
			{
				return;
			}
			FieldInfo[] fields = typeof(Address).GetFields(BindingFlags.Static | BindingFlags.Public);
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if (dictionary.ContainsKey(fieldInfo.Name) && fieldInfo.FieldType == typeof(int))
				{
					try
					{
						int num = Convert.ToInt32(dictionary[fieldInfo.Name], 16);
						fieldInfo.SetValue(null, num);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	public static void SavePointers(Dictionary<string, string> pointers)
	{
		try
		{
			FieldInfo[] fields = typeof(Address).GetFields(BindingFlags.Static | BindingFlags.Public);
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if (pointers.ContainsKey(fieldInfo.Name) && fieldInfo.FieldType == typeof(int))
				{
					try
					{
						int num = Convert.ToInt32(pointers[fieldInfo.Name], 16);
						fieldInfo.SetValue(null, num);
					}
					catch
					{
					}
				}
			}
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pointers.json");
			File.WriteAllText(path, JsonSerializer.Serialize(pointers, new JsonSerializerOptions
			{
				WriteIndented = true
			}));
		}
		catch
		{
		}
	}
}
