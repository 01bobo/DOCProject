using System;
using System.Threading.Tasks;
using KOXP.Constants.Addresses;

namespace KOXP.Core.Processor;

public class Skills : AddressHandler
{
	private static DateTime timeAfterUsingArrow;

	private static DateTime timeAfterUsingArrow2;

	public static async Task<bool> UseHealPartySkill(int SkillId, int userid)
	{
		if (SkillId > 0)
		{
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(SkillId).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(userid).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000F");
			await Task.Delay(1300);
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(SkillId).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(userid).Substring(0, 4));
			await Task.CompletedTask;
			return true;
		}
		return false;
	}

	public static async Task<bool> UseHealSkill(int SkillId)
	{
		AddressHandler.SendPacket("3101" + Helper.AlignDWORD(SkillId).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000F");
		await Task.Delay(1250);
		AddressHandler.SendPacket("3103" + Helper.AlignDWORD(SkillId).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
		await Task.CompletedTask;
		return true;
	}

	public static bool UseTimedSkill(string Skill)
	{
		if (Skill == null)
		{
			return false;
		}
		string text = "000000000000000000000000000000000000000000000000000000000";
		string text2 = "00000000000000000000000000000000000000000000000000000000";
		switch (Skill)
		{
		case "Wolf":
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "030")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFFFFFF" + Helper.AlignDWORD(CharFunctions.GetX()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetZ()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetY()).Substring(0, 4) + "0000000000000000000000000000000011");
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "030")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFFFFFF" + Helper.AlignDWORD(CharFunctions.GetX()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetZ()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetY()).Substring(0, 4));
			break;
		case "Sprint":
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "002")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Defence":
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "007")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Swift":
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "010")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + text + "F");
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "010")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Light Feet":
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "725")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Evade":
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "710")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Safely":
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "730")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Scaled Skin":
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "760")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Lupin Eyes":
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "735")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + text2 + "14");
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "735")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Hide":
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "700")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + text + "F");
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "700")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		case "Prayer of God's Power":
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "020")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
			break;
		}
		return false;
	}

	public static async void BuffSC(string skillName)
	{
		int num = -1;
		switch (skillName)
		{
		case "Hyper Noah":
			num = 500094;
			break;
		case "Scroll of Attack":
			num = 500096;
			break;
		case "Scroll of Attack %5":
			num = 501139;
			break;
		case "Spirit of Kaufmann":
			num = 500125;
			break;
		case "Attack Buff":
			num = 500342;
			break;
		case "Defence Buff":
			num = 500343;
			break;
		}
		if (!SkillFunctions.IsSkillInUsed(num) && !SkillFunctions.ScrollOverlap(skillName) && num != -1)
		{
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(num).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000000");
		}
		await Task.CompletedTask;
	}

	public static void MinorHeal()
	{
		AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + "705")).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4));
	}

	public static async Task<bool> MageAttack(string Skill, int TargetId = 0)
	{
		if (CharFunctions.GetHp() == 0)
		{
			return false;
		}
		int targetBase = Functions.GetTargetBase(TargetId);
		int TargetX = CharFunctions.GetTargetX(targetBase);
		int TargetY = CharFunctions.GetTargetY(targetBase);
		int TargetZ = CharFunctions.GetTargetZ(targetBase);
		string text = "";
		int num = -1;
		switch (Skill)
		{
		case "Incineration(70)":
			text = "570";
			num = 0;
			break;
		case "Prismatic(70)":
			text = "670";
			num = 0;
			break;
		case "Stun Cloud(70)":
			text = "770";
			num = 0;
			break;
		case "Burn(3)":
			text = "503";
			num = 1;
			break;
		case "Ignition(18)":
			text = "518";
			num = 1;
			break;
		case "Specter Of Fire(43)":
			text = "543";
			num = 1;
			break;
		case "Manes Of Fire(56)":
			text = "556";
			num = 1;
			break;
		case "Specter of Ice(43)":
			text = "643";
			num = 1;
			break;
		case "Manes of Ice(56)":
			text = "656";
			num = 1;
			break;
		case "Charge(3)":
			text = "703";
			num = 1;
			break;
		case "Static Hemisphere(18)":
			text = "718";
			num = 1;
			break;
		case "Specter of Thunder(43)":
			text = "743";
			num = 1;
			break;
		case "Manes of Thunder(56)":
			text = "756";
			num = 1;
			break;
		case "Blaze(9)":
			text = "509";
			num = 2;
			break;
		case "Hell Fire(39)":
			text = "539";
			num = 2;
			break;
		case "Fire Impact(57)":
			text = "557";
			num = 2;
			break;
		case "Fire Thorn(54)":
			text = "554";
			num = 2;
			break;
		case "Freeze(3)":
			text = "603";
			num = 2;
			break;
		case "Chill(9)":
			text = "609";
			num = 2;
			break;
		case "Solid(18)":
			text = "618";
			num = 2;
			break;
		case "Frostbite(39)":
			text = "639";
			num = 2;
			break;
		case "Ice Impact(57)":
			text = "657";
			num = 2;
			break;
		case "Counter Spell(9)":
			text = "709";
			num = 2;
			break;
		case "Discharge(39)":
			text = "739";
			num = 2;
			break;
		case "Static Thorn(54)":
			text = "754";
			num = 2;
			break;
		case "Thunder Impact(57)":
			text = "757";
			num = 2;
			break;
		case "Fire Armor(75)":
			text = "573";
			num = 3;
			break;
		case "Ice Armor(75)":
			text = "673";
			num = 3;
			break;
		case "Lightning Armor(75)":
			text = "773";
			num = 3;
			break;
		case "Flash(1)":
			text = "002";
			num = 5;
			break;
		case "Shiver(3)":
			text = "003";
			num = 5;
			break;
		case "Flame(5)":
			text = "005";
			num = 5;
			break;
		case "Cold Wave(7)":
			text = "007";
			num = 5;
			break;
		case "Spark(9)":
			text = "009";
			num = 5;
			break;
		case "Fire Ball(15)":
			text = "515";
			num = 6;
			break;
		case "Fire Spear(27)":
			text = "527";
			num = 6;
			break;
		case "Fire Blast(35)":
			text = "535";
			num = 6;
			break;
		case "Ice Arrow(15)":
			text = "615";
			num = 6;
			break;
		case "Ice Orb(27)":
			text = "627";
			num = 6;
			break;
		case "Ice Blast(35)":
			text = "635";
			num = 6;
			break;
		case "Lightning(15)":
			text = "715";
			num = 6;
			break;
		case "Thunder(27)":
			text = "727";
			num = 6;
			break;
		case "Thunder Blast(35)":
			text = "735";
			num = 6;
			break;
		case "Pillar Of Fire(51)":
			text = "551";
			num = 7;
			break;
		case "Ice Comet(51)":
			text = "651";
			num = 7;
			break;
		case "Static Orb(51)":
			text = "751";
			num = 7;
			break;
		case "Inferno(45)":
			text = "545";
			num = 9;
			break;
		case "Super Nova(60)":
			text = "560";
			num = 9;
			break;
		case "Blizzard(45)":
			text = "645";
			num = 9;
			break;
		case "Frost Nova(60)":
			text = "660";
			num = 9;
			break;
		case "Thundercloud(45)":
			text = "745";
			num = 9;
			break;
		case "Static Nova(60)":
			text = "560";
			num = 9;
			break;
		case "Fire Burst(33)":
			text = "533";
			num = 9;
			break;
		case "Ice Burst(33)":
			text = "633";
			num = 9;
			break;
		case "Thunder Burst(33)":
			text = "733";
			num = 9;
			break;
		case "Stroke(1)":
			text = "001";
			num = 11;
			break;
		case "Fire Blade(42)":
			text = "542";
			num = 11;
			break;
		case "Fire Staff(72)":
			text = "572";
			num = 11;
			break;
		case "Frozen Blade(42)":
			text = "642";
			num = 11;
			break;
		case "Ice Staff(72)":
			text = "672";
			num = 11;
			break;
		case "Charged Blade(42)":
			text = "742";
			num = 11;
			break;
		case "Light Staff(72)":
			text = "772";
			num = 11;
			break;
		case "Meteor Fall(70)":
			text = "571";
			num = 12;
			break;
		case "Ice Storm(70)":
			text = "671";
			num = 12;
			break;
		case "Chain Lightning(70)":
			text = "771";
			num = 12;
			break;
		}
		string SkillID = Helper.AlignDWORD(int.Parse(CharFunctions.GetClass() + text)).Substring(0, 8);
		if (!Functions.IsAttackableTarget(targetBase))
		{
			return false;
		}
		switch (num)
		{
		case 0:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000B");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4));
			return true;
		case 1:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000A");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4));
			return true;
		case 2:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000F");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4));
			return true;
		case 3:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000F");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetX()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetZ()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetY()).Substring(0, 4));
			return true;
		case 5:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000F");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4));
			return true;
		case 6:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000F");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3102" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4));
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4));
			return true;
		case 7:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4) + "000000000000000000000000000000000F");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4));
			return true;
		case 9:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFF" + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4) + "000000000000");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFF" + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4) + "010000000000");
			AddressHandler.SendPacket("3104" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFF" + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4) + "9BFF01000000");
			return true;
		case 10:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFFFFFF" + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4) + "000000000000000000000000000000000F");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3102" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFFFFFF" + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4));
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFFFFFF" + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4));
			return true;
		case 11:
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100000001");
			await Task.Delay(Form1.attackSpeed);
			return true;
		case 12:
			AddressHandler.SendPacket("3101" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFFFFFF" + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4) + "000000000000000000000000000000000D");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3103" + SkillID + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "FFFFFFFF" + Helper.AlignDWORD(TargetX).Substring(0, 4) + Helper.AlignDWORD(TargetZ).Substring(0, 4) + Helper.AlignDWORD(TargetY).Substring(0, 4));
			return true;
		default:
			return false;
		}
	}

	public static async Task<bool> RogueAttack(string Skill, int TargetId)
	{
		if (CharFunctions.GetHp() == 0 || Skill == "")
		{
			return false;
		}
		string Class = CharFunctions.GetClass().ToString();
		string SkillSelected = "";
		int Base = Functions.GetTargetBase(TargetId);
		CharFunctions.GetTargetX(Base);
		CharFunctions.GetTargetY(Base);
		CharFunctions.GetTargetZ(Base);
		int Id = CharFunctions.GetId();
		switch (Skill)
		{
		case "Archery":
			SkillSelected = "003";
			break;
		case "Through Shot":
			SkillSelected = "500";
			break;
		case "Fire Arrow":
			SkillSelected = "505";
			break;
		case "Poison Arrow":
			SkillSelected = "510";
			break;
		case "Guided Arrow":
			SkillSelected = "520";
			break;
		case "Perfect Shot":
			SkillSelected = "525";
			break;
		case "Fire Shot":
			SkillSelected = "530";
			break;
		case "Poison Shot":
			SkillSelected = "535";
			break;
		case "Arc Shot":
			SkillSelected = "540";
			break;
		case "Explosive Shot":
			SkillSelected = "545";
			break;
		case "Viper":
			SkillSelected = "550";
			break;
		case "Shadow Shot":
			SkillSelected = "557";
			break;
		case "Shadow Hunter":
			SkillSelected = "560";
			break;
		case "Ice Shot":
			SkillSelected = "562";
			break;
		case "Lightning Shot":
			SkillSelected = "566";
			break;
		case "Dark Pursuer":
			SkillSelected = "570";
			break;
		case "Blow Arrow":
			SkillSelected = "572";
			break;
		case "Blinding Strafe":
			SkillSelected = "580";
			break;
		case "Multiple Shot":
		{
			if (Functions.IsMoving())
			{
				return false;
			}
			byte mSCount = 0;
			if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) > 1)
			{
				mSCount = 1;
			}
			else if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) <= 1)
			{
				mSCount = 3;
			}
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			for (int n = 0; n < mSCount; n++)
			{
				CharFunctions.GetTargetX(Base);
				CharFunctions.GetTargetY(Base);
				CharFunctions.GetTargetZ(Base);
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FFFFFFFF" + n + 1 + "00000000000000000000000000");
				AddressHandler.SendPacket("3104" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FFFFFFFF9BFF" + n + 1 + "0000000000");
			}
			return true;
		}
		case "Counter Strike":
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + "552")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000A00");
			await Task.Delay(190);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + "552")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4));
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "552")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4));
			await Task.Delay(Form1.attackSpeed);
			return true;
		case "Arrow Shower":
		{
			if (Functions.IsMoving())
			{
				return false;
			}
			byte mSCount = 0;
			if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) > 1)
			{
				mSCount = 1;
			}
			else if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) <= 1)
			{
				Random random = new Random();
				byte b = (byte)random.Next(0, 10);
				mSCount = (byte)((b <= 3) ? 4 : 5);
			}
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			for (int k = 0; k < mSCount; k++)
			{
				CharFunctions.GetTargetX(Base);
				CharFunctions.GetTargetY(Base);
				CharFunctions.GetTargetZ(Base);
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FFFFFFFF" + k + 1 + "00000000000000000000000000");
				AddressHandler.SendPacket("3104" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FFFFFFFF9BFF" + k + 1 + "0000000000");
			}
			await Task.Delay(Form1.attackSpeed);
			return true;
		}
		case "Super Archer":
		{
			byte mSCount = 0;
			if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) > 5)
			{
				mSCount = 3;
			}
			else if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) <= 20)
			{
				mSCount = 3;
			}
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			await Task.Delay(300);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			for (int l = 0; l < mSCount; l++)
			{
				CharFunctions.GetTargetX(Base);
				CharFunctions.GetTargetY(Base);
				CharFunctions.GetTargetZ(Base);
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FFFFFFFF" + l + 1 + "00000000000000000000000000");
				AddressHandler.SendPacket("3104" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FFFFFFFF9BFF" + l + 1 + "0000000000");
			}
			byte aSCount = 0;
			if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) > 5)
			{
				aSCount = 5;
			}
			else if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) <= 20)
			{
				Random random2 = new Random();
				byte b2 = (byte)random2.Next(0, 10);
				aSCount = (byte)((b2 <= 3) ? 4 : 5);
			}
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			await Task.Delay(300);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			for (int m = 0; m < aSCount; m++)
			{
				CharFunctions.GetTargetX(Base);
				CharFunctions.GetTargetY(Base);
				CharFunctions.GetTargetZ(Base);
				CharFunctions.GetTargetX(Base);
				CharFunctions.GetTargetY(Base);
				CharFunctions.GetTargetZ(Base);
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FFFFFFFF" + m + 1 + "00000000000000000000000000");
				AddressHandler.SendPacket("3104" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FFFFFFFF9BFF" + m + 1 + "0000000000");
			}
			await Task.Delay(300);
			timeAfterUsingArrow2 = DateTime.Now.AddMilliseconds(Form1.attackSpeed);
			return true;
		}
		case "Super Archer+":
		{
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + "540")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000D00");
			await Task.Delay(300);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + "540")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000");
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "540")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000000");
			byte aSCount = 2;
			if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) >= 16)
			{
				aSCount = 1;
			}
			else if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) <= 1)
			{
				aSCount = 3;
			}
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000D00");
			await Task.Delay(300);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000010000000000000000000000");
			for (int i = 0; i < aSCount; i++)
			{
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "515")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000010000000000000000000000000000000000");
			}
			byte mSCount = 3;
			if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) >= 16)
			{
				mSCount = 1;
			}
			else if (Functions.Distance(CharFunctions.GetTargetX(Base), CharFunctions.GetTargetY(Base), CharFunctions.GetX(), CharFunctions.GetY()) <= 1)
			{
				mSCount = 5;
			}
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000000000000000000000000000000000000F00");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000010000000000000000000000");
			for (int j = 0; j < mSCount; j++)
			{
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "555")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "000000000000000000000000010000000000000000000000000000000000");
			}
			await Task.Delay(Form1.attackSpeed);
			await Task.CompletedTask;
			return true;
		}
		}
		if (!SkillSelected.Equals(""))
		{
			AddressHandler.SendPacket("3101" + Helper.AlignDWORD(int.Parse(Class + SkillSelected)).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			await Task.Delay(Form1.attackSpeed);
			AddressHandler.SendPacket("3102" + Helper.AlignDWORD(int.Parse(Class + SkillSelected)).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0000000000000070000000000");
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + SkillSelected)).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4));
			await Task.Delay(Form1.attackSpeed);
			await Task.CompletedTask;
			return true;
		}
		switch (Skill)
		{
		default:
		{
			int level = CharFunctions.GetLevel();
			if (level >= 55)
			{
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "655")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100010000000000000000000000");
				AddressHandler.SendPacket("080101" + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FF0000000000");
				await Task.Delay(Form1.attackSpeed);
			}
			level = CharFunctions.GetLevel();
			if (level >= 40)
			{
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "640")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100010000000000000000000000");
				await Task.Delay(Form1.attackSpeed);
			}
			level = CharFunctions.GetLevel();
			if (level >= 35)
			{
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "635")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100010000000000000000000000");
				await Task.Delay(Form1.attackSpeed);
			}
			level = CharFunctions.GetLevel();
			if (level >= 20)
			{
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "620")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100010000000000000000000000");
				await Task.Delay(Form1.attackSpeed);
			}
			level = CharFunctions.GetLevel();
			if (level >= 15)
			{
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "615")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100010000000000000000000000");
				await Task.Delay(Form1.attackSpeed);
			}
			level = CharFunctions.GetLevel();
			if (level >= 10)
			{
				AddressHandler.SendPacket("080101" + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FF0000000000");
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "600")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100010000000000000000000000");
				await Task.Delay(Form1.attackSpeed);
			}
			level = CharFunctions.GetLevel();
			if (level >= 5)
			{
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "005")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100010000000000000000000000");
				await Task.Delay(Form1.attackSpeed);
			}
			level = CharFunctions.GetLevel();
			if (level >= 1)
			{
				AddressHandler.SendPacket("080101" + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FF0000000000");
				AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(Class + "001")).Substring(0, 8) + Helper.AlignDWORD(Id).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "0100010000000000000000000000");
			}
			return true;
		}
		}
	}

	public static async Task<bool> WarriorAttack(string Skill, int TargetId)
	{
		if (CharFunctions.GetHp() == 0 || Skill == "")
		{
			return false;
		}
		string value = "";
		int targetBase = Functions.GetTargetBase(TargetId);
		switch (Skill)
		{
		case "Stroke":
			value = "001";
			break;
		case "Slash":
			value = "003";
			break;
		case "Crash":
			value = "005";
			break;
		case "Piercing":
			value = "009";
			break;
		case "Hash":
			value = "500";
			break;
		case "Hoodwink":
			value = "505";
			break;
		case "Shear":
			value = "510";
			break;
		case "Pierce":
			value = "515";
			break;
		case "Leg Cutting":
			value = "520";
			break;
		case "Carving":
			value = "525";
			break;
		case "Sever":
			value = "530";
			break;
		case "Prick":
			value = "535";
			break;
		case "Multiple Shock":
			value = "540";
			break;
		case "Cleave":
			value = "545";
			break;
		case "Mangling":
			value = "550";
			break;
		case "Thrust":
			value = "555";
			break;
		case "Sword Aura":
			value = "557";
			break;
		case "Sword Dancing":
			value = "560";
			break;
		case "Howling Sword":
			value = "570";
			break;
		case "Blooding":
			value = "575";
			break;
		case "Hell Blade":
			value = "580";
			break;
		case "Provoke":
			value = "630";
			break;
		}
		int num = int.Parse($"{CharFunctions.GetClass()}{value}");
		if (!Functions.IsAttackableTarget(targetBase))
		{
			return false;
		}
		AddressHandler.SendPacket("3103" + Helper.AlignDWORD(num) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "010000000100000000000000000000000000000000000000000000000000");
		await Task.Delay(Form1.attackSpeed);
		return true;
	}

	public static async Task<bool> PriestAttack(string Skill, int TargetId)
	{
		if (CharFunctions.GetHp() == 0 || Skill == "")
		{
			return false;
		}
		string text = CharFunctions.GetClass().ToString();
		string text2 = "";
		int targetBase = Functions.GetTargetBase(TargetId);
		switch (Skill)
		{
		case "Stroke":
			text2 = "001";
			break;
		case "Holy Attack":
			text2 = "006";
			break;
		case "Collision":
			text2 = "511";
			break;
		case "Wrath":
			text2 = "611";
			break;
		case "Tilt":
			text2 = "712";
			break;
		case "Shuddering":
			text2 = "520";
			break;
		case "Wield":
			text2 = "620";
			break;
		case "Bloody":
			text2 = "721";
			break;
		case "Ruin":
			text2 = "542";
			break;
		case "Harsh":
			text2 = "641";
			break;
		case "Raving Edge":
			text2 = "739";
			break;
		case "Hellish":
			text2 = "551";
			break;
		case "Collapse":
			text2 = "650";
			break;
		case "Hades":
			text2 = "750";
			break;
		case "Judgment":
			text2 = "740";
			break;
		case "Helis":
			text2 = "815";
			break;
		case "Mangling":
			text2 = "550";
			break;
		}
		if (!Functions.IsAttackableTarget(targetBase))
		{
			return false;
		}
		AddressHandler.SendPacket("080101" + Helper.AlignDWORD(TargetId).Substring(0, 4) + "FF0000000000");
		AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(text + text2)).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(TargetId).Substring(0, 4) + "010000000100000000000000000000000000000000000000000000000000");
		await Task.Delay(Form1.attackSpeed);
		return true;
	}
}
