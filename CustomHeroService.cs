using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class CustomHeroService
{
	private readonly SignalBus _signalBus;

	private readonly GameSave _gameSave;

	private readonly ConfigManager _configManager;

	private readonly MetaGameHelper _metaGameHelper;

	[Inject]
	public CustomHeroService(SignalBus signalBus, GameSave gameSave, ConfigManager configManager, MetaGameHelper metaGameHelper)
	{
		_signalBus = signalBus;
		_gameSave = gameSave;
		_configManager = configManager;
		_metaGameHelper = metaGameHelper;
	}

	public int GetMinHeroLevel()
	{
		List<CustomHero> list = GetList();
		if (list.Count == 0)
		{
			return 0;
		}
		return list.Min((CustomHero x) => x.characteristics.level);
	}

	public int GetMaxHeroLevel()
	{
		List<CustomHero> list = GetList();
		if (list.Count == 0)
		{
			return 0;
		}
		return list.Max((CustomHero x) => x.characteristics.level);
	}

	public int GetMinHeroSkillLevel()
	{
		List<CustomHero> list = GetList();
		if (list.Count == 0)
		{
			return 0;
		}
		return list.Min((CustomHero x) => x.characteristics.abilitySlots.Select((HeroAbilitySlot y) => y.ability?.level ?? 0).Min());
	}

	public int GetMaxHeroSkillLevel()
	{
		List<CustomHero> list = GetList();
		if (list.Count == 0)
		{
			return 0;
		}
		return list.Max((CustomHero x) => x.characteristics.abilitySlots.Select((HeroAbilitySlot y) => y.ability?.level ?? 0).Max());
	}

	public List<CustomHero> GetList()
	{
		return _gameSave.CustomHeroes.Heroes;
	}

	public int GetHeroIndex(CustomHero hero)
	{
		return GetList().FindIndex((CustomHero x) => x.uuid == hero.uuid);
	}

	public void FireHero(int heroIndex)
	{
		List<CustomHero> list = GetList();
		list.RemoveAt(heroIndex);
		_gameSave.CustomHeroes.Heroes = list;
		_signalBus.Fire<SignalCustomHeroFired>();
	}

	public int GetFinalHeroPower(HeroEquipmentSlot[] equipmentSlots, int basePower, int level)
	{
		int num = basePower;
		if (level > 1)
		{
			num += num * level * level / 10;
		}
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		int num2 = 0;
		foreach (HeroEquipmentSlot heroEquipmentSlot in equipmentSlots)
		{
			if (!string.IsNullOrEmpty(heroEquipmentSlot.itemUUID))
			{
				GameItemInfo gameItemInfo = itemsConfig.AllItemInfos[heroEquipmentSlot.itemUUID];
				num2 += gameItemInfo.Power;
			}
		}
		return num + num2;
	}

	public int GetFinalHeroAbilityLevel(CustomHeroCharacteristics characteristics, HeroAbilityRarityType abilityRarity, int abilityLevel)
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		int num = 0;
		HeroEquipmentSlot[] equipmentSlots = characteristics.equipmentSlots;
		foreach (HeroEquipmentSlot heroEquipmentSlot in equipmentSlots)
		{
			if (!string.IsNullOrEmpty(heroEquipmentSlot.itemUUID))
			{
				GameItemInfo gameItemInfo = itemsConfig.AllItemInfos[heroEquipmentSlot.itemUUID];
				int num2 = num;
				num = num2 + abilityRarity switch
				{
					HeroAbilityRarityType.Common => gameItemInfo.SkillsCommon, 
					HeroAbilityRarityType.Rare => gameItemInfo.SkillsRare, 
					HeroAbilityRarityType.Legendary => gameItemInfo.SkillsLegendary, 
					_ => throw new NotImplementedException(), 
				};
			}
		}
		return Mathf.RoundToInt(abilityLevel + num);
	}

	public bool IsHeroMaxLevel(CustomHero hero)
	{
		HeroesConfig heroesConfig = _configManager.GetHeroesConfig();
		return hero.characteristics.level >= heroesConfig.HeroMaxLevel;
	}

	public bool IsEnoughCurrenciesToUpgradeHero(CustomHero hero, int upgradeDelta)
	{
		List<(CurrencyType, BigInteger)> upgradeCost = GetUpgradeCost(hero.characteristics.level, upgradeDelta);
		return _metaGameHelper.IsEnoughCurrencies(upgradeCost);
	}

	public void UpgradeHero(CustomHero hero, int upgradeDelta)
	{
		int level = hero.characteristics.level;
		hero.characteristics.level = level + upgradeDelta;
		_gameSave.CustomHeroes.Heroes = GetList();
		List<(CurrencyType, BigInteger)> upgradeCost = GetUpgradeCost(level, upgradeDelta);
		_metaGameHelper.RemoveCurrencies(upgradeCost);
		_signalBus.Fire(new SignalHeroUpgraded(hero));
	}

	public List<(CurrencyType, BigInteger)> GetUpgradeCost(int currentLevel, int upgradeDelta)
	{
		BigInteger bigInteger = 1000;
		BigInteger bigInteger2 = 10;
		BigInteger item = bigInteger;
		BigInteger item2 = bigInteger2;
		for (int i = 1; i <= upgradeDelta; i++)
		{
			int num = currentLevel + i - 1;
			if (num > 1)
			{
				item += bigInteger + num * num * num * 100;
				item2 += bigInteger2 + num / 2 * 10;
			}
		}
		return new List<(CurrencyType, BigInteger)>
		{
			(CurrencyType.Coins, item),
			(CurrencyType.HeroScrolls, item2)
		};
	}
}
