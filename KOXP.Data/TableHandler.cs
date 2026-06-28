using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using KOXP.Data.Models;

namespace KOXP.Data;

public static class TableHandler
{
	private static readonly TableService _tableService;

	private static List<Item> ItemTable { get; set; }

	private static List<ItemExtension> ItemExtensionTable { get; set; }

	private static List<Skill> SkillTable { get; set; }

	private static List<SkillExtension> SkillExtensionTable { get; set; }

	private static List<Monster> MonsterTable { get; set; }

	private static List<Npc> NpcTable { get; set; }

	private static List<Position> PositionTable { get; set; }

	private static List<ItemSell> ItemSellTable { get; set; }

	private static List<WarpInfo> WarpInfoTable { get; set; }

	private static List<QuestHelper> QuestHelperTable { get; set; }

	private static List<QuestGuide> QuestGuideTable { get; set; }

	private static List<QuestMonsterExchange> QuestMonsterExchangeTable { get; set; }

	private static List<QuestNpcDesc> QuestNpcDescTable { get; set; }

	private static List<QuestItemDesc> QuestItemDescTable { get; set; }

	private static List<ItemExchange> ItemExchangeTable { get; set; }

	static TableHandler()
	{
		ItemTable = new List<Item>();
		ItemExtensionTable = new List<ItemExtension>();
		SkillTable = new List<Skill>();
		SkillExtensionTable = new List<SkillExtension>();
		MonsterTable = new List<Monster>();
		NpcTable = new List<Npc>();
		PositionTable = new List<Position>();
		ItemSellTable = new List<ItemSell>();
		WarpInfoTable = new List<WarpInfo>();
		QuestHelperTable = new List<QuestHelper>();
		QuestGuideTable = new List<QuestGuide>();
		QuestMonsterExchangeTable = new List<QuestMonsterExchange>();
		QuestNpcDescTable = new List<QuestNpcDesc>();
		QuestItemDescTable = new List<QuestItemDesc>();
		ItemExchangeTable = new List<ItemExchange>();
		_tableService = new TableService();
	}

	public static Task Load()
	{
		return Task.Run(delegate
		{
			LoadItemTable();
			LoadSkillTable();
			LoadMonsterTable();
			LoadNpcTable();
			LoadPositionTable();
			LoadItemSellTable();
			LoadWarpInfoTable();
			LoadQuestHelperTable();
			LoadQuestGuideTable();
			LoadQuestMonsterExchangeTable();
			LoadQuestNpcDescTable();
			LoadQuestItemDescTable();
			LoadItemExchangeTable();
		});
	}

