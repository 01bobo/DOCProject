using System;
using KOXP.Constants;
using KOXP.Constants.Addresses;
using KOXP.Win32;

namespace KOXP.Core.Processor;

public class SkillFunctions : AddressExtensions
{
	public static bool IsSkillInUsed(int SkillID)
	{
		for (int i = 0; i <= GetSkillCount(); i++)
		{
			if (GetCurrentSkill(i) == SkillID)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ScrollOverlap(string ScrollName)
	{
		if (!(ScrollName == "Defence Buff"))
		{
			if (ScrollName == "Attack Buff" && IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "030")))
			{
				return true;
			}
		}
		else
		{
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "710")))
			{
				return true;
			}
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "730")))
			{
				return true;
			}
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "760")))
			{
				return true;
			}
		}
		return false;
	}

	public static bool SkillOverlap(string SkillName)
	{
		switch (SkillName)
		{
		case "Evade":
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "730")))
			{
				return true;
			}
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "760")))
			{
				return true;
			}
			if (IsSkillInUsed(500343))
			{
				return true;
			}
			break;
		case "Safely":
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "710")))
			{
				return true;
			}
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "760")))
			{
				return true;
			}
			if (IsSkillInUsed(500343))
			{
				return true;
			}
			break;
		case "Scaled Skin":
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "710")))
			{
				return true;
			}
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "730")))
			{
				return true;
			}
			if (IsSkillInUsed(500343))
			{
				return true;
			}
			break;
		case "Light Feet":
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "010")))
			{
				return true;
			}
			break;
		case "Swift":
			if (IsSkillInUsed(int.Parse(CharFunctions.GetClass() + "725")))
			{
				return true;
			}
			break;
		case "Wolf":
			if (IsSkillInUsed(500342))
			{
				return true;
			}
			if (IsSkillInUsed(501139))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public static int GetSkillCount()
	{
		int num = AddressExtensions.Read4Byte(Address.KO_PTR_DLG);
		int num2 = AddressExtensions.Read4Byte(num + Address.KO_OFF_USE_SKILL_BASE);
		num2 = AddressExtensions.Read4Byte(num2 + 4);
		return AddressExtensions.Read4Byte(num2 + Address.KO_OFF_USE_SKILL_ID + 4);
	}

	public static int GetCurrentSkill(int SkillNo)
	{
		int num = AddressExtensions.Read4Byte(Address.KO_PTR_DLG);
		int num2 = AddressExtensions.Read4Byte(num + Address.KO_OFF_USE_SKILL_BASE);
		num2 = AddressExtensions.Read4Byte(num2 + 4);
		num2 = AddressExtensions.Read4Byte(num2 + Address.KO_OFF_USE_SKILL_ID);
		for (int i = 0; i <= SkillNo; i++)
		{
			num2 = AddressExtensions.Read4Byte(num2);
		}
		num2 = AddressExtensions.Read4Byte(num2 + 8);
		if (num2 > 0)
		{
			return AddressExtensions.Read4Byte(num2);
		}
		return 0;
	}

	public static int GetSkillBase(int skillid)
	{
		IntPtr intPtr = Win32Api.VirtualAllocEx(Handle.GameProcessHandle, IntPtr.Zero, 1, 4096, 64);
		AddressHandler.ExecuteRemoteCode("608B0D" + Helper.AlignDWORD(Address.KO_PTR_SMMB) + "6A0168" + Helper.AlignDWORD(skillid) + "BF" + Helper.AlignDWORD(Address.KO_PTR_SMMBFNC) + "FFD7A3" + Helper.AlignDWORD(intPtr) + "61C3");
		int result = AddressExtensions.Read4Byte(intPtr);
		Win32Api.VirtualFreeEx(Handle.GameProcessHandle, intPtr, 0, 32768);
		return result;
	}
}
