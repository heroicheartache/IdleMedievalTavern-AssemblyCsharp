using System.Collections.Generic;

public class CustomHeroComparer : IComparer<CustomHero>
{
	private readonly CustomHeroService _customHeroService;

	public CustomHeroComparer(CustomHeroService customHeroService)
	{
		_customHeroService = customHeroService;
	}

	public int Compare(CustomHero x, CustomHero y)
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
		return new CustomHeroCharacteristicsComparer(_customHeroService).Compare(x.characteristics, y.characteristics);
	}
}
