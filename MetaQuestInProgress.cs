using System;

[Serializable]
public class MetaQuestInProgress : ICloneable
{
	public string uuid;

	public MetaQuest quest;

	public string hero;

	public DateTime startTime;

	public bool success;

	public object Clone()
	{
		return new MetaQuestInProgress
		{
			uuid = uuid,
			quest = (MetaQuest)(quest?.Clone()),
			hero = hero,
			startTime = startTime,
			success = success
		};
	}
}
