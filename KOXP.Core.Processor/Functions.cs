using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using KOXP.Common;
using KOXP.Constants;
using KOXP.Constants.Addresses;
using KOXP.Win32;

namespace KOXP.Core.Processor;

public class Functions : Address
{
	public enum CharMoveType
	{
		Moving,
		Nonmoving,
		SecurityBalloon
	}

	public enum EAction
	{
		None,
		Attack,
		Supplying
	}

	public enum CharacterWalkType
	{
		Walk,
		Jump,
		Teleport,
		RuntoMob
	}

	public static bool DEBUG;

	public static int KillCount = 0;

	private const int MAX_PATH = 260;

	private const int INITIAL_MODULE_COUNT = 2048;

	private const uint LIST_MODULES_ALL = 3u;

	public static string ServerName = "";

	public static string combotexthp = "";

	public static string combotextmp = "";

	public static DateTime walkTime;

	public static List<Thread> ThreadPool { get; set; } = new List<Thread>();


	public static EAction Action { get; set; }

	public static CharMoveType moveType { get; set; }

	public static event Action<string> OnPacketLogged;

	public static void StartThread(Action p)
	{
		Thread thread = new Thread(p.Invoke)
		{
			IsBackground = true
		};
		thread.Start();
		ThreadPool.Add(thread);
	}

	[DllImport("psapi.dll", SetLastError = true)]
	private static extern bool EnumProcessModulesEx(IntPtr hProcess, IntPtr[] lphModule, uint cb, out uint lpcbNeeded, uint dwFilterFlag);

	[DllImport("psapi.dll", SetLastError = true)]
	private static extern bool EnumProcessModules(IntPtr hProcess, IntPtr[] lphModule, uint cb, out uint lpcbNeeded);

	[DllImport("psapi.dll", SetLastError = true)]
	private static extern int GetModuleFileNameEx(IntPtr hProcess, IntPtr hModule, StringBuilder lpFilename, int nSize);

	public static CharMoveType GetMoveType()
	{
		return moveType;
	}

	public static void SetMoveType(CharMoveType t)
	{
		moveType = t;
	}

	public static EAction GetAction()
	{
		return Action;
	}

