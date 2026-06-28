namespace KOXP.Data.Models;

public class QuestMonsterExchange
{
	public int Id { get; protected set; }

	public int[,] TargetNpcProto { get; protected set; }

	public QuestMonsterExchange(int id, int[,] targetNpcProto)
	{
		Id = id;
		TargetNpcProto = targetNpcProto;
	}
}
