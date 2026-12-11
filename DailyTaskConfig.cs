using System;

[Serializable]
public class DailyTaskConfig : ICloneable
{
	public string TaskType;

	public int MinValue;

	public int MaxValue;

	public object Clone()
	{
		return new DailyTaskConfig
		{
			TaskType = TaskType,
			MinValue = MinValue,
			MaxValue = MaxValue
		};
	}
}
