using System;

[Serializable]
public class HeroShopGoods : ICloneable
{
	public string uuid;

	public CustomHero customHero;

	public bool premiumGoods;

	public bool hired;

	public object Clone()
	{
		return new HeroShopGoods
		{
			uuid = uuid,
			customHero = (CustomHero)(customHero?.Clone()),
			premiumGoods = premiumGoods,
			hired = hired
		};
	}
}
