public static class CurrencyTypeUtils
{
	public static bool IsCurrencyName(string value)
	{
		switch (value)
		{
		case "coins":
		case "gems":
		case "energy":
		case "rating":
		case "people":
		case "armor_scrolls":
		case "hero_scrolls":
		case "skill_scrolls":
			return true;
		default:
			return false;
		}
	}

	public static string GetString(this CurrencyType value)
	{
		return value switch
		{
			CurrencyType.Coins => "coins", 
			CurrencyType.Gems => "gems", 
			CurrencyType.Energy => "energy", 
			CurrencyType.Rating => "rating", 
			CurrencyType.People => "people", 
			CurrencyType.ArmorScrolls => "armor_scrolls", 
			CurrencyType.HeroScrolls => "hero_scrolls", 
			CurrencyType.SkillScrolls => "skill_scrolls", 
			_ => "", 
		};
	}

	public static CurrencyType GetGameCurrency(string value)
	{
		if (value.Equals("coins"))
		{
			return CurrencyType.Coins;
		}
		if (value.Equals("gems"))
		{
			return CurrencyType.Gems;
		}
		if (value.Equals("energy"))
		{
			return CurrencyType.Energy;
		}
		if (value.Equals("rating"))
		{
			return CurrencyType.Rating;
		}
		if (value.Equals("people"))
		{
			return CurrencyType.People;
		}
		if (value.Equals("armor_scrolls"))
		{
			return CurrencyType.ArmorScrolls;
		}
		if (value.Equals("hero_scrolls"))
		{
			return CurrencyType.HeroScrolls;
		}
		if (value.Equals("skill_scrolls"))
		{
			return CurrencyType.SkillScrolls;
		}
		return CurrencyType.MaxNumOfCurrencies;
	}

	public static string GetLocalizedNameKey(this CurrencyType value)
	{
		return value switch
		{
			CurrencyType.Coins => "coins", 
			CurrencyType.Gems => "gems", 
			CurrencyType.Energy => "energy", 
			CurrencyType.Rating => "rating", 
			CurrencyType.People => "people", 
			CurrencyType.ArmorScrolls => "armor_scrolls", 
			CurrencyType.HeroScrolls => "scroll_hero_title", 
			CurrencyType.SkillScrolls => "scroll_skill_title", 
			_ => "", 
		};
	}

	public static string GetLocalizedDescKey(this CurrencyType value)
	{
		return value switch
		{
			CurrencyType.Coins => "coins", 
			CurrencyType.Gems => "gems", 
			CurrencyType.Energy => "energy", 
			CurrencyType.Rating => "rating", 
			CurrencyType.People => "people", 
			CurrencyType.ArmorScrolls => "armor_scrolls", 
			CurrencyType.HeroScrolls => "scroll_hero", 
			CurrencyType.SkillScrolls => "scroll_skill", 
			_ => "", 
		};
	}
}
