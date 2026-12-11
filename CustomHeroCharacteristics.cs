using System;
using System.Linq;

[Serializable]
public class CustomHeroCharacteristics : HeroCharacteristics
{
	public HeroGenderType gender;

	public int nameIndex;

	public int avatarIndex;

	public int skinColorIndex;

	public int hairColorIndex;

	public int eyesIndex;

	public int basePower;

	public HeroEquipmentSlot[] equipmentSlots;

	public HeroAbilitySlot[] abilitySlots;

	public TavernAbilityType tavernAbility;

	public override object Clone()
	{
		return new CustomHeroCharacteristics
		{
			level = level,
			heroClass = heroClass,
			gender = gender,
			nameIndex = nameIndex,
			avatarIndex = avatarIndex,
			skinColorIndex = skinColorIndex,
			hairColorIndex = hairColorIndex,
			eyesIndex = eyesIndex,
			basePower = basePower,
			equipmentSlots = equipmentSlots.Select((HeroEquipmentSlot x) => (HeroEquipmentSlot)x.Clone()).ToArray(),
			abilitySlots = abilitySlots.Select((HeroAbilitySlot x) => (HeroAbilitySlot)x.Clone()).ToArray(),
			tavernAbility = tavernAbility
		};
	}
}
