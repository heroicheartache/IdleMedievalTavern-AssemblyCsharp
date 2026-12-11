using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class HeroShopService : ITickable
{
	private const float CheckRefreshListRepeatTime = 1f;

	private readonly SignalBus _signalBus;

	private readonly GameSave _gameSave;

	private readonly ConfigManager _configManager;

	private readonly CustomHeroService _customHeroService;

	private readonly MetaGameHelper _metaGameHelper;

	private readonly HeroNamesService _heroNamesService;

	private readonly HeroAvatarService _heroAvatarService;

	private readonly ITavernLogic _tavernLogic;

	private readonly HeroAbilityService _heroAbilityService;

	private readonly AnalyticsService _analyticsService;

	private float _lastCheckRefreshListTime;

	[Inject]
	public HeroShopService(SignalBus signalBus, GameSave gameSave, ConfigManager configManager, CustomHeroService customHeroService, MetaGameHelper metaGameHelper, HeroNamesService heroNamesService, HeroAvatarService heroAvatarService, ITavernLogic tavernLogic, HeroAbilityService heroAbilityService, AnalyticsService analyticsService)
	{
		_signalBus = signalBus;
		_gameSave = gameSave;
		_configManager = configManager;
		_customHeroService = customHeroService;
		_metaGameHelper = metaGameHelper;
		_heroNamesService = heroNamesService;
		_heroAvatarService = heroAvatarService;
		_tavernLogic = tavernLogic;
		_heroAbilityService = heroAbilityService;
		_analyticsService = analyticsService;
		CheckRefreshList();
	}

	public void Tick()
	{
		if (Time.time - _lastCheckRefreshListTime >= 1f)
		{
			CheckRefreshList();
			_lastCheckRefreshListTime = Time.time;
		}
	}

	public TimeSpan GetRefreshTimeSpan()
	{
		DateTime currentDateTime = GetCurrentDateTime();
		return GetNextRefreshDateTime() - currentDateTime;
	}

	public void RefreshList()
	{
		List<HeroShopGoods> list = new List<HeroShopGoods>();
		list.Add((_gameSave.Tutorial.TutorialStage <= 6) ? GetNextSimpleHeroShopGoodsForTutorial(HeroClassType.Knight) : GetNextSimpleHeroShopGoods(HeroClassType.Knight));
		list.Add(GetNextPremiumHeroShopGoods(HeroClassType.Knight));
		list.Add(GetNextSimpleHeroShopGoods(HeroClassType.Ranger));
		list.Add(GetNextPremiumHeroShopGoods(HeroClassType.Ranger));
		list.Add(GetNextSimpleHeroShopGoods(HeroClassType.Saboteur));
		list.Add(GetNextPremiumHeroShopGoods(HeroClassType.Saboteur));
		_gameSave.CustomHeroShop.CurrentHeroShopGoods = list;
		_gameSave.CustomHeroShop.LastHeroShopListUpdateTime = GetCurrentDateTime();
		_signalBus.Fire<SignalHeroShopGoodsRefresh>();
	}

	private HeroShopGoods GetNextSimpleHeroShopGoods(HeroClassType classType)
	{
		HeroesConfig heroesConfig = _configManager.GetHeroesConfig();
		Dictionary<string, GameItemInfo> allItemInfos = _configManager.GetItemsConfig().AllItemInfos;
		HeroShopGoods heroShopGoods = new HeroShopGoods();
		HeroGenderType gender = HeroGenderType.Male;
		int nextHeroNameIndex = _heroNamesService.GetNextHeroNameIndex(gender);
		int nextHeroAvatarIndex = _heroAvatarService.GetNextHeroAvatarIndex(classType, gender);
		int skinColorIndex = UnityEngine.Random.Range(0, 6);
		int hairColorIndex = UnityEngine.Random.Range(0, 12);
		int eyesIndex = UnityEngine.Random.Range(0, 6);
		HeroClassType heroClass = classType;
		int level = 1;
		int randomBasePower = GetRandomBasePower(heroClass);
		HeroEquipmentSlot[] array = new HeroEquipmentSlot[5]
		{
			new HeroEquipmentSlot(GameItemPartId.head),
			new HeroEquipmentSlot(GameItemPartId.body),
			new HeroEquipmentSlot(GameItemPartId.feet),
			new HeroEquipmentSlot(GameItemPartId.left_hand),
			new HeroEquipmentSlot(GameItemPartId.right_hand)
		};
		HeroAbilitySlot[] array2 = new HeroAbilitySlot[heroesConfig.HeroAbilitySlotsQuantity];
		TavernAbilityType tavernAbility = EnumExtensions.Random<TavernAbilityType>(default(TavernAbilityType));
		for (int i = 0; i < array.Length; i++)
		{
			GameItemPartId partId = array[i].partId;
			string key = allItemInfos.First((KeyValuePair<string, GameItemInfo> x) => IsHeroClassEquals(x.Value.HeroClass, heroClass) && x.Value.PartId == partId && x.Value.Level == 3).Key;
			array[i].itemUUID = key;
		}
		for (int num = 0; num < array2.Length; num++)
		{
			HeroAbilityRarityType heroAbilityRarityType;
			switch (num)
			{
			case 0:
			case 1:
			case 2:
			case 3:
				heroAbilityRarityType = HeroAbilityRarityType.Common;
				break;
			case 4:
			case 5:
			case 6:
			case 7:
				heroAbilityRarityType = HeroAbilityRarityType.Rare;
				break;
			case 8:
			case 9:
			case 10:
			case 11:
				heroAbilityRarityType = HeroAbilityRarityType.Legendary;
				break;
			default:
				throw new NotImplementedException();
			}
			HeroAbilityRarityType rarity = heroAbilityRarityType;
			array2[num] = new HeroAbilitySlot
			{
				rarity = rarity,
				ability = null
			};
		}
		CustomHeroCharacteristics characteristics = new CustomHeroCharacteristics
		{
			gender = gender,
			nameIndex = nextHeroNameIndex,
			avatarIndex = nextHeroAvatarIndex,
			skinColorIndex = skinColorIndex,
			hairColorIndex = hairColorIndex,
			eyesIndex = eyesIndex,
			heroClass = heroClass,
			level = level,
			basePower = randomBasePower,
			equipmentSlots = array,
			abilitySlots = array2,
			tavernAbility = tavernAbility
		};
		heroShopGoods.uuid = UUIDUtils.GetUUID();
		heroShopGoods.customHero = new CustomHero
		{
			uuid = UUIDUtils.GetUUID(),
			characteristics = characteristics
		};
		heroShopGoods.premiumGoods = false;
		return heroShopGoods;
	}

	private HeroShopGoods GetNextPremiumHeroShopGoods(HeroClassType classType)
	{
		HeroesConfig heroesConfig = _configManager.GetHeroesConfig();
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		HeroShopGoods heroShopGoods = new HeroShopGoods();
		HeroGenderType gender = HeroGenderType.Male;
		int nextHeroNameIndex = _heroNamesService.GetNextHeroNameIndex(gender);
		int nextHeroAvatarIndex = _heroAvatarService.GetNextHeroAvatarIndex(classType, gender);
		int skinColorIndex = UnityEngine.Random.Range(0, 6);
		int hairColorIndex = UnityEngine.Random.Range(0, 12);
		int eyesIndex = UnityEngine.Random.Range(0, 6);
		HeroClassType heroClass = classType;
		int level = _tavernLogic.MaxShopMetaHeroLevel();
		int randomBasePower = GetRandomBasePower(heroClass);
		HeroEquipmentSlot[] array = new HeroEquipmentSlot[5]
		{
			new HeroEquipmentSlot(GameItemPartId.head),
			new HeroEquipmentSlot(GameItemPartId.body),
			new HeroEquipmentSlot(GameItemPartId.feet),
			new HeroEquipmentSlot(GameItemPartId.left_hand),
			new HeroEquipmentSlot(GameItemPartId.right_hand)
		};
		HeroAbilitySlot[] array2 = new HeroAbilitySlot[heroesConfig.HeroAbilitySlotsQuantity];
		TavernAbilityType tavernAbility = EnumExtensions.Random<TavernAbilityType>(default(TavernAbilityType));
		Dictionary<string, GameItemInfo> allItemInfos = itemsConfig.AllItemInfos;
		for (int i = 0; i < array.Length; i++)
		{
			GameItemPartId partId = array[i].partId;
			string key = allItemInfos.First((KeyValuePair<string, GameItemInfo> x) => IsHeroClassEquals(x.Value.HeroClass, heroClass) && x.Value.PartId == partId && x.Value.Level == _tavernLogic.MaxShopMetaHeroLevel()).Key;
			array[i].itemUUID = key;
		}
		List<HeroAbilityInfo> allInfo = _heroAbilityService.GetAllInfo(heroClass, anyClassInclude: false);
		for (int num = 0; num < array2.Length; num++)
		{
			HeroAbilityRarityType heroAbilityRarityType;
			switch (num)
			{
			case 0:
			case 1:
			case 2:
			case 3:
				heroAbilityRarityType = HeroAbilityRarityType.Common;
				break;
			case 4:
			case 5:
			case 6:
			case 7:
				heroAbilityRarityType = HeroAbilityRarityType.Rare;
				break;
			case 8:
			case 9:
			case 10:
			case 11:
				heroAbilityRarityType = HeroAbilityRarityType.Legendary;
				break;
			default:
				throw new NotImplementedException();
			}
			HeroAbilityRarityType rarity = heroAbilityRarityType;
			array2[num] = new HeroAbilitySlot
			{
				rarity = rarity,
				ability = new HeroAbility
				{
					id = allInfo[num].Id,
					level = _tavernLogic.MaxShopMetaHeroLevel()
				}
			};
		}
		CustomHeroCharacteristics characteristics = new CustomHeroCharacteristics
		{
			gender = gender,
			nameIndex = nextHeroNameIndex,
			avatarIndex = nextHeroAvatarIndex,
			skinColorIndex = skinColorIndex,
			hairColorIndex = hairColorIndex,
			eyesIndex = eyesIndex,
			heroClass = heroClass,
			level = level,
			basePower = randomBasePower,
			equipmentSlots = array,
			abilitySlots = array2,
			tavernAbility = tavernAbility
		};
		heroShopGoods.uuid = UUIDUtils.GetUUID();
		heroShopGoods.customHero = new CustomHero
		{
			uuid = UUIDUtils.GetUUID(),
			characteristics = characteristics
		};
		heroShopGoods.premiumGoods = true;
		return heroShopGoods;
	}

	private HeroShopGoods GetNextSimpleHeroShopGoodsForTutorial(HeroClassType classType)
	{
		HeroShopGoods nextSimpleHeroShopGoods = GetNextSimpleHeroShopGoods(classType);
		string key = _configManager.GetItemsConfig().AllItemInfos.First((KeyValuePair<string, GameItemInfo> x) => IsHeroClassEquals(x.Value.HeroClass, classType) && x.Value.PartId == GameItemPartId.body && x.Value.Level == 2).Key;
		nextSimpleHeroShopGoods.customHero.characteristics.equipmentSlots.First((HeroEquipmentSlot x) => x.partId == GameItemPartId.body).itemUUID = key;
		return nextSimpleHeroShopGoods;
	}

	private int GetRandomBasePower(HeroClassType classType)
	{
		HeroesConfig heroesConfig = _configManager.GetHeroesConfig();
		int num = 0;
		return num + classType switch
		{
			HeroClassType.Knight => UnityEngine.Random.Range(heroesConfig.KnightMinBasePower, heroesConfig.KnightMaxBasePower), 
			HeroClassType.Ranger => UnityEngine.Random.Range(heroesConfig.RangerMinBasePower, heroesConfig.RangerMaxBasePower), 
			HeroClassType.Saboteur => UnityEngine.Random.Range(heroesConfig.SaboteurMinBasePower, heroesConfig.SaboteurMaxBasePower), 
			_ => throw new NotImplementedException(), 
		};
	}

	public List<HeroShopGoods> GetList()
	{
		return _gameSave.CustomHeroShop.CurrentHeroShopGoods;
	}

	public async UniTask<(BuyCustomHeroResultType, CustomHero)> BuyCustomHero(int goodsIndex)
	{
		List<HeroShopGoods> list = GetList();
		HeroShopGoods heroShopGoods = list[goodsIndex];
		List<(CurrencyType, BigInteger)> goodsPrice = GetGoodsPrice(heroShopGoods);
		if (!_metaGameHelper.IsEnoughCurrencies(goodsPrice))
		{
			if (heroShopGoods.premiumGoods)
			{
				return (BuyCustomHeroResultType.NotEnoughCurrenciesGems, null);
			}
			return (BuyCustomHeroResultType.NotEnoughCurrenciesCoins, null);
		}
		heroShopGoods.hired = true;
		_gameSave.CustomHeroShop.CurrentHeroShopGoods = list;
		CustomHero customHero = new CustomHero
		{
			uuid = UUIDUtils.GetUUID(),
			characteristics = heroShopGoods.customHero.characteristics
		};
		HeroEquipmentSlot[] equipmentSlots = customHero.characteristics.equipmentSlots;
		foreach (HeroEquipmentSlot heroEquipmentSlot in equipmentSlots)
		{
			if (!string.IsNullOrEmpty(heroEquipmentSlot.itemUUID))
			{
				_metaGameHelper.AddEquipmentItem(heroEquipmentSlot.itemUUID);
			}
		}
		List<CustomHero> list2 = _customHeroService.GetList();
		list2.Add(customHero);
		_gameSave.CustomHeroes.Heroes = list2;
		_metaGameHelper.RemoveCurrencies(goodsPrice);
		_signalBus.Fire<SignalCustomHeroHired>();
		_analyticsService.SendHireHero(customHero.characteristics.heroClass, list2.Count);
		return (BuyCustomHeroResultType.Success, customHero);
	}

	public List<(CurrencyType, BigInteger)> GetGoodsPrice(HeroShopGoods goods)
	{
		if (goods.premiumGoods)
		{
			return new List<(CurrencyType, BigInteger)> { (CurrencyType.Gems, 10 * _tavernLogic.MaxShopMetaHeroLevel()) };
		}
		int count = _customHeroService.GetList().Count;
		BigInteger item = 1000;
		if (count > 0)
		{
			item = 1000 + count * count * count * count * 100;
		}
		return new List<(CurrencyType, BigInteger)> { (CurrencyType.Coins, item) };
	}

	private bool IsHeroClassEquals(GameItemHeroClass a, HeroClassType b)
	{
		return a switch
		{
			GameItemHeroClass.Any => true, 
			GameItemHeroClass.Knight => b == HeroClassType.Knight, 
			GameItemHeroClass.Ranger => b == HeroClassType.Ranger, 
			GameItemHeroClass.Saboteur => b == HeroClassType.Saboteur, 
			_ => throw new NotImplementedException(), 
		};
	}

	private DateTime GetCurrentDateTime()
	{
		return DateTime.UtcNow;
	}

	private DateTime GetNextRefreshDateTime()
	{
		return _gameSave.CustomHeroShop.LastHeroShopListUpdateTime.AddSeconds(_configManager.GetMetaConfig().RefreshHeroShopGoodsTime);
	}

	private async void CheckRefreshList()
	{
		DateTime currentDateTime = GetCurrentDateTime();
		DateTime nextRefreshDateTime = GetNextRefreshDateTime();
		if (currentDateTime >= nextRefreshDateTime)
		{
			await Task.Delay(1000);
			RefreshList();
		}
	}
}