	public static Task LoadItemTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "item_org_us.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		Item[] collection = (from value in list
			select new Item(Convert.ToInt32(value[0]), Convert.ToInt32(value[1]), value[2], Convert.ToInt32(value[4]), Convert.ToInt32(value[10]), Convert.ToInt32(value[12]), Convert.ToInt32(value[13]), Convert.ToInt32(value[14]), Convert.ToInt32(value[15]), Convert.ToInt32(value[17]), Convert.ToInt32(value[18]), Convert.ToInt32(value[19]), Convert.ToInt32(value[20]), Convert.ToInt32(value[22]), Convert.ToInt32(value[23]), Convert.ToInt32(value[24]), Convert.ToInt32(value[25]), Convert.ToInt32(value[26]), Convert.ToInt32(value[28]), Convert.ToInt32(value[30]), Convert.ToInt32(value[31]), Convert.ToInt32(value[32]), Convert.ToInt32(value[33]), Convert.ToInt32(value[34]), Convert.ToInt32(value[35]), Convert.ToInt32(value[36])) into x
			orderby x.BaseId
			select x).ToArray();
		ItemTable.AddRange(collection);
		string[] array = (from x in Directory.GetFiles(text)
			where x.ToLower().Contains("item") && x.ToLower().Contains("_ext_") && x.ToLower().Contains("_us")
			orderby x
			select x).ToArray();
		string[] array2 = array;
		foreach (string fileName in array2)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			List<List<string>> list2 = _tableService.GetList(_tableService.GetTable(fileInfo.FullName));
			int number = Convert.ToInt32(fileInfo.Name.ToLower().Split(new string[1] { "_" }, StringSplitOptions.RemoveEmptyEntries)[2]);
			ItemExtension[] collection2 = (from value in list2
				select new ItemExtension(number, Convert.ToInt32(value[0]), value[1], Convert.ToInt32(value[2]), Convert.ToInt32(value[7]), Convert.ToInt32(value[8]), Convert.ToInt32(value[9]), Convert.ToInt32(value[10]), Convert.ToInt32(value[11]), Convert.ToInt32(value[12]), Convert.ToInt32(value[13]), Convert.ToInt32(value[14]), Convert.ToInt32(value[15]), Convert.ToInt32(value[16]), Convert.ToInt32(value[17]), Convert.ToInt32(value[18]), Convert.ToInt32(value[19]), Convert.ToInt32(value[20]), Convert.ToInt32(value[21]), Convert.ToInt32(value[22]), Convert.ToInt32(value[23]), Convert.ToInt32(value[24]), Convert.ToInt32(value[25]), Convert.ToInt32(value[26]), Convert.ToInt32(value[27]), Convert.ToInt32(value[28]), Convert.ToInt32(value[29]), Convert.ToInt32(value[31]), Convert.ToInt32(value[32]), Convert.ToInt32(value[33]), Convert.ToInt32(value[34]), Convert.ToInt32(value[35]), Convert.ToInt32(value[36]), Convert.ToInt32(value[37]), Convert.ToInt32(value[38]), Convert.ToInt32(value[39]), Convert.ToInt32(value[40]), Convert.ToInt32(value[41]), Convert.ToInt32(value[42]), Convert.ToInt32(value[43]), Convert.ToInt32(value[49]), Convert.ToInt32(value[50]), Convert.ToInt32(value[51]), Convert.ToInt32(value[52]), Convert.ToInt32(value[53])) into x
				orderby x.BaseId
				select x).ToArray();
			ItemExtensionTable.AddRange(collection2);
		}
		return Task.CompletedTask;
	}

	public static Item GetItemById(int itemId)
	{
		if (itemId < 0)
		{
			return null;
		}
		int baseId = itemId / 1000 * 1000;
		Item item = ItemTable.FirstOrDefault((Item x) => x.BaseId == baseId);
		if (item != null)
		{
			item.Extension = GetItemExtensionById(item.ExtensionNumber, itemId);
		}
		return item;
	}

	public static ItemExtension GetItemExtensionById(int number, int itemId)
	{
		int baseId = itemId % 10;
		if (itemId >= 1000000000)
		{
			baseId = itemId % 1000;
		}
		if (baseId == 0)
		{
			return null;
		}
		return ItemExtensionTable.FirstOrDefault((ItemExtension x) => x.Number == number && x.BaseId == baseId);
	}

	public static Task LoadSkillTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "skill_magic_main_us.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		Skill[] collection = (from x in list
			select new Skill(Convert.ToInt32(x[0]), x[2], Convert.ToInt32(x[4]), Convert.ToInt32(x[7]), Convert.ToInt32(x[8]), Convert.ToInt32(x[9]), Convert.ToInt32(x[10]), Convert.ToInt32(x[11]), Convert.ToInt32(x[14]), Convert.ToInt32(x[15]), Convert.ToInt32(x[16]), Convert.ToInt32(x[17]), Convert.ToInt32(x[20]), Convert.ToInt32(x[21]), Convert.ToInt32(x[22]), Convert.ToInt32(x[23]), Convert.ToInt32(x[28]), Convert.ToInt32(x[29]), Convert.ToInt32(x[30]), Convert.ToInt32(x[34])) into x
			orderby x.Id
			select x).ToArray();
		SkillTable.AddRange(collection);
		string[] array = (from x in Directory.GetFiles(text).Where(delegate(string x)
			{
				FileInfo fileInfo2 = new FileInfo(x);
				return fileInfo2.Name.ToLower().Contains("skill_magic_") && fileInfo2.Name.Length <= "skill_magic_99.tbl".Length;
			})
			orderby x
			select x).ToArray();
		string[] array2 = array;
		foreach (string fileName in array2)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			List<List<string>> list2 = _tableService.GetList(_tableService.GetTable(fileInfo.FullName));
			int number = Convert.ToInt32(fileInfo.Name.ToLower().Split(new string[2] { "_", ".tbl" }, StringSplitOptions.RemoveEmptyEntries)[2]);
			switch (number)
			{
			case 2:
				SkillExtensionTable.AddRange(list2.Select((List<string> x) => new SkillExtension(number, Convert.ToInt32(x[0]), Convert.ToInt32(x[5]))).ToArray());
				break;
			case 3:
				SkillExtensionTable.AddRange(list2.Select((List<string> x) => new SkillExtension(number, Convert.ToInt32(x[0]), Convert.ToInt32(x[2]), Convert.ToInt32(x[3]))).ToArray());
				break;
			case 4:
				SkillExtensionTable.AddRange(list2.Select((List<string> x) => new SkillExtension(number, Convert.ToInt32(x[0]), Convert.ToInt32(x[1]), Convert.ToInt32(x[2]), Convert.ToInt32(x[3]))).ToArray());
				break;
			default:
				SkillExtensionTable.AddRange(list2.Select((List<string> x) => new SkillExtension(number, Convert.ToInt32(x[0]))).ToArray());
				break;
			}
		}
		SkillTable.ForEach(delegate(Skill x)
		{
			Skill x2 = x;
			x2.Extension = SkillExtensionTable.FirstOrDefault((SkillExtension y) => y.Id == x2.Id && y.Number == x2.Type1);
		});
		LoadCustomSkillTable();
		return Task.CompletedTask;
	}

	private static void LoadCustomSkillTable()
	{
		Skill skill = new Skill(500344, "God Mode", -1, 2401, -1, 0, 0, 0, 1, 0, 0, 0, 9, 0, 0, 10, 4, 0, 0, 490006);
		skill.Extension = new SkillExtension(4, 500344, 1, 0, 3600);
		SkillTable.Add(skill);
		Skill skill2 = new Skill(500094, "Hyper Noah", -1, 2401, -1, 0, 0, 0, 1, 0, 0, 0, 9, 0, 0, 10, 4, 0, 0, 504004);
		skill2.Extension = new SkillExtension(4, 500094, 169, 0, 7200);
		SkillTable.Add(skill2);
		Skill skill3 = new Skill(494099, "Draki Blessing", -1, 2401, -1, 0, 0, 0, 1, 0, 0, 0, 9, 0, 0, 10, 4, 0, 0, 511560);
		skill3.Extension = new SkillExtension(4, 494099, 1, 0, 3600);
		SkillTable.Add(skill3);
		List<int> list = new List<int>();
		list.Add(1020);
		list.Add(1070);
		list.Add(1080);
		list.Add(2020);
		list.Add(2070);
		list.Add(2080);
		list.ForEach(delegate(int x)
		{
			Skill item = new Skill(999897, "Super Archer", 26, 500, 12, 0, 0, 532, 7, 0, x, 190, 13, 391010000, 13, 10, 2, 0, 0, 102003)
			{
				Extension = new SkillExtension(2, 999897, 8)
			};
			SkillTable.Add(item);
		});
	}

	public static List<Skill> GetSkillList()
	{
		return SkillTable;
	}

	public static Task LoadMonsterTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "mob_us.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		Monster[] collection = (from x in list
			select new Monster(Convert.ToInt32(x[0]), x[1], Convert.ToInt32(x[2]), Convert.ToInt32(x[3]), Convert.ToInt32(x[5])) into x
			orderby x.Id
			select x).ToArray();
		MonsterTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<Monster> GetMonsterList()
	{
		return MonsterTable;
	}

	public static Task LoadNpcTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "k_npc_us.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		Npc[] collection = (from x in list
			select new Npc(Convert.ToInt32(x[0]), x[1], Convert.ToInt32(x[2])) into x
			orderby x.Id
			select x).ToArray();
		NpcTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<Npc> GetNpcList()
	{
		return NpcTable;
	}

	public static Task LoadPositionTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "npcmopmap_info_us.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		Position[] collection = (from x in list
			select new Position(Convert.ToInt32(x[0]), Convert.ToInt32(x[1]), Convert.ToInt32(x[2]), Convert.ToInt32(x[4]), Convert.ToInt32(x[5]), x[6], Convert.ToInt32(x[7])) into x
			orderby x.Id
			select x).ToArray();
		PositionTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<Position> GetPositionList()
	{
		return PositionTable;
	}

	public static Task LoadItemSellTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "itemsell_table.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		ItemSell[] collection = (from x in list.Select(delegate(List<string> x)
			{
				List<int> list2 = new List<int>();
				for (int i = 0; i < 24; i++)
				{
					list2.Add(Convert.ToInt32(x[i + 2]));
				}
				return new ItemSell(Convert.ToInt32(x[1]), list2);
			})
			orderby x.SellingGroup
			select x).ToArray();
		ItemSellTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<ItemSell> GetItemSellList()
	{
		return ItemSellTable;
	}

	public static ItemSell GetItemSellByGroupId(int sellingGroup)
	{
		return ItemSellTable.FirstOrDefault((ItemSell x) => x.SellingGroup == sellingGroup);
	}

	public static Task LoadWarpInfoTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "warpinfo.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		WarpInfo[] collection = (from x in list
			select new WarpInfo(Convert.ToInt32(x[0]), x[1], x[5]) into x
			orderby x.Id
			select x).ToArray();
		WarpInfoTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<WarpInfo> GetWarpInfoList()
	{
		return WarpInfoTable;
	}

	public static Task LoadQuestHelperTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "quest_helper.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		QuestHelper[] collection = (from x in list
			select new QuestHelper(Convert.ToInt32(x[0]), Convert.ToInt32(x[2]), Convert.ToInt32(x[3]), Convert.ToInt32(x[5]), Convert.ToInt32(x[6]), Convert.ToInt32(x[7]), Convert.ToInt32(x[8]), Convert.ToInt32(x[9]), Convert.ToInt32(x[10]), Convert.ToInt16(x[11]), Convert.ToInt16(x[14]), x[16], Convert.ToInt32(x[17]), Convert.ToInt32(x[18]), Convert.ToInt32(x[19])) into x
			orderby x.NpcDescIndex
			orderby x.EventDataIndex
			select x).ToArray();
		QuestHelperTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<QuestHelper> GetQuestHelperList()
	{
		return QuestHelperTable;
	}

	public static Task LoadQuestGuideTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "quest_guide_us.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		QuestGuide[] collection = (from x in list
			select new QuestGuide(Convert.ToInt32(x[0]), Convert.ToInt32(x[1]), x[3], x[4]) into x
			orderby x.Id
			select x).ToArray();
		QuestGuideTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<QuestGuide> GetQuestGuideList()
	{
		return QuestGuideTable;
	}

	public static Task LoadQuestMonsterExchangeTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "quest_monster_exchange.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		QuestMonsterExchange[] collection = (from x in list
			select new QuestMonsterExchange(Convert.ToInt32(x[0]), new int[4, 2]
			{
				{
					Convert.ToInt32(x[1]),
					Convert.ToInt32(x[5])
				},
				{
					Convert.ToInt32(x[6]),
					Convert.ToInt32(x[10])
				},
				{
					Convert.ToInt32(x[11]),
					Convert.ToInt32(x[15])
				},
				{
					Convert.ToInt32(x[16]),
					Convert.ToInt32(x[20])
				}
			}) into x
			orderby x.Id
			select x).ToArray();
		QuestMonsterExchangeTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<QuestMonsterExchange> GetQuestMonsterExchangeList()
	{
		return QuestMonsterExchangeTable;
	}

	public static Task LoadQuestNpcDescTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "quest_npc_desc_us.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		QuestNpcDesc[] collection = (from x in list
			select new QuestNpcDesc(Convert.ToInt32(x[0]), Convert.ToInt32(x[1]), Convert.ToInt32(x[4]), Convert.ToInt32(x[5]), x[6], x[9], Convert.ToInt32(x[10]), Convert.ToInt32(x[11])) into x
			orderby x.Id
			select x).ToArray();
		QuestNpcDescTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<QuestNpcDesc> GetQuestNpcDescList()
	{
		return QuestNpcDescTable;
	}

	public static Task LoadQuestItemDescTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "quest_item_desc.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		QuestItemDesc[] collection = list.Select((List<string> x) => new QuestItemDesc(Convert.ToInt32(x[0]), Convert.ToInt32(x[1]), Convert.ToInt32(x[2]))).ToArray();
		QuestItemDescTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<QuestItemDesc> GetQuestItemDescList()
	{
		return QuestItemDescTable;
	}

	public static Task LoadItemExchangeTable()
	{
		string text = Directory.GetCurrentDirectory() + "\\data\\table";
		if (!Directory.Exists(text))
		{
			return Task.CompletedTask;
		}
		string path = Path.Combine(text, "item_exchange.tbl");
		if (!File.Exists(path))
		{
			return Task.CompletedTask;
		}
		List<List<string>> list = _tableService.GetList(_tableService.GetTable(path));
		ItemExchange[] collection = (from x in list
			select new ItemExchange(Convert.ToInt32(x[0]), new int[5, 2]
			{
				{
					Convert.ToInt32(x[3]),
					Convert.ToInt32(x[4])
				},
				{
					Convert.ToInt32(x[5]),
					Convert.ToInt32(x[6])
				},
				{
					Convert.ToInt32(x[7]),
					Convert.ToInt32(x[8])
				},
				{
					Convert.ToInt32(x[9]),
					Convert.ToInt32(x[10])
				},
				{
					Convert.ToInt32(x[11]),
					Convert.ToInt32(x[12])
				}
			}, new int[5, 2]
			{
				{
					Convert.ToInt32(x[13]),
					Convert.ToInt32(x[14])
				},
				{
					Convert.ToInt32(x[15]),
					Convert.ToInt32(x[16])
				},
				{
					Convert.ToInt32(x[17]),
					Convert.ToInt32(x[18])
				},
				{
					Convert.ToInt32(x[19]),
					Convert.ToInt32(x[20])
				},
				{
					Convert.ToInt32(x[21]),
					Convert.ToInt32(x[22])
				}
			}) into x
			orderby x.Id
			select x).ToArray();
		ItemExchangeTable.AddRange(collection);
		return Task.CompletedTask;
	}

	public static List<ItemExchange> GetItemExchangeList()
	{
		return ItemExchangeTable;
	}
}
