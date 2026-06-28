using System.Linq;
using KOXP.Constants;
using KOXP.Constants.Addresses;

namespace KOXP.Core.Processor;

public class InventoryFunctions : AddressExtensions
{
	public static int GetItemId(int Slot)
	{
		int num = AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(CharFunctions.DlgBase() + Address.KO_OFF_INV) + Address.KO_OFF_INV_START + 4 * Slot);
		if (num == 0)
		{
			return 0;
		}
		int num2 = AddressExtensions.Read4Byte(num + Address.KO_OFF_INV_ITEM_ID);
		int num3 = AddressExtensions.Read4Byte(num + Address.KO_OFF_INV_ITEM_EX);
		return num2 + num3;
	}

	public static int CheckItemCount(int Slot)
	{
		int num = AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(CharFunctions.DlgBase() + Address.KO_OFF_INV) + Address.KO_OFF_INV_START + 4 * Slot);
		if (num == 0)
		{
			return 0;
		}
		return AddressExtensions.Read4Byte(num + Address.KO_OFF_INV_COUNT);
	}

	public static int GetItemDurability(int i)
	{
		int num = AddressExtensions.Read4Byte(AddressExtensions.Read4Byte(CharFunctions.DlgBase() + Address.KO_OFF_INV) + Address.KO_OFF_INV_START + 4 * i);
		if (num > 0)
		{
			return AddressExtensions.Read4Byte(num + Address.KO_OFF_DURABILITY);
		}
		return 0;
	}

	public static int GetInventoryItemSlotFast(int itemID, int i)
	{
		if (itemID == 0 || itemID != GetItemId(i))
		{
			return -1;
		}
		return i;
	}

	public static int GetInventoryItemSlot(int ItemID)
	{
		for (int i = 14; i < 42; i++)
		{
			if (GetItemId(i) == ItemID)
			{
				return i;
			}
		}
		return -1;
	}

	public static string GetInventoryItemName(int SlotId)
	{
		int num = AddressExtensions.Read4Byte(CharFunctions.DlgBase() + Address.KO_OFF_INV);
		int num2 = AddressExtensions.Read4Byte(num + 528 + 4 * SlotId);
		int num3 = AddressExtensions.Read4Byte(num2 + 104);
		int num4 = AddressExtensions.Read4Byte(num3 + 28);
		if (num4 <= 15)
		{
			return AddressExtensions.ReadString(num3 + 12, num4);
		}
		return AddressExtensions.ReadString(AddressExtensions.Read4Byte(num3 + 12), num4);
	}

	public static bool GetItemsInInventory(int itemID)
	{
		for (int i = 14; i < 42; i++)
		{
			if (GetItemId(i) == itemID)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsInventorySlotEmpty(int Slot)
	{
		return GetItemId(Slot) == 0;
	}

	public static int GetInventoryEmptySlot()
	{
		for (int i = 14; i < 42; i++)
		{
			if (GetItemId(i) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public static bool InventoryIsFull()
	{
		if (CharFunctions.GetMaxWeight() - CharFunctions.GetWeight() <= 10)
		{
			return true;
		}
		for (int i = 14; i < 42; i++)
		{
			if (GetItemId(i) == 0)
			{
				return false;
			}
		}
		return true;
	}

	public static int CheckInventorySpace()
	{
		int num = 0;
		for (int i = 14; i < 42; i++)
		{
			if (GetItemId(i) == 0)
			{
				num++;
			}
		}
		return num;
	}

	public static void MoveItemsToVip(string[] targetItems)
	{
		if (targetItems == null || targetItems.Length == 0)
		{
			return;
		}
		for (int i = 14; i < 42; i++)
		{
			int itemId = GetItemId(i);
			if (itemId > 0)
			{
				string value = itemId.ToString();
				targetItems.Contains(value);
			}
		}
	}
}
