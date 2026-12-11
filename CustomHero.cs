using System;

[Serializable]
public class CustomHero : ICloneable
{
	public string uuid;

	public string currentQuest;

	public CustomHeroCharacteristics characteristics;

	public object Clone()
	{
		return new CustomHero
		{
			uuid = uuid,
			currentQuest = currentQuest,
			characteristics = (CustomHeroCharacteristics)(characteristics?.Clone())
		};
	}
}
