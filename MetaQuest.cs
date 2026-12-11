using System;
using System.Collections.Generic;
using System.Numerics;

[Serializable]
public class MetaQuest : ICloneable
{
	public string uuid;

	public string id;

	public float completeDuration;

	public MetaQuestHeroRequirements heroRequirements;

	public BigInteger coinsReward;

	public BigInteger heroScrollsReward;

	public BigInteger skillScrollsReward;

	public List<string> equipmentReward;

	public List<string> convinceHeroes;

	public bool costIncreased;

	public object Clone()
	{
		return new MetaQuest
		{
			uuid = uuid,
			id = id,
			completeDuration = completeDuration,
			heroRequirements = (MetaQuestHeroRequirements)heroRequirements.Clone(),
			coinsReward = coinsReward,
			heroScrollsReward = heroScrollsReward,
			skillScrollsReward = skillScrollsReward,
			equipmentReward = new List<string>(equipmentReward),
			convinceHeroes = new List<string>(convinceHeroes),
			costIncreased = costIncreased
		};
	}
}
