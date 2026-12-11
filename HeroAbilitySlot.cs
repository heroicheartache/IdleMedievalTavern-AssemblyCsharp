using System;

[Serializable]
public class HeroAbilitySlot : ICloneable
{
	public HeroAbilityRarityType rarity;

	public HeroAbility ability;

	public object Clone()
	{
		return new HeroAbilitySlot
		{
			rarity = rarity,
			ability = (HeroAbility)(ability?.Clone())
		};
	}
}
