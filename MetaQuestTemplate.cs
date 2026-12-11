public class MetaQuestTemplate
{
	public readonly MetaQuestTemplateType Type;

	public readonly string Title;

	public readonly string Description;

	public readonly string Thumbnail;

	public MetaQuestTemplate(MetaQuestTemplateType type, string title, string description, string thumbnail)
	{
		Type = type;
		Title = title;
		Description = description;
		Thumbnail = thumbnail;
	}
}
