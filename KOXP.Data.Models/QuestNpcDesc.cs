namespace KOXP.Data.Models;

public class QuestNpcDesc
{
	public int Id { get; protected set; }

	public int NpcProtoId { get; protected set; }

	public int Zone { get; protected set; }

	public int NpcType { get; protected set; }

	public string Name { get; protected set; }

	public string Description { get; protected set; }

	public int X { get; protected set; }

	public int Y { get; protected set; }

	public QuestNpcDesc(int id, int npcProtoId, int zone, int npcType, string name, string description, int x, int y)
	{
		Id = id;
		NpcProtoId = npcProtoId;
		Zone = zone;
		NpcType = npcType;
		Name = name;
		Description = description;
		X = x;
		Y = y;
	}
}
