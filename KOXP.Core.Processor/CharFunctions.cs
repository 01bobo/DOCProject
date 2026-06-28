using System;
using System.Linq;
using KOXP.Constants;
using KOXP.Constants.Addresses;

namespace KOXP.Core.Processor;

public class CharFunctions : Address
{
	public static int CachedLocalBase;

	public static int CachedDlgBase;

	public static void UpdateCache()
	{
		CachedLocalBase = AddressExtensions.Read4Byte(Address.KO_PTR_CHR);
		CachedDlgBase = AddressExtensions.Read4Byte(Address.KO_PTR_DLG);
	}

	public static int LocalBase()
	{
		if (CachedLocalBase == 0)
		{
			return AddressExtensions.Read4Byte(Address.KO_PTR_CHR);
		}
		return CachedLocalBase;
	}

	public static int DlgBase()
	{
		if (CachedDlgBase == 0)
		{
			return AddressExtensions.Read4Byte(Address.KO_PTR_DLG);
		}
		return CachedDlgBase;
	}

	public static bool AmIStealth()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_STEALTH) != 0;
	}

	public static int GetGoX()
	{
		return (int)Math.Round(AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_MOUSE_X));
	}

	public static int GetLevel()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_LVL);
	}

	public static int GetGoY()
	{
		return (int)Math.Round(AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_MOUSE_Y));
	}

	public static bool MssgBxOnTheScreen()
	{
		return AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(Address.KO_PTR_MSGBOX) + Address.KO_OFF_MSGBOX) != 0;
	}

	public static int GetClass()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_CLASS);
	}

	public static int GetWeight()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_WEIGHT);
	}

	public static int GetCoin()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_GOLD);
	}

	public static int GetMaxWeight()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_MAX_WEIGHT);
	}

	public static int GetTargetId()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_MOB);
	}

	public static string TargetName()
	{
		if (GetTargetId() == 0)
		{
			return "";
		}
		int targetBase = Functions.GetTargetBase();
		if (targetBase == 0)
		{
			return "";
		}
		int num = AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_NAME_LEN);
		if (num <= 15)
		{
			return AddressExtensions.ReadString(targetBase + Address.KO_OFF_NAME, num);
		}
		return AddressExtensions.ReadString(AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_NAME), num);
	}

	public static int GetZoneId()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_ZONE);
	}

	public static int GetNation()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_NATION);
	}

	public static float GetExp()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_EXP);
	}

	public static float GetMaxExp()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_MAX_EXP);
	}

	public static int TargetX()
	{
		if (GetTargetId() == 0)
		{
			return 0;
		}
		int targetBase = Functions.GetTargetBase();
		if (targetBase != 0)
		{
			return (int)Math.Round(AddressExtensions.ReadFloat(targetBase + Address.KO_OFF_X));
		}
		return 0;
	}

	public static int TargetY()
	{
		if (GetTargetId() == 0)
		{
			return 0;
		}
		int targetBase = Functions.GetTargetBase();
		if (targetBase != 0)
		{
			return (int)Math.Round(AddressExtensions.ReadFloat(targetBase + Address.KO_OFF_Y));
		}
		return 0;
	}

	public static int GetTargetX(int targetBase)
	{
		return (int)Math.Round(AddressExtensions.ReadFloat(targetBase + Address.KO_OFF_X));
	}

	public static int GetTargetY(int targetBase)
	{
		return (int)Math.Round(AddressExtensions.ReadFloat(targetBase + Address.KO_OFF_Y));
	}

	public static int GetTargetZ(int targetBase)
	{
		return (int)Math.Round(AddressExtensions.ReadFloat(targetBase + Address.KO_OFF_Z));
	}

	public static int GetTargetId(int targetBase)
	{
		return AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_ID);
	}

	public static int GetTargetHealth(int targetBase)
	{
		return AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_HP);
	}

	public static int GetTargetMaxHealth(int targetBase)
	{
		return AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_MAX_HP);
	}

	public static int GetTargetRaceType(int targetBase)
	{
		return AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_NATION);
	}

	public static int GetTargetMoveType(int targetBase)
	{
		return AddressExtensions.ReadByte(targetBase + Address.KO_OFF_TARGET_MOVE);
	}

	public static int GetTargetState(int targetBase)
	{
		return AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_STATE);
	}

	public static int GetTargetStatu(int targetBase)
	{
		return AddressExtensions.ReadByte(targetBase + Address.KO_OFF_TARGET_STATU);
	}

	public static string GetTargetName(int targetBase)
	{
		int num = AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_NAME_LEN);
		if (num <= 15)
		{
			return AddressExtensions.ReadString(targetBase + Address.KO_OFF_NAME, num);
		}
		return AddressExtensions.ReadString(AddressExtensions.Read4Byte(targetBase + Address.KO_OFF_NAME), num);
	}

	public static int GetPartyUserId(int Member)
	{
		return AddressExtensions.Read4Byte(GetPartyBase(Member) + 8);
	}

	public static int GetPartyUserHp(int Member)
	{
		return AddressExtensions.Read4Byte(GetPartyBase(Member) + 24);
	}

	public static int GetPartyUserMaxHp(int Member)
	{
		return AddressExtensions.Read4Byte(GetPartyBase(Member) + 28);
	}

	public static void Wallhack(bool Enable)
	{
		AddressHandler.Write4Byte(LocalBase() + Address.KO_OFF_WH, (!Enable) ? 1 : 0);
	}

	public static bool DC()
	{
		return AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(Address.KO_PTR_PKT) + Address.KO_OFF_DC) == 0;
	}

	public static int GetPartyBase(int Member)
	{
		int num = AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(DlgBase() + Address.KO_OFF_PTBASE) + Address.KO_OFF_PT));
		return Member switch
		{
			0 => num, 
			1 => AddressExtensions.Read4Byte(num), 
			2 => AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(num)), 
			3 => AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(num))), 
			4 => AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(num)))), 
			5 => AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(num))))), 
			6 => AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(num)))))), 
			7 => AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(num))))))), 
			8 => AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(num)))))))), 
			_ => 0, 
		};
	}

	public static string GetPartyName(int Member)
	{
		int size = AddressExtensions.Read4Byte(GetPartyBase(Member) + 68);
		string text = AddressExtensions.ReadString(GetPartyBase(Member) + 52, size);
		return text + " - HP : " + ((!(text == GetName())) ? AddressExtensions.Read4Byte(GetPartyBase(Member) + 24) : AddressExtensions.Read4Byte(GetPartyBase(Member) + 24));
	}

	public static int GetPartyCount()
	{
		return AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(DlgBase() + Address.KO_OFF_PTBASE) + Address.KO_OFF_PTCOUNT);
	}

	public static string GetName()
	{
		int num = AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_NAME_LEN);
		if (num <= 15)
		{
			return AddressExtensions.ReadString(LocalBase() + Address.KO_OFF_NAME, num);
		}
		return AddressExtensions.ReadString(AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_NAME), num);
	}

	public static int GetPetId()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_PET_ID);
	}

	public static int GetId()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_ID);
	}

	public static int GetHp()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_HP);
	}

	public static int GetMaxHp()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_MAX_HP);
	}

	public static int GetMp()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_MP);
	}

	public static int GetMaxMp()
	{
		return AddressExtensions.Read4Byte(LocalBase() + Address.KO_OFF_MAX_MP);
	}

	public static int GetX()
	{
		return (int)Math.Round(AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_X));
	}

	public static int GetY()
	{
		return (int)Math.Round(AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_Y));
	}

	public static string FGetX()
	{
		string[] array = AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_X).ToString().Split('.')
			.ToArray();
		return array[0].PadLeft(3, '0') + array[1].Substring(0, 1);
	}

	public static string FGetY()
	{
		string[] array = AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_Y).ToString().Split('.')
			.ToArray();
		return array[0].PadLeft(3, '0') + array[1].Substring(0, 1);
	}

	public static int TruncateFloatGetX()
	{
		float num = AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_X);
		return (int)num * 10;
	}

	public static int TruncateFloatGetY()
	{
		float num = AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_Y);
		return (int)num * 10;
	}

	public static int TruncateFloatGetZ()
	{
		float num = AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_Z);
		return (int)num * 10;
	}

	public static string FGetZ()
	{
		string[] array = AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_Z).ToString().Split('.')
			.ToArray();
		return array[0].PadLeft(3, '0') + array[1].Substring(0, 1);
	}

	public static int GetZ()
	{
		return (int)Math.Round(AddressExtensions.ReadFloat(LocalBase() + Address.KO_OFF_Z));
	}

	public static string GetJob()
	{
		int @class = GetClass();
		string result = "Undefined";
		switch (@class)
		{
		case 102:
			result = "Rogue";
			break;
		case 107:
			result = "Rogue";
			break;
		case 108:
			result = "Rogue";
			break;
		case 202:
			result = "Rogue";
			break;
		case 207:
			result = "Rogue";
			break;
		case 208:
			result = "Rogue";
			break;
		case 104:
			result = "Priest";
			break;
		case 111:
			result = "Priest";
			break;
		case 112:
			result = "Priest";
			break;
		case 204:
			result = "Priest";
			break;
		case 211:
			result = "Priest";
			break;
		case 212:
			result = "Priest";
			break;
		case 101:
			result = "Warrior";
			break;
		case 105:
			result = "Warrior";
			break;
		case 106:
			result = "Warrior";
			break;
		case 201:
			result = "Warrior";
			break;
		case 205:
			result = "Warrior";
			break;
		case 206:
			result = "Warrior";
			break;
		case 103:
			result = "Mage";
			break;
		case 109:
			result = "Mage";
			break;
		case 110:
			result = "Mage";
			break;
		case 203:
			result = "Mage";
			break;
		case 209:
			result = "Mage";
			break;
		case 210:
			result = "Mage";
			break;
		}
		return result;
	}

	public static byte GetPetHp()
	{
		return (byte)Math.Round(AddressExtensions.ReadFloat(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(DlgBase() + 940) + 276) + 308));
	}

	public static byte GetPetMp()
	{
		return (byte)AddressExtensions.ReadFloat(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(DlgBase() + 940) + 272) + 308);
	}

	public static byte GetPetHunger()
	{
		return (byte)AddressExtensions.ReadFloat(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(DlgBase() + 940) + 288) + 300);
	}

	public static byte GetPetExp()
	{
		return (byte)AddressExtensions.ReadFloat(AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(DlgBase() + 940) + 292) + 308);
	}
}
