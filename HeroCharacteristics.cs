using System;

[Serializable]
public class HeroCharacteristics : CustomerCharacteristics
{
	public HeroClassType heroClass;

	public override object Clone()
	{
		return new HeroCharacteristics
		{
			level = level,
			heroClass = heroClass
		};
	}
}
