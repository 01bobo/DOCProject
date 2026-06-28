namespace KOXP.Data.Models;

public class QuestGuide
{
	public int Id { get; protected set; }

	public int MinLevel { get; protected set; }

	public string Title { get; protected set; }

	public string Description { get; protected set; }

	public QuestGuide(int id, int minLevel, string title, string description)
	{
		Id = id;
		MinLevel = minLevel;
		Title = title;
		Description = description;
	}
}
