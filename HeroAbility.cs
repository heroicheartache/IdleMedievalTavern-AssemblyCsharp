using System;

[Serializable]
public class HeroAbility : ICloneable
{
	public string id;

	public int level;

	public object Clone()
	{
		return new HeroAbility
		{
			id = id,
			level = level
		};
	}
}
