using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class HeroAbilityService
{
	private readonly SignalBus _signalBus;

	private readonly LocalizationManager _localizationManager;

	private readonly ConfigManager _configManager;

	private readonly ResourceLoader _resourceLoader;

	private readonly MetaGameHelper _metaGameHelper;

	private readonly ITavernLogic _tavernLogic;

	[Inject]
	public HeroAbilityService(SignalBus signalBus, LocalizationManager localizationManager, ConfigManager configManager, ResourceLoader resourceLoader, MetaGameHelper metaGameHelper, ITavernLogic tavernLogic)
	{
		_signalBus = signalBus;
		_localizationManager = localizationManager;
		_configManager = configManager;
		_resourceLoader = resourceLoader;
		_metaGameHelper = metaGameHelper;
		_tavernLogic = tavernLogic;
	}

	public HeroAbilityInfo GetInfo(string id)
	{
		return _configManager.GetHeroesConfig().HeroAbilityInfos[id];
	}

	public List<HeroAbilityInfo> GetAllInfo()
	{
		return _configManager.GetHeroesConfig().HeroAbilityInfos.Values.ToList();
	}

	public List<HeroAbilityInfo> GetAllInfo(HeroClassType heroClass, bool anyClassInclude)
	{
		return _configManager.GetHeroesConfig().HeroAbilityInfos.Values.Where((HeroAbilityInfo x) => CompareClass(x.HeroClass, heroClass, anyClassInclude)).ToList();
	}

	public List<HeroAbilityInfo> GetAllInfo(HeroAbilityRarityType rarity)
	{
		return _configManager.GetHeroesConfig().HeroAbilityInfos.Values.Where((HeroAbilityInfo x) => x.Rarity == rarity).ToList();
	}

	public List<HeroAbilityInfo> GetAllInfo(HeroClassType heroClass, bool anyClassInclude, HeroAbilityRarityType rarity)
	{
		return _configManager.GetHeroesConfig().HeroAbilityInfos.Values.Where((HeroAbilityInfo x) => x.Rarity == rarity && CompareClass(x.HeroClass, heroClass, anyClassInclude)).ToList();
	}

	public void BuyAbility(CustomHero hero, HeroAbilitySlot slot, HeroAbility ability, int abilityLevel)
	{
		List<(CurrencyType, BigInteger)> upgradeCost = GetUpgradeCost(0, abilityLevel);
		_metaGameHelper.RemoveCurrencies(upgradeCost);
		slot.ability = ability;
		slot.ability.level = abilityLevel;
		_signalBus.Fire(new SignalHeroAbilityBought(hero));
	}

	public void UpgradeAbility(CustomHero hero, HeroAbility ability, int upgradeDelta)
	{
		List<(CurrencyType, BigInteger)> upgradeCost = GetUpgradeCost(ability.level, upgradeDelta);
		_metaGameHelper.RemoveCurrencies(upgradeCost);
		ability.level += upgradeDelta;
		_signalBus.Fire(new SignalHeroAbilityUpgraded(hero));
	}

	public bool IsReadyToBuy(int upgradeDelta)
	{
		List<(CurrencyType, BigInteger)> upgradeCost = GetUpgradeCost(0, upgradeDelta);
		return _metaGameHelper.IsEnoughCurrencies(upgradeCost);
	}

	public bool IsReadyToUpgrade(int currentLevel, int upgradeDelta)
	{
		HeroesConfig heroesConfig = _configManager.GetHeroesConfig();
		if (currentLevel + upgradeDelta > heroesConfig.HeroAbilityMaxLevel)
		{
			return false;
		}
		List<(CurrencyType, BigInteger)> upgradeCost = GetUpgradeCost(currentLevel, upgradeDelta);
		return _metaGameHelper.IsEnoughCurrencies(upgradeCost);
	}

	public List<(CurrencyType, BigInteger)> GetUpgradeCost(int currentLevel, int upgradeDelta)
	{
		BigInteger bigInteger = 500;
		BigInteger bigInteger2 = 5;
		BigInteger item = bigInteger;
		BigInteger item2 = bigInteger2;
		for (int i = 1; i <= upgradeDelta; i++)
		{
			int num = currentLevel + i;
			if (num > 1)
			{
				item += bigInteger + num * num * num * 15;
				item2 += bigInteger2 + num * 2;
			}
		}
		return new List<(CurrencyType, BigInteger)>
		{
			(CurrencyType.Coins, item),
			(CurrencyType.SkillScrolls, item2)
		};
	}

	public List<HeroAbility> GetAvailableToBuyAbilities(CustomHeroCharacteristics characteristics, HeroAbilityRarityType abilityRarity)
	{
		throw new DeprecatedException();
	}

	public HeroAbility GetNewHeroAbility(string id)
	{
		return new HeroAbility
		{
			id = id,
			level = 1
		};
	}

	public string GetLocalizedName(string id)
	{
		string title = GetInfo(id).Title;
		return _localizationManager.GetText(title);
	}

	public string GetLocalizedDescription(string id)
	{
		string text = GetInfo(id).Text;
		return _localizationManager.GetText(text);
	}

	public Sprite GetIconSprite(string id)
	{
		string image = GetInfo(id).Image;
		return _resourceLoader.GetHeroAbilitySprite(image);
	}

	private int GetHeroAbilityLevelSum(CustomHero customHero)
	{
		int num = 0;
		HeroAbilitySlot[] abilitySlots = customHero.characteristics.abilitySlots;
		foreach (HeroAbilitySlot heroAbilitySlot in abilitySlots)
		{
			if (heroAbilitySlot.ability != null)
			{
				num += heroAbilitySlot.ability.level;
			}
		}
		return num;
	}

	private bool CompareClass(HeroAbilityHeroClass abilityHeroClass, HeroClassType heroClass, bool anyClassInclude)
	{
		return abilityHeroClass switch
		{
			HeroAbilityHeroClass.Knight => heroClass == HeroClassType.Knight, 
			HeroAbilityHeroClass.Ranger => heroClass == HeroClassType.Ranger, 
			HeroAbilityHeroClass.Saboteur => heroClass == HeroClassType.Saboteur, 
			HeroAbilityHeroClass.Any => anyClassInclude, 
			_ => throw new NotImplementedException(), 
		};
	}
}
