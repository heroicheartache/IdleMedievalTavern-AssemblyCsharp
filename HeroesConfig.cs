using System.Collections.Generic;

public class HeroesConfig
{
	public readonly int HeroMaxLevel = 1000;

	public readonly int HeroAbilitySlotsQuantity = 12;

	public readonly int HeroAbilityMaxLevel = 1000;

	public Dictionary<string, HeroAbilityInfo> HeroAbilityInfos;

	public readonly float CulinaryTavernAbilityProfitBoost = 0.02f;

	public readonly float SommelierTavernAbilityProfitBoost = 0.02f;

	public readonly float HumoristTavernAbilityProfitBoost = 0.02f;

	public readonly float SybariteTavernAbilityProfitBoost = 0.02f;

	public readonly float HerbalistTavernAbilityProfitBoost = 0.02f;

	public readonly int KnightMinBasePower = 120;

	public readonly int KnightMaxBasePower = 120;

	public readonly int RangerMinBasePower = 90;

	public readonly int RangerMaxBasePower = 90;

	public readonly int SaboteurMinBasePower = 60;

	public readonly int SaboteurMaxBasePower = 60;

	public Dictionary<string, string[]> FemaleNames;

	public Dictionary<string, string[]> MaleNames;
}