	public static void SetAction(EAction s)
	{
		Action = s;
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void log(string data)
	{
		string path = Path.Combine() + "log.txt";
		using StreamWriter streamWriter = new StreamWriter(path, append: true);
		streamWriter.WriteLine(DateTime.Now.ToString("hh.mm.ss.ffffff") + " " + data);
	}

	public static void logPacket(string data)
	{
		try
		{
			string path = Path.Combine() + "packetlog.txt";
			using StreamWriter streamWriter = new StreamWriter(path, append: true);
			streamWriter.WriteLine(DateTime.Now.ToString("hh.mm.ss.ffffff") + " " + data);
		}
		catch
		{
		}
		Functions.OnPacketLogged?.Invoke(data);
	}

	public static async void DisableDeathEffect()
	{
		await AddressHandler.WriteByte(Address.KO_DEATH_EFFECT, 144);
		await AddressHandler.WriteByte(Address.KO_DEATH_EFFECT + 1, 144);
		await Task.CompletedTask;
	}

	public static async void SendParty(string? Name)
	{
		if (Name != null)
		{
			AddressHandler.SendPacket("2F01" + Helper.AlignDWORD(Name.Length).Substring(0, 2) + "00" + Helper.StringToHex(Name));
			await Task.Delay(10);
			AddressHandler.SendPacket("2F03" + Helper.AlignDWORD(Name.Length).Substring(0, 2) + "00" + Helper.StringToHex(Name));
		}
	}

	public static byte OppositeRace()
	{
		byte result = 1;
		if (CharFunctions.GetNation() == 1)
		{
			result = 2;
		}
		return result;
	}

	public static bool IsPartyMember(string? PlayerName)
	{
		for (int i = 0; i <= CharFunctions.GetPartyCount() - 1; i++)
		{
			if (CharFunctions.GetPartyName(i) == PlayerName)
			{
				return true;
			}
		}
		return false;
	}

	public static async void Bypass()
	{
		_ = Handle.GamePID;
		IntPtr intPtr = Win32Api.OpenProcess(Win32Enum.ProcessAccessFlags.All, bInheritHandle: false, Handle.GamePID);
		if (intPtr == IntPtr.Zero)
		{
			MessageBox.Show("Failed to open process.");
			return;
		}
		try
		{
			IntPtr[] array = new IntPtr[2048];
			if (!EnumProcessModulesEx(intPtr, array, (uint)(IntPtr.Size * array.Length), out var lpcbNeeded, 3u))
			{
				return;
			}
			int num = (int)(lpcbNeeded / (uint)IntPtr.Size);
			if (num > array.Length)
			{
				array = new IntPtr[num];
				if (!EnumProcessModulesEx(intPtr, array, (uint)(IntPtr.Size * array.Length), out lpcbNeeded, 3u))
				{
					return;
				}
			}
			for (int i = 0; i < num; i++)
			{
				IntPtr intPtr2 = array[i];
				StringBuilder stringBuilder = new StringBuilder(260);
				if (GetModuleFileNameEx(intPtr, intPtr2, stringBuilder, stringBuilder.Capacity) > 0)
				{
					string fileName = Path.GetFileName(stringBuilder.ToString());
					if (fileName == "Curse.dll")
					{
						AddressHandler.WriteByte((int)intPtr2 + 1710020, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1710042, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1710187, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1710315, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1710376, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1711520, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1711536, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1711573, 235);
					}
					if (fileName == "Plugin.dll")
					{
						AddressHandler.WriteByte((int)intPtr2 + 50231, 235);
						AddressHandler.WriteByte((int)intPtr2 + 111070, 235);
					}
					if (fileName == "Code.acs")
					{
						ServerName = "Codeacs";
						AddressHandler.WriteByte((int)intPtr2 + 4014816, 0);
						AddressHandler.WriteByte((int)intPtr2 + 4016371, 235);
					}
					if (fileName == "AVCI.Soft")
					{
						ServerName = "avci";
						AddressHandler.WriteByte((int)intPtr2 + 1157136, 194);
						AddressHandler.WriteByte((int)intPtr2 + 1157137, 8);
						AddressHandler.WriteByte((int)intPtr2 + 1157138, 0);
						AddressHandler.WriteByte((int)intPtr2 + 1154383, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1154242, 0);
						AddressHandler.WriteByte((int)intPtr2 + 1088880, 0);
						AddressHandler.WriteByte((int)intPtr2 + 1104099, 235);
						AddressHandler.WriteByte((int)intPtr2 + 1104840, 235);
					}
				}
			}
		}
		finally
		{
			Win32Api.CloseHandle(intPtr);
		}
	}

	public static void Oreads(bool Enable)
	{
		if (Enable)
		{
			AddressHandler.ExecuteRemoteCode("608B0D" + Helper.AlignDWORD(Address.KO_PTR_CHR) + "6A0168" + Helper.AlignDWORD(700039000L) + "B8" + Helper.AlignDWORD(Address.KO_FAKE_ITEM) + "FFD061C3");
			AddressHandler.Write4Byte(AddressExtensions.Read4Byte(CharFunctions.LocalBase() + 88) + 1476, 1);
			AddressHandler.Write4Byte(AddressExtensions.Read4Byte(CharFunctions.LocalBase() + 88) + 1478, 1);
			AddressHandler.Write4Byte(AddressExtensions.Read4Byte(CharFunctions.LocalBase() + 88) + 1479, 1);
		}
		else
		{
			AddressHandler.ExecuteRemoteCode("608B0D" + Helper.AlignDWORD(Address.KO_PTR_CHR) + "6A0068" + Helper.AlignDWORD(700039000L) + "B8" + Helper.AlignDWORD(Address.KO_FAKE_ITEM) + "FFD061C3");
			AddressHandler.Write4Byte(AddressExtensions.Read4Byte(CharFunctions.LocalBase() + 88) + 1476, 0);
			AddressHandler.Write4Byte(AddressExtensions.Read4Byte(CharFunctions.LocalBase() + 88) + 1478, 0);
			AddressHandler.Write4Byte(AddressExtensions.Read4Byte(CharFunctions.LocalBase() + 88) + 1479, 0);
		}
	}

	public static void GetMonsterStones()
	{
		for (int i = 2; i < 10; i++)
		{
			AddressHandler.SendPacket($"99028{i}01");
		}
		AddressHandler.SendPacket("99025600");
		AddressHandler.SendPacket("99025800");
		AddressHandler.SendPacket("99026500");
		AddressHandler.SendPacket("99027400");
		AddressHandler.SendPacket("99020200");
		AddressHandler.SendPacket("99021000");
		AddressHandler.SendPacket("99025F00");
		AddressHandler.SendPacket("99026200");
		AddressHandler.SendPacket("99026A00");
	}

	public static int GetMobBase(int MobId)
	{
		IntPtr intPtr = Win32Api.VirtualAllocEx(Handle.GameProcessHandle, IntPtr.Zero, 1, 4096, 64);
		AddressHandler.ExecuteRemoteCode("608B0D" + Helper.AlignDWORD(Address.KO_PTR_FLDB) + "6A0168" + Helper.AlignDWORD(MobId) + "BF" + Helper.AlignDWORD(Address.KO_PTR_FMBS) + "FFD7A3" + Helper.AlignDWORD(intPtr) + "61C3");
		int result = AddressExtensions.Read4Byte(intPtr);
		Win32Api.VirtualFreeEx(Handle.GameProcessHandle, intPtr, 0, 32768);
		return result;
	}

	public static int GetTargetBase(int TargetId = 0)
	{
		TargetId = ((TargetId > 0) ? TargetId : CharFunctions.GetTargetId());
		if (TargetId <= 0)
		{
			return 0;
		}
		if (TargetId <= 9999)
		{
			return GetPlayerBase(TargetId);
		}
		return GetMobBase(TargetId);
	}

	public static int GetPlayerBase(int PlayerId)
	{
		IntPtr intPtr = Win32Api.VirtualAllocEx(Handle.GameProcessHandle, IntPtr.Zero, 1, 4096, 64);
		AddressHandler.ExecuteRemoteCode("606A0068" + Helper.AlignDWORD(PlayerId) + "8B0D" + Helper.AlignDWORD(Address.KO_PTR_FLDB) + "B8" + Helper.AlignDWORD(Address.KO_PTR_FMBS) + "FFD0A3" + Helper.AlignDWORD(intPtr) + "61C3");
		int result = AddressExtensions.Read4Byte(intPtr);
		Win32Api.VirtualFreeEx(Handle.GameProcessHandle, intPtr, 0, 32768);
		return result;
	}

	public static int Distance(int StartX, int StartY, int TargetX, int TargetY)
	{
		return Convert.ToInt32(Math.Sqrt(Math.Pow(TargetX - StartX, 2.0) + Math.Pow(TargetY - StartY, 2.0)));
	}

	public static async Task<bool> GoToTarget(int GoX, int GoY)
	{
		if (Distance(CharFunctions.GetX(), CharFunctions.GetY(), GoX, GoY) <= 1)
		{
			return true;
		}
		AddressHandler.Write4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOVETYPE, 2);
		AddressHandler.WriteFloat(CharFunctions.LocalBase() + Address.KO_OFF_MOUSE_X, GoX);
		AddressHandler.WriteFloat(CharFunctions.LocalBase() + Address.KO_OFF_MOUSE_Y, GoY);
		AddressHandler.Write4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOVE, 1);
		if (GetAction() != EAction.Attack)
		{
			await Task.Delay(250);
		}
		return false;
	}

	public static async void SpeedHackAction()
	{
		_ = 1;
		try
		{
			while (true)
			{
				if (DateTime.Now > walkTime && Win32Api.GetAsyncKeyState(70) > 0)
				{
					await Walk(CharFunctions.GetGoX(), CharFunctions.GetGoY(), CharacterWalkType.Jump);
					walkTime = DateTime.Now.AddMilliseconds(100.0);
				}
				await Task.Delay(1);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
		}
	}

	public static async Task Walk(int goX, int goY, CharacterWalkType walkType = CharacterWalkType.Walk)
	{
		if (Distance(CharFunctions.GetX(), CharFunctions.GetY(), goX, goY) >= 1 && goX != 0 && goY != 0)
		{
			if (walkType != 0 && walkType == CharacterWalkType.Jump)
			{
				await Jump(goX, goY);
				return;
			}
			AddressHandler.Write4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOVE, 1);
			AddressHandler.WriteFloat(CharFunctions.LocalBase() + Address.KO_OFF_MOUSE_X, goX);
			AddressHandler.WriteFloat(CharFunctions.LocalBase() + Address.KO_OFF_MOUSE_Y, goY);
			AddressHandler.Write4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOVETYPE, 2);
		}
	}

	private static async Task Jump(int goX, int goY, bool afterNormalWalk = true)
	{
		if (Distance(CharFunctions.GetX(), CharFunctions.GetY(), goX, goY) < 1 || goX == 0 || goY == 0)
		{
			return;
		}
		int num = 6;
		int num2 = 6;
		int num3 = goX - CharFunctions.GetX();
		int num4 = goY - CharFunctions.GetY();
		for (int i = 0; i <= 6; i++)
		{
			if (num3 == -1 * i || num3 == i)
			{
				num = 1;
			}
			else if (num4 == -1 * i || num4 == i)
			{
				num2 = 1;
			}
		}
		if (num3 < 0)
		{
			AddressHandler.WriteFloat(CharFunctions.LocalBase() + Address.KO_OFF_X, CharFunctions.GetX() - num);
		}
		else if (num3 > 0)
		{
			AddressHandler.WriteFloat(CharFunctions.LocalBase() + Address.KO_OFF_X, CharFunctions.GetX() + num);
		}
		if (num4 < 0)
		{
			AddressHandler.WriteFloat(CharFunctions.LocalBase() + Address.KO_OFF_Y, CharFunctions.GetY() - num2);
		}
		else if (num4 > 0)
		{
			AddressHandler.WriteFloat(CharFunctions.LocalBase() + Address.KO_OFF_Y, CharFunctions.GetY() + num2);
		}
		AddressHandler.SendPacket("06" + Helper.AlignDWORD(CharFunctions.GetX() * 4).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetY() * 4).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetZ() * 4).Substring(0, 4) + "2D0000" + Helper.AlignDWORD(CharFunctions.GetX() * 4).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetY() * 4).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetZ() * 4).Substring(0, 4));
		if (afterNormalWalk)
		{
			await Walk(goX, goY);
		}
	}

	public static bool IsMoving()
	{
		if (AddressExtensions.Read4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOVE) != 1)
		{
			return AddressExtensions.Read4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOVETYPE) == 2;
		}
		return true;
	}

	public static void Stop()
	{
		AddressHandler.Write4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOVE, 0);
		AddressHandler.Write4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOVETYPE, 0);
	}

	public static void UseSkillWhileWalking()
	{
		if (IsMoving() && Form1.chkSlideAttackState)
		{
			string text = Helper.AlignDWORD(CharFunctions.GetX()).Substring(0, 4);
			string text2 = Helper.AlignDWORD(CharFunctions.GetY()).Substring(0, 4);
			string text3 = Helper.AlignDWORD(CharFunctions.GetZ()).Substring(0, 4);
			AddressHandler.SendPacket("06" + text + text2 + text3 + "000000" + text + text2 + text3);
		}
	}

	public static bool IsSelectableTarget(int TargetBase)
	{
		if (TargetBase == 0)
		{
			return false;
		}
		return true;
	}

	public static bool IsSelectableTargetPk(int TargetBase)
	{
		if (TargetBase == 0)
		{
			return false;
		}
		return true;
	}

	public static bool IsSelectableTargetCenter(int TargetBase)
	{
		if (TargetBase == 0)
		{
			return false;
		}
		if (Distance(Form1.centerX, Form1.centerY, CharFunctions.GetTargetX(TargetBase), CharFunctions.GetTargetY(TargetBase)) <= Form1.targetSelectRange && CharFunctions.GetTargetRaceType(TargetBase) == 0)
		{
			return CharFunctions.GetTargetMoveType(TargetBase) != 4;
		}
		return false;
	}

	public static bool IsAttackableTarget(int targetBase)
	{
		if (targetBase == 0)
		{
			return false;
		}
		return true;
	}

	public static bool IsAttackableTargetCenter(int targetBase)
	{
		if (targetBase == 0)
		{
			return false;
		}
		if (Distance(Form1.centerX, Form1.centerY, CharFunctions.GetTargetX(targetBase), CharFunctions.GetTargetY(targetBase)) <= Form1.attackRange && CharFunctions.GetTargetMoveType(targetBase) != 4)
		{
			return CharFunctions.GetTargetRaceType(targetBase) == 0;
		}
		return false;
	}

	public static string FindHPPotion()
	{
		List<string> list = new List<string>();
		(int, string)[] listHpPot = Id.listHpPot;
		for (int i = 0; i < listHpPot.Length; i++)
		{
			(int, string) tuple = listHpPot[i];
			if (InventoryFunctions.GetItemsInInventory(tuple.Item1))
			{
				list.Add(tuple.Item2);
			}
		}
		list = list.OrderByDescending((string s) => s).ToList();
		if (list.Count <= 0)
		{
			return "";
		}
		return list[0];
	}

	public static string FindMPPotion()
	{
		List<string> list = new List<string>();
		(int, string)[] listMpPot = Id.listMpPot;
		for (int i = 0; i < listMpPot.Length; i++)
		{
			(int, string) tuple = listMpPot[i];
			if (InventoryFunctions.GetItemsInInventory(tuple.Item1))
			{
				list.Add(tuple.Item2);
			}
		}
		list = list.OrderByDescending((string s) => s).ToList();
		if (list.Count <= 0)
		{
			return "";
		}
		return list[0];
	}

	public static void PotionHP(bool pet)
	{
		string text = FindHPPotion();
		if (text != "" && !pet)
		{
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(text)).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "0000010000000000000000000000");
		}
		else if (text != "" && pet)
		{
			AddressHandler.SendPacket("760203" + Helper.AlignDWORD(int.Parse(text)).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetPetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetPetId()).Substring(0, 4));
		}
	}

	public static void PotionMP(bool pet)
	{
		string text = FindMPPotion();
		if (text != "" && !pet)
		{
			AddressHandler.SendPacket("3103" + Helper.AlignDWORD(int.Parse(text)).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetId()).Substring(0, 4) + "0000010000000000000000000000");
		}
		else if (text != "" && pet)
		{
			AddressHandler.SendPacket("760203" + Helper.AlignDWORD(int.Parse(text)).Substring(0, 8) + Helper.AlignDWORD(CharFunctions.GetPetId()).Substring(0, 4) + Helper.AlignDWORD(CharFunctions.GetPetId()).Substring(0, 4));
		}
	}

	public static void Disconnect()
	{
		try
		{
			Process processById = Process.GetProcessById(Handle.GamePID);
			processById.Kill();
		}
		catch
		{
		}
	}

	public static int SearchMob(ref List<TargetInfo> OutTargetList)
	{
		return SearchTarget(92, ref OutTargetList);
	}

	public static int SearchPlayer(ref List<TargetInfo> OutTargetList)
	{
		return SearchTarget(124, ref OutTargetList);
	}

	public static int SearchTarget(int Address, ref List<TargetInfo> OutTargetList)
	{
		int num = AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(KOXP.Constants.Address.KO_PTR_FLDB) + Address);
		int num2 = AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(num + 4) + 4);
		int num3 = AddressExtensions.Read4Byte(num);
		int tickCount = Environment.TickCount;
		while (num3 != num && Environment.TickCount - tickCount < 50)
		{
			int Base = AddressExtensions.Read4Byte(num3 + 16);
			if (Base == 0)
			{
				break;
			}
			if (!OutTargetList.Any((TargetInfo x) => x.Base == Base))
			{
				TargetInfo item = new TargetInfo
				{
					Base = Base,
					X = CharFunctions.GetTargetX(Base),
					Y = CharFunctions.GetTargetY(Base),
					Id = CharFunctions.GetTargetId(Base),
					Name = CharFunctions.GetTargetName(Base),
					Nation = CharFunctions.GetTargetRaceType(Base)
				};
				OutTargetList.Add(item);
			}
			int num4 = AddressExtensions.Read4Byte(num3 + 8);
			if (num4 != num2)
			{
				while (AddressExtensions.Read4Byte(num4) != num2 && Environment.TickCount - tickCount < 50)
				{
					num4 = AddressExtensions.Read4Byte(num4);
				}
				num3 = num4;
				continue;
			}
			num4 = AddressExtensions.Read4Byte(num3 + 4);
			while (num3 == AddressExtensions.Read4Byte(num4 + 8) && Environment.TickCount - tickCount < 50)
			{
				num3 = num4;
				num4 = AddressExtensions.Read4Byte(num4 + 4);
			}
			if (AddressExtensions.Read4Byte(num3 + 8) != num4)
			{
				num3 = num4;
			}
		}
		return OutTargetList.Count;
	}

	public static void SelectTarget(int TargetId)
	{
		if (TargetId > 0)
		{
			AddressHandler.SendPacket("22" + Helper.AlignDWORD(TargetId) + "01");
		}
		AddressHandler.Write4Byte(CharFunctions.LocalBase() + Address.KO_OFF_MOB, TargetId);
	}

	public static void SelectTarget()
	{
		AddressHandler.ExecuteRemoteCode("608B0D" + Helper.AlignDWORD(Address.KO_PTR_DLG) + "BF" + Helper.AlignDWORD(Address.KO_PTR_FNCZ) + "FFD761C3");
	}

	public static bool NeedRPR()
	{
		for (int i = 1; i < 14; i++)
		{
			switch (i)
			{
			case 1:
			case 4:
			case 6:
			case 8:
			case 10:
			case 12:
			case 13:
				if (!InventoryFunctions.IsInventorySlotEmpty(i) && InventoryFunctions.GetItemDurability(i) == 0)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	public static bool NeedSupply(int itemID)
	{
		if (!InventoryFunctions.GetItemsInInventory(itemID) || InventoryFunctions.CheckItemCount(InventoryFunctions.GetInventoryItemSlot(itemID)) < 5)
		{
			return true;
		}
		return false;
	}

	public static async Task GetMyItemsRepair(int npcID)
	{
		for (int i = 1; i < 14; i++)
		{
			switch (i)
			{
			case 1:
			case 4:
			case 6:
			case 8:
			case 10:
			case 12:
			case 13:
				if (!InventoryFunctions.IsInventorySlotEmpty(i))
				{
					AddressHandler.SendPacket("3B01" + Helper.AlignDWORD(i).Substring(0, 2) + Helper.AlignDWORD(npcID).Substring(0, 8) + Helper.AlignDWORD(InventoryFunctions.GetItemId(i)));
					await Task.Delay(50);
				}
				break;
			}
		}
		await Task.CompletedTask;
	}

	public static async Task BuyItems(int itemID, int Npc, int Count, int buyPacketCountSize, int buyPacketEnd, int ExecutionAfterWait = 0)
	{
		if (Count == 0)
		{
			return;
		}
		int inventoryItemSlot = InventoryFunctions.GetInventoryItemSlot(itemID);
		inventoryItemSlot = ((inventoryItemSlot != -1) ? inventoryItemSlot : InventoryFunctions.GetInventoryEmptySlot());
		if (inventoryItemSlot != -1)
		{
			string text = ((buyPacketCountSize == 0) ? Helper.AlignDWORD(Count) : Helper.AlignDWORD(Count).Substring(0, buyPacketCountSize));
			AddressHandler.SendPacket("210118E40300" + Helper.AlignDWORD(Npc).Substring(0, 8) + "01" + Helper.AlignDWORD(itemID) + Helper.AlignDWORD(inventoryItemSlot - 14).Substring(0, 2) + text + Helper.AlignDWORD(buyPacketEnd).Substring(0, 2));
			await Task.Delay(50);
			AddressHandler.SendPacket("6A02");
			if (ExecutionAfterWait > 0)
			{
				await Task.Delay(ExecutionAfterWait);
			}
			await Task.CompletedTask;
		}
	}

	public static async Task SellItem(int ItemID, int Npc, int Count, int Slot, int ExecutionAfterWait = 0)
	{
		if (Count != 0)
		{
			string text = "";
			switch (CharFunctions.GetZoneId())
			{
			case 11:
				text = "18E40300";
				break;
			case 12:
				text = "18E40300";
				break;
			case 21:
				text = "18E40300";
				break;
			case 71:
				text = "18E40300";
				break;
			case 72:
				text = "18E40300";
				break;
			case 22:
				text = "11150300";
				break;
			}
			AddressHandler.SendPacket("2102" + text + Helper.AlignDWORD(Npc).Substring(0, 8) + "01" + Helper.AlignDWORD(ItemID) + Helper.AlignDWORD(Slot - 14).Substring(0, 2) + Helper.AlignDWORD(Count).Substring(0, 4));
			if (ExecutionAfterWait > 0)
			{
				await Task.Delay(ExecutionAfterWait);
			}
			await Task.CompletedTask;
		}
	}
}
