using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class MetaQuestHeroRequirements : ICloneable
{
	public QuestHeroClass heroClass;

	public int level;

	public int power;

	public List<HeroAbility> abilities;

	public object Clone()
	{
		return new MetaQuestHeroRequirements
		{
			heroClass = heroClass,
			level = level,
			power = power,
			abilities = abilities.Select((HeroAbility x) => (HeroAbility)x.Clone()).ToList()
		};
	}
}
