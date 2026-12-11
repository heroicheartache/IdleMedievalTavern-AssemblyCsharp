using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class MetaQuestsService : ITickable
{
	private const float CheckRefreshNewQuestsRepeatTime = 1f;

	private const float CheckInProgressQuestsRepeatTime = 1f;

	private readonly SignalBus _signalBus;

	private readonly GameSave _gameSave;

	private readonly ConfigManager _configManager;

	private readonly CustomHeroService _customHeroService;

	private readonly HeroEquipmentService _heroEquipmentService;

	private readonly MetaGameHelper _metaGameHelper;

	private readonly ITavernLogic _tavernLogic;

	private readonly LocalizationManager _localizationManager;

	private readonly ResourceLoader _resourceLoader;

	private readonly UIService _uiService;

	private float _lastCheckRefreshNewQuestsTime;

	private float _lastCheckInProgressQuestsTime;

	private Dictionary<MetaQuestInProgress, int> _cachedInProgressQuestsSeconds;

	private bool tutorialQuestGenerated;

	public int RejectedQuests { get; private set; }

	[Inject]
	public MetaQuestsService(SignalBus signalBus, GameSave gameSave, ConfigManager configManager, CustomHeroService customHeroService, HeroEquipmentService heroEquipmentService, MetaGameHelper metaGameHelper, ITavernLogic tavernLogic, LocalizationManager localizationManager, ResourceLoader resourceLoader, UIService uiService)
	{
		_signalBus = signalBus;
		_gameSave = gameSave;
		_configManager = configManager;
		_customHeroService = customHeroService;
		_heroEquipmentService = heroEquipmentService;
		_metaGameHelper = metaGameHelper;
		_tavernLogic = tavernLogic;
		_localizationManager = localizationManager;
		_resourceLoader = resourceLoader;
		_uiService = uiService;
	}

	public void Tick()
	{
		CheckRefreshNewQuestsTimer();
		CheckInProgressQuestsUpdateTimer();
	}

	public MetaQuestConfig GetInfo(string id)
	{
		return _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).TavernMetaQuestsConfig.MetaQuests[id];
	}

	public bool CanIncreaseCost(MetaQuest metaQuest)
	{
		if (metaQuest.convinceHeroes.Count == 0)
		{
			return !metaQuest.costIncreased;
		}
		return false;
	}

	public bool CanConvince(MetaQuest metaQuest, CustomHero hero)
	{
		return false;
	}

	public bool CanTakeQuest(MetaQuest metaQuest, CustomHero hero)
	{
		if (hero == null)
		{
			return false;
		}
		if (metaQuest.convinceHeroes.Contains(hero.uuid))
		{
			return true;
		}
		MetaQuestHeroRequirements heroRequirements = metaQuest.heroRequirements;
		CustomHeroCharacteristics characteristics = hero.characteristics;
		if (heroRequirements.heroClass != QuestHeroClass.All && heroRequirements.heroClass != (QuestHeroClass)characteristics.heroClass)
		{
			return false;
		}
		if (heroRequirements.level > characteristics.level)
		{
			return false;
		}
		if (heroRequirements.power > _customHeroService.GetFinalHeroPower(characteristics.equipmentSlots, characteristics.basePower, characteristics.level))
		{
			return false;
		}
		foreach (HeroAbility requirementAbility in heroRequirements.abilities)
		{
			HeroAbilitySlot heroAbilitySlot = characteristics.abilitySlots.FirstOrDefault((HeroAbilitySlot x) => x.ability != null && x.ability.id == requirementAbility.id);
			if (heroAbilitySlot == null || heroAbilitySlot.ability.level < requirementAbility.level)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsHeroOnQuest(CustomHero hero)
	{
		return !string.IsNullOrEmpty(hero.currentQuest);
	}

	public void ClaimQuest(MetaQuestInProgress quest, bool forceSuccess)
	{
		List<MetaQuestInProgress> currentInProgressQuests = GetCurrentInProgressQuests();
		currentInProgressQuests.RemoveAll((MetaQuestInProgress x) => x.uuid == quest.uuid);
		_gameSave.MetaQuests.CurrentInProgressMetaQuests = currentInProgressQuests;
		_signalBus.Fire<SignalMetaQuestsInProgressChanged>();
		CustomHero customHero = _customHeroService.GetList().First((CustomHero x) => x.uuid == quest.hero);
		customHero.currentQuest = string.Empty;
		_heroEquipmentService.BreakEquipment(customHero, out var wornItems, out var brokenItems);
		_gameSave.CustomHeroes.Heroes = _customHeroService.GetList();
		if (quest.success | forceSuccess)
		{
			List<(CurrencyType, BigInteger)> list = new List<(CurrencyType, BigInteger)>
			{
				(CurrencyType.Coins, quest.quest.costIncreased ? (quest.quest.coinsReward * 2) : quest.quest.coinsReward),
				(CurrencyType.HeroScrolls, quest.quest.heroScrollsReward),
				(CurrencyType.SkillScrolls, quest.quest.skillScrollsReward)
			};
			_metaGameHelper.AddCurrencies(list);
			_signalBus.Fire(new SignalMetaQuestClaimed(quest, list));
			foreach (string item in quest.quest.equipmentReward)
			{
				_metaGameHelper.AddEquipmentItem(item);
			}
		}
		if (_gameSave.Tutorial.TutorialStage > 6 && (wornItems.Count > 0 || brokenItems.Count > 0))
		{
			_uiService.GetPanel<BrokenEquipmentPanel>().Init(wornItems, brokenItems);
			_uiService.PushPanel<BrokenEquipmentPanel>();
		}
	}

	public void TakeQuest(MetaQuest metaQuest, CustomHero hero)
	{
		List<MetaQuest> currentNewMetaQuests = _gameSave.MetaQuests.CurrentNewMetaQuests;
		currentNewMetaQuests.RemoveAll((MetaQuest x) => x.uuid == metaQuest.uuid);
		_gameSave.MetaQuests.CurrentNewMetaQuests = currentNewMetaQuests;
		List<MetaQuestInProgress> currentInProgressMetaQuests = _gameSave.MetaQuests.CurrentInProgressMetaQuests;
		currentInProgressMetaQuests.Add(new MetaQuestInProgress
		{
			uuid = UUIDUtils.GetUUID(),
			quest = metaQuest,
			hero = hero.uuid,
			startTime = GetCurrentDateTime(),
			success = true
		});
		_gameSave.MetaQuests.CurrentInProgressMetaQuests = currentInProgressMetaQuests;
		hero.currentQuest = currentInProgressMetaQuests[^1].uuid;
		_gameSave.CustomHeroes.Heroes = _customHeroService.GetList();
		_signalBus.Fire<SignalMetaQuestsInProgressChanged>();
		RefreshNewQuests();
	}

	public void RejectQuest(MetaQuest metaQuest, bool resetCounter)
	{
		if (resetCounter)
		{
			RejectedQuests = 0;
		}
		else
		{
			RejectedQuests++;
		}
		List<MetaQuest> currentNewMetaQuests = _gameSave.MetaQuests.CurrentNewMetaQuests;
		currentNewMetaQuests.RemoveAll((MetaQuest x) => x.uuid == metaQuest.uuid);
		_gameSave.MetaQuests.CurrentNewMetaQuests = currentNewMetaQuests;
		RefreshNewQuests();
	}

	public void ConvinceQuest(MetaQuest quest, CustomHero hero)
	{
		List<MetaQuest> currentNewMetaQuests = _gameSave.MetaQuests.CurrentNewMetaQuests;
		MetaQuest metaQuest = currentNewMetaQuests.First((MetaQuest x) => x.uuid == quest.uuid);
		metaQuest.convinceHeroes.Add(hero.uuid);
		_gameSave.MetaQuests.CurrentNewMetaQuests = currentNewMetaQuests;
		_signalBus.Fire(new SignalMetaQuestConvinced(metaQuest));
	}

	public void IncreaseCostQuest(MetaQuest quest)
	{
		List<MetaQuest> currentNewMetaQuests = _gameSave.MetaQuests.CurrentNewMetaQuests;
		MetaQuest metaQuest = currentNewMetaQuests.First((MetaQuest x) => x.uuid == quest.uuid);
		metaQuest.costIncreased = true;
		_gameSave.MetaQuests.CurrentNewMetaQuests = currentNewMetaQuests;
		_signalBus.Fire(new SignalMetaQuestCostIncreased(metaQuest));
	}

	private void CheckRefreshNewQuestsTimer()
	{
		if (Time.time - _lastCheckRefreshNewQuestsTime >= 1f)
		{
			CheckRefreshNewQuests();
			_lastCheckRefreshNewQuestsTime = Time.time;
		}
	}

	private void CheckInProgressQuestsUpdateTimer()
	{
		if (Time.time - _lastCheckInProgressQuestsTime >= 1f)
		{
			CheckInProgressQuestsUpdate();
			_lastCheckInProgressQuestsTime = Time.time;
		}
	}

	public TimeSpan GetRefreshNewQuestsTimeSpan()
	{
		DateTime currentDateTime = GetCurrentDateTime();
		return GetNextRefreshNewQuestsDateTime() - currentDateTime;
	}

	public List<MetaQuest> GetCurrentNewQuests()
	{
		return _gameSave.MetaQuests.CurrentNewMetaQuests;
	}

	public List<MetaQuestInProgress> GetCurrentInProgressQuests()
	{
		return _gameSave.MetaQuests.CurrentInProgressMetaQuests;
	}

	public void RefreshNewQuests()
	{
		List<MetaQuest> list = new List<MetaQuest>();
		if (_gameSave.Tutorial.TutorialStage <= 6 && !tutorialQuestGenerated)
		{
			list.Add(GetNextMetaQuestForTutorial());
			tutorialQuestGenerated = true;
		}
		else
		{
			float num = UnityEngine.Random.Range(0f, 1f);
			if (num < 0.2f)
			{
				list.Add(GetNextMetaQuest(1));
			}
			else if (num < 0.5f)
			{
				list.Add(GetNextMetaQuest(2));
			}
			else if (num < 0.8f)
			{
				list.Add(GetNextMetaQuest(3));
			}
			else if (num < 0.9f)
			{
				list.Add(GetNextMetaQuest(4));
			}
			else
			{
				list.Add(GetNextMetaQuest(5));
			}
		}
		_gameSave.MetaQuests.CurrentNewMetaQuests = list;
		_gameSave.MetaQuests.LastNewMetaQuestsUpdateTime = GetCurrentDateTime();
		_signalBus.Fire<SignalNewMetaQuestsRefresh>();
	}

	private MetaQuest GetNextMetaQuest(int number)
	{
		List<MetaQuestConfig> availableMetaQuests = GetAvailableMetaQuests();
		MetaQuestConfig metaQuestConfig = availableMetaQuests[UnityEngine.Random.Range(0, availableMetaQuests.Count)];
		QuestHeroClass requirementClass = metaQuestConfig.HeroClass;
		int requirementLevel = UnityEngine.Random.Range(_customHeroService.GetMinHeroLevel(), _customHeroService.GetMaxHeroLevel() + 2);
		requirementLevel = Mathf.Clamp(requirementLevel, _tavernLogic.MinMetaHeroLevel(), _tavernLogic.MaxMetaHeroLevel());
		if (requirementLevel == 0)
		{
			requirementLevel = 1;
		}
		int finalHeroPower;
		switch (number)
		{
		case 1:
		case 2:
		{
			HeroEquipmentSlot[] equipmentSlots = new HeroEquipmentSlot[0];
			int basePower2 = UnityEngine.Random.Range(GetMinBasePower(requirementClass), GetMaxBasePower(requirementClass));
			finalHeroPower = _customHeroService.GetFinalHeroPower(equipmentSlots, basePower2, requirementLevel);
			break;
		}
		case 3:
		case 4:
		case 5:
		{
			Dictionary<string, GameItemInfo> allItemInfos = _configManager.GetItemsConfig().AllItemInfos;
			HeroEquipmentSlot[] array = new HeroEquipmentSlot[5]
			{
				new HeroEquipmentSlot(GameItemPartId.head),
				new HeroEquipmentSlot(GameItemPartId.body),
				new HeroEquipmentSlot(GameItemPartId.feet),
				new HeroEquipmentSlot(GameItemPartId.left_hand),
				new HeroEquipmentSlot(GameItemPartId.right_hand)
			};
			for (int i = 0; i < array.Length; i++)
			{
				GameItemPartId partId = array[i].partId;
				IEnumerable<KeyValuePair<string, GameItemInfo>> source = allItemInfos.Where((KeyValuePair<string, GameItemInfo> x) => IsHeroClassEquals(x.Value.HeroClass, requirementClass) && x.Value.PartId == partId && x.Value.Level <= requirementLevel);
				int maxSuitEquipmentItems = source.Select((KeyValuePair<string, GameItemInfo> x) => x.Value.Level).Max();
				string key = source.First((KeyValuePair<string, GameItemInfo> x) => x.Value.Level == maxSuitEquipmentItems).Key;
				array[i].itemUUID = key;
			}
			int basePower = UnityEngine.Random.Range(GetMinBasePower(requirementClass), GetMaxBasePower(requirementClass));
			finalHeroPower = _customHeroService.GetFinalHeroPower(array, basePower, requirementLevel);
			float num = 1f;
			finalHeroPower = Mathf.RoundToInt((float)finalHeroPower * num);
			break;
		}
		default:
			throw new NotImplementedException();
		}
		int value = UnityEngine.Random.Range(_customHeroService.GetMinHeroSkillLevel(), _customHeroService.GetMaxHeroSkillLevel() + 2);
		int value2 = UnityEngine.Random.Range(_customHeroService.GetMinHeroSkillLevel(), _customHeroService.GetMaxHeroSkillLevel() + 2);
		value = Mathf.Clamp(value, _tavernLogic.MinMetaSkillLevel(), _tavernLogic.MaxMetaSkillLevel());
		value2 = Mathf.Clamp(value2, _tavernLogic.MinMetaSkillLevel(), _tavernLogic.MaxMetaSkillLevel());
		if (value == 0)
		{
			value = 1;
		}
		if (value2 == 0)
		{
			value2 = 1;
		}
		List<HeroAbility> list;
		switch (number)
		{
		case 1:
		case 2:
			list = new List<HeroAbility>();
			break;
		case 3:
			list = new List<HeroAbility>
			{
				new HeroAbility
				{
					id = metaQuestConfig.SkillCommon,
					level = value
				}
			};
			break;
		case 4:
			list = new List<HeroAbility>
			{
				new HeroAbility
				{
					id = metaQuestConfig.SkillCommon,
					level = value
				},
				new HeroAbility
				{
					id = metaQuestConfig.SkillRare,
					level = value2
				}
			};
			break;
		case 5:
			list = new List<HeroAbility>
			{
				new HeroAbility
				{
					id = metaQuestConfig.SkillRare,
					level = value
				},
				new HeroAbility
				{
					id = metaQuestConfig.SkillLegendary,
					level = value2
				}
			};
			break;
		default:
			throw new NotImplementedException();
		}
		BigInteger randomCoinsReward = GetRandomCoinsReward(requirementLevel, metaQuestConfig.Difficulty);
		randomCoinsReward *= (BigInteger)((int)((double)list.Count * 0.25) + 1);
		if (_gameSave.SimpleValues.GetPurchaseState(PurchaseManager.RealGoods.ManagerCommandor))
		{
			randomCoinsReward *= (BigInteger)2;
		}
		(BigInteger, BigInteger) randomScrollsReward = GetRandomScrollsReward(number, requirementLevel, Mathf.Max(value + value2));
		BigInteger item = randomScrollsReward.Item1;
		BigInteger item2 = randomScrollsReward.Item2;
		List<string> randomEquipmentReward = GetRandomEquipmentReward(number);
		return new MetaQuest
		{
			uuid = UUIDUtils.GetUUID(),
			id = metaQuestConfig.Id,
			completeDuration = UnityEngine.Random.Range(_configManager.GetMetaConfig().MinMetaQuestCompleteDuration, _configManager.GetMetaConfig().MaxMetaQuestCompleteDuration),
			heroRequirements = new MetaQuestHeroRequirements
			{
				heroClass = requirementClass,
				level = requirementLevel,
				power = finalHeroPower,
				abilities = list
			},
			coinsReward = randomCoinsReward,
			heroScrollsReward = item,
			skillScrollsReward = item2,
			equipmentReward = randomEquipmentReward,
			convinceHeroes = new List<string>(),
			costIncreased = false
		};
	}

	private MetaQuest GetNextMetaQuestForTutorial()
	{
		List<MetaQuestConfig> availableMetaQuests = GetAvailableMetaQuests();
		availableMetaQuests = availableMetaQuests.Where((MetaQuestConfig x) => x.HeroClass == QuestHeroClass.Knight).ToList();
		MetaQuestConfig metaQuestConfig = availableMetaQuests[UnityEngine.Random.Range(0, availableMetaQuests.Count)];
		QuestHeroClass requirementClass = QuestHeroClass.Knight;
		int requirementLevel = 2;
		int power = GetRequirementPower();
		int level = 1;
		List<HeroAbility> abilities = new List<HeroAbility>
		{
			new HeroAbility
			{
				id = metaQuestConfig.SkillCommon,
				level = level
			}
		};
		BigInteger randomCoinsReward = GetRandomCoinsReward(requirementLevel, metaQuestConfig.Difficulty);
		(BigInteger, BigInteger) randomScrollsReward = GetRandomScrollsReward(1, 1, 1);
		BigInteger item = randomScrollsReward.Item1;
		BigInteger item2 = randomScrollsReward.Item2;
		List<string> randomEquipmentReward = GetRandomEquipmentReward(1);
		return new MetaQuest
		{
			uuid = UUIDUtils.GetUUID(),
			id = metaQuestConfig.Id,
			completeDuration = UnityEngine.Random.Range(_configManager.GetMetaConfig().MinMetaQuestCompleteDuration, _configManager.GetMetaConfig().MaxMetaQuestCompleteDuration),
			heroRequirements = new MetaQuestHeroRequirements
			{
				heroClass = requirementClass,
				level = requirementLevel,
				power = power,
				abilities = abilities
			},
			coinsReward = randomCoinsReward,
			heroScrollsReward = item,
			skillScrollsReward = item2,
			equipmentReward = randomEquipmentReward,
			convinceHeroes = new List<string>(),
			costIncreased = false
		};
		int GetRequirementPower()
		{
			Dictionary<string, GameItemInfo> allItemInfos = _configManager.GetItemsConfig().AllItemInfos;
			HeroEquipmentSlot[] array = new HeroEquipmentSlot[5]
			{
				new HeroEquipmentSlot(GameItemPartId.head),
				new HeroEquipmentSlot(GameItemPartId.body),
				new HeroEquipmentSlot(GameItemPartId.feet),
				new HeroEquipmentSlot(GameItemPartId.left_hand),
				new HeroEquipmentSlot(GameItemPartId.right_hand)
			};
			for (int i = 0; i < array.Length; i++)
			{
				GameItemPartId partId = array[i].partId;
				IEnumerable<KeyValuePair<string, GameItemInfo>> source = allItemInfos.Where((KeyValuePair<string, GameItemInfo> x) => IsHeroClassEquals(x.Value.HeroClass, requirementClass) && x.Value.PartId == partId && x.Value.Level == 3);
				int maxSuitEquipmentItems = source.Select((KeyValuePair<string, GameItemInfo> x) => x.Value.Level).Max();
				string key = source.First((KeyValuePair<string, GameItemInfo> x) => x.Value.Level == maxSuitEquipmentItems).Key;
				array[i].itemUUID = key;
			}
			int basePower = UnityEngine.Random.Range(GetMinBasePower(requirementClass), GetMaxBasePower(requirementClass));
			return _customHeroService.GetFinalHeroPower(array, basePower, requirementLevel);
		}
	}

	private int GetMinBasePower(QuestHeroClass requirementClass)
	{
		HeroesConfig heroesConfig = _configManager.GetHeroesConfig();
		return requirementClass switch
		{
			QuestHeroClass.Knight => heroesConfig.KnightMinBasePower, 
			QuestHeroClass.Ranger => heroesConfig.RangerMinBasePower, 
			QuestHeroClass.Saboteur => heroesConfig.SaboteurMinBasePower, 
			_ => throw new NotImplementedException(), 
		};
	}

	private int GetMaxBasePower(QuestHeroClass requirementClass)
	{
		HeroesConfig heroesConfig = _configManager.GetHeroesConfig();
		return requirementClass switch
		{
			QuestHeroClass.Knight => heroesConfig.KnightMaxBasePower, 
			QuestHeroClass.Ranger => heroesConfig.RangerMaxBasePower, 
			QuestHeroClass.Saboteur => heroesConfig.SaboteurMaxBasePower, 
			_ => throw new NotImplementedException(), 
		};
	}

	private bool IsHeroClassEquals(GameItemHeroClass a, QuestHeroClass b)
	{
		return a switch
		{
			GameItemHeroClass.Any => true, 
			GameItemHeroClass.Knight => b == QuestHeroClass.All || b == QuestHeroClass.Knight, 
			GameItemHeroClass.Ranger => b == QuestHeroClass.All || b == QuestHeroClass.Ranger, 
			GameItemHeroClass.Saboteur => b == QuestHeroClass.All || b == QuestHeroClass.Saboteur, 
			_ => throw new NotImplementedException(), 
		};
	}

	private BigInteger GetRandomCoinsReward(int requirementLevel, int difficulty)
	{
		return requirementLevel * requirementLevel * difficulty * 2000;
	}

	private (BigInteger, BigInteger) GetRandomScrollsReward(int number, int heroLevel, int skillLevel)
	{
		int minInclusive = number switch
		{
			1 => 10, 
			2 => 10, 
			3 => 20, 
			4 => 20, 
			5 => 20, 
			_ => throw new NotImplementedException(), 
		};
		int maxExclusive = number switch
		{
			1 => 20, 
			2 => 20, 
			3 => 30, 
			4 => 30, 
			5 => 30, 
			_ => throw new NotImplementedException(), 
		};
		int minInclusive2 = number switch
		{
			1 => 5, 
			2 => 5, 
			3 => 10, 
			4 => 10, 
			5 => 10, 
			_ => throw new NotImplementedException(), 
		};
		int maxExclusive2 = number switch
		{
			1 => 15, 
			2 => 15, 
			3 => 20, 
			4 => 20, 
			5 => 20, 
			_ => throw new NotImplementedException(), 
		};
		float num = (float)heroLevel * 0.025f + 1f;
		float num2 = (float)skillLevel * 0.025f + 1f;
		BigInteger item = Mathf.RoundToInt((float)UnityEngine.Random.Range(minInclusive, maxExclusive) * num);
		BigInteger item2 = Mathf.RoundToInt((float)UnityEngine.Random.Range(minInclusive2, maxExclusive2) * num2);
		return (item, item2);
	}

	private List<string> GetRandomEquipmentReward(int number)
	{
		List<string> list = new List<string>();
		int num = _tavernLogic.MaxEquipmentLevel();
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		List<string> list2 = new List<string>();
		foreach (GameItemInfo value in itemsConfig.EquipmentItemInfos.Values)
		{
			if (value.Level <= num && value.Rarity == GameItemRarity.Common)
			{
				list2.Add(value.Id);
			}
		}
		_ = 10;
		int num2 = 3;
		int num3 = 1;
		int num4;
		switch (number)
		{
		case 1:
			num4 = 1;
			break;
		case 2:
			num4 = 2;
			break;
		case 3:
		case 4:
		case 5:
			num4 = 3;
			break;
		default:
			throw new NotImplementedException();
		}
		int num5 = num4;
		for (int i = 0; i < num5; i++)
		{
			UnityEngine.Random.Range(0f, 1f);
			if (0 == 0)
			{
				string text = ((list2.Count > 0) ? list2[UnityEngine.Random.Range(0, list2.Count)] : string.Empty);
				string item = text;
				list.Add(item);
				continue;
			}
			throw new NotImplementedException();
		}
		return list;
	}

	private List<MetaQuestConfig> GetAvailableMetaQuests()
	{
		Dictionary<string, MetaQuestConfig> metaQuests = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).TavernMetaQuestsConfig.MetaQuests;
		List<int> availableMetaQuests = _tavernLogic.AvailableMetaQuests();
		return metaQuests.Values.Where((MetaQuestConfig x) => availableMetaQuests.Contains(x.Type)).ToList();
	}

	private DateTime GetCurrentDateTime()
	{
		return DateTime.UtcNow;
	}

	private DateTime GetNextRefreshNewQuestsDateTime()
	{
		return _gameSave.MetaQuests.LastNewMetaQuestsUpdateTime.AddSeconds(_configManager.GetMetaConfig().RefreshMetaQuestsTime);
	}

	private void CheckRefreshNewQuests()
	{
		DateTime currentDateTime = GetCurrentDateTime();
		DateTime nextRefreshNewQuestsDateTime = GetNextRefreshNewQuestsDateTime();
		if (currentDateTime >= nextRefreshNewQuestsDateTime)
		{
			RefreshNewQuests();
		}
	}

	private void CheckInProgressQuestsUpdate()
	{
		if (_cachedInProgressQuestsSeconds == null)
		{
			_cachedInProgressQuestsSeconds = new Dictionary<MetaQuestInProgress, int>();
		}
		bool flag = false;
		List<MetaQuestInProgress> currentInProgressQuests = GetCurrentInProgressQuests();
		if (currentInProgressQuests == null)
		{
			return;
		}
		foreach (MetaQuestInProgress item in currentInProgressQuests)
		{
			int num = (_cachedInProgressQuestsSeconds.ContainsKey(item) ? _cachedInProgressQuestsSeconds[item] : 0);
			DateTime startTime = item.startTime;
			TimeSpan timeSpan = DateTime.UtcNow.AddSeconds(item.quest.completeDuration) - startTime;
			if (timeSpan.Seconds != num)
			{
				_cachedInProgressQuestsSeconds[item] = timeSpan.Seconds;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_signalBus.Fire<SignalAnyInProgressQuestTimeUpdate>();
		}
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

	public Sprite GetThumbnailSprite(string id)
	{
		string image = GetInfo(id).Image;
		return _resourceLoader.GetQuestSprite(image);
	}
}
