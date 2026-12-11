using System.Collections.Generic;

public class CustomHeroComparerQuests : IComparer<CustomHero>
{
	private readonly MetaQuestsService _metaQuestsService;

	private readonly CustomHeroService _customHeroService;

	public CustomHeroComparerQuests(MetaQuestsService metaQuestsService, CustomHeroService customHeroService)
	{
		_metaQuestsService = metaQuestsService;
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
		bool flag = _metaQuestsService.IsHeroOnQuest(x);
		bool value = _metaQuestsService.IsHeroOnQuest(y);
		int num = flag.CompareTo(value);
		if (num != 0)
		{
			return num * -1;
		}
		return new CustomHeroCharacteristicsComparer(_customHeroService).Compare(x.characteristics, y.characteristics);
	}
}
