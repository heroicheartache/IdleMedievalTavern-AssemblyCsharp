using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class CheatService : MonoBehaviour
{
	private ConfigManager _configManager;

	private MetaGameHelper _metaGameHelper;

	private GameTimeService _gameTimeService;

	private CustomerSpawner _customerSpawner;

	private ITavernLogic _tavernLogic;

	private AdvertisementService _advertisementService;

	private bool _isTurnSpeedMode;

	[Inject]
	public void Construct(ConfigManager configManager, MetaGameHelper metaGameHelper, GameTimeService gameTimeService, CustomerSpawner customerSpawner, ITavernLogic tavernLogic, AdvertisementService advertisementService)
	{
		_configManager = configManager;
		_metaGameHelper = metaGameHelper;
		_gameTimeService = gameTimeService;
		_customerSpawner = customerSpawner;
		_tavernLogic = tavernLogic;
		_advertisementService = advertisementService;
	}

	public void AddCoins()
	{
		_metaGameHelper.AddCoins(1000000);
	}

	public void AddCoins2()
	{
		_metaGameHelper.AddCoins(1000000000);
	}

	public void AddRating()
	{
		_metaGameHelper.AddRating(100);
	}

	public void AddEnergy()
	{
		_metaGameHelper.AddEnergy(100);
	}

	public void AddGems()
	{
		_metaGameHelper.AddGems(100);
	}

	public void AddGuests()
	{
		_customerSpawner.Spawn(3);
	}

	public void AddArtefacts()
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		Dictionary<string, BigInteger> dictionary = new Dictionary<string, BigInteger>();
		Dictionary<string, GameItemInfo> artefactItemInfos = itemsConfig.ArtefactItemInfos;
		foreach (string key in artefactItemInfos.Keys)
		{
			if (_tavernLogic.AvailableMetaArtefacts().Contains(artefactItemInfos[key].Type))
			{
				dictionary.Add(key, 1);
			}
		}
		_metaGameHelper.AddSimpleItems(dictionary);
	}

	public void AddEquipment()
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		List<string> list = new List<string>();
		Dictionary<string, GameItemInfo> equipmentItemInfos = itemsConfig.EquipmentItemInfos;
		foreach (string key in equipmentItemInfos.Keys)
		{
			if (equipmentItemInfos[key].Level <= _tavernLogic.MaxEquipmentLevel())
			{
				list.Add(key);
			}
		}
		_metaGameHelper.AddEquipmentItems(list);
	}

	public void AddScrolls()
	{
		_metaGameHelper.AddHeroScrolls(100);
		_metaGameHelper.AddSkillScrolls(100);
	}

	public void TurnSpeedMode()
	{
		_isTurnSpeedMode = !_isTurnSpeedMode;
		_gameTimeService.SetMasterDeltaTimeFactor(_isTurnSpeedMode ? 10f : 1f);
	}

	public void TurnShowingAdsMode()
	{
		_advertisementService.IsForceShowingAds = !_advertisementService.IsForceShowingAds;
	}

	private void AddEquipmentForBlacksmith()
	{
		List<string> itemIDs = new List<string> { "ranger_head_1_1" };
		_metaGameHelper.AddEquipmentItems(itemIDs);
	}
}
