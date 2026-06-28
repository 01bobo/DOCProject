namespace KOXP.Data.Models;

public class QuestHelper
{
	public int BaseId { get; set; }

	public int MessageType { get; protected set; }

	public int Level { get; protected set; }

	public int Class { get; protected set; }

	public int Nation { get; protected set; }

	public int QuestType { get; protected set; }

	public int Zone { get; protected set; }

	public int NpcProtoId { get; protected set; }

	public int EventDataIndex { get; protected set; }

	public int EventStatus { get; protected set; }

	public int ItemExchangeIndex { get; protected set; }

	public string LuaName { get; protected set; }

	public int GuideIndex { get; protected set; }

	public int NpcDescIndex { get; protected set; }

	public int QuestSolo { get; protected set; }

	public QuestHelper(int baseId, int messageType, int level, int classId, int nation, int questType, int zone, int npcProtoId, int eventDataIndex, int eventStatus, int itemExchangeIndex, string luaName, int guideIndex, int npcDescIndex, int questSolo)
	{
		BaseId = baseId;
		MessageType = messageType;
		Level = level;
		Class = classId;
		Nation = nation;
		QuestType = questType;
		Zone = zone;
		NpcProtoId = npcProtoId;
		EventDataIndex = eventDataIndex;
		EventStatus = eventStatus;
		ItemExchangeIndex = itemExchangeIndex;
		LuaName = luaName;
		GuideIndex = guideIndex;
		NpcDescIndex = npcDescIndex;
		QuestSolo = questSolo;
	}
}
