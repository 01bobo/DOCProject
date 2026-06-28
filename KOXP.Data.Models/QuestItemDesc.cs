namespace KOXP.Data.Models;

public class QuestItemDesc
{
	public int Id { get; protected set; }

	public int ItemId { get; protected set; }

	public int NpcDescIndex { get; protected set; }

	public QuestItemDesc(int id, int itemId, int npcDescIndex)
	{
		Id = id;
		ItemId = itemId;
		NpcDescIndex = npcDescIndex;
	}
}
