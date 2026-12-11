using System.Collections.Generic;

public class CustomHeroCharacteristicsComparer : IComparer<CustomHeroCharacteristics>
{
	private readonly CustomHeroService _customHeroService;

	public CustomHeroCharacteristicsComparer(CustomHeroService customHeroService)
	{
		_customHeroService = customHeroService;
	}

	public int Compare(CustomHeroCharacteristics x, CustomHeroCharacteristics y)
	{
		if (x == y)
		{
			return 0;
		}
		if (y == null)
		{
			return 1;
		}
		if (x == null)
		{
			return -1;
		}
		int num = x.level.CompareTo(y.level);
		if (num != 0)
		{
			return num;
		}
		int finalHeroPower = _customHeroService.GetFinalHeroPower(x.equipmentSlots, x.basePower, x.level);
		int finalHeroPower2 = _customHeroService.GetFinalHeroPower(y.equipmentSlots, y.basePower, y.level);
		int num2 = finalHeroPower;
		int value = finalHeroPower2;
		return num2.CompareTo(value);
	}
}
