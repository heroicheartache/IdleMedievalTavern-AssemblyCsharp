using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class TraderService : ITickable
{
	private const float CheckRefreshCountFreeTradesRepeatTime = 1f;

	private readonly SignalBus _signalBus;

	private readonly MetaGameHelper _metaGameHelper;

	private readonly ConfigManager _configManager;

	private readonly ITavernLogic _tavernLogic;

	private readonly GameSave _gameSave;

	private readonly HeroEquipmentService _heroEquipmentService;

	private readonly CustomHeroService _customHeroService;

	private float _lastCheckRefreshCountFreeTradesTime;

	public TraderService(SignalBus signalBus, MetaGameHelper metaGameHelper, ConfigManager configManager, ITavernLogic tavernLogic, GameSave gameSave, HeroEquipmentService heroEquipmentService, CustomHeroService customHeroService)
	{
		_signalBus = signalBus;
		_metaGameHelper = metaGameHelper;
		_configManager = configManager;
		_tavernLogic = tavernLogic;
		_gameSave = gameSave;
		_heroEquipmentService = heroEquipmentService;
		_customHeroService = customHeroService;
		CheckRefreshList();
	}

	public void Tick()
	{
		if (Time.time - _lastCheckRefreshCountFreeTradesTime >= 1f)
		{
			CheckRefreshList();
			_lastCheckRefreshCountFreeTradesTime = Time.time;
		}
	}

	public int GetCountFreeTrades()
	{
		return _gameSave.Trader.CountFreeTrades;
	}

	public void RefreshCountFreeTrades()
	{
		_gameSave.Trader.CountFreeTrades = _configManager.GetMetaConfig().MaxCountFreeTrades;
		_gameSave.Trader.LastFreeTradesUpdateTime = GetCurrentDateTime();
		_signalBus.Fire(new SignalTraderOnCountFreeTradesRefreshed());
	}

	public TimeSpan GetRefreshCountFreeTradesTimeSpan()
	{
		DateTime currentDateTime = GetCurrentDateTime();
		return GetNextRefreshDateTime() - currentDateTime;
	}

	private DateTime GetCurrentDateTime()
	{
		return DateTime.UtcNow;
	}

	private DateTime GetNextRefreshDateTime()
	{
		return _gameSave.Trader.LastFreeTradesUpdateTime.AddSeconds(_configManager.GetMetaConfig().RefreshFreeTradesTime);
	}

	private async void CheckRefreshList()
	{
		DateTime currentDateTime = GetCurrentDateTime();
		DateTime nextRefreshDateTime = GetNextRefreshDateTime();
		if (currentDateTime >= nextRefreshDateTime)
		{
			await Task.Delay(1000);
			RefreshCountFreeTrades();
		}
	}

	public List<GameItem> GetItemsToTrade(List<GameItem> items, Func<GameItemHeroClass, GameItemPartId, bool> filter)
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		List<CustomHero> list = _customHeroService.GetList();
		List<GameItem> list2 = new List<GameItem>();
		foreach (GameItem item in items)
		{
			if (!CurrencyTypeUtils.IsCurrencyName(item.itemId))
			{
				string itemId = item.itemId;
				GameItemInfo gameItemInfo = itemsConfig.AllItemInfos[itemId];
				if (gameItemInfo.PartId != GameItemPartId.artefact && (filter == null || filter(gameItemInfo.HeroClass, gameItemInfo.PartId)) && !list2.Exists((GameItem x) => x.itemId == item.itemId) && !(_heroEquipmentService.GetCountUnusedEquipment(item.uuid, list) < 2L))
				{
					list2.Add(item);
				}
			}
		}
		return list2;
	}

	public bool CanBeTraded(GameItem item)
	{
		Dictionary<string, GameItemInfo> allItemInfos = _configManager.GetItemsConfig().AllItemInfos;
		Dictionary<string, string> upgradeChains = _configManager.GetItemsConfig().UpgradeChains;
		if (!upgradeChains.ContainsKey(item.itemId) || upgradeChains[item.itemId] == null)
		{
			return false;
		}
		return allItemInfos[upgradeChains[item.itemId]].Level <= _tavernLogic.MaxEquipmentLevel();
	}

	public GameItem GetTradeResultFakeItem(GameItem currentItem)
	{
		_ = _configManager.GetItemsConfig().AllItemInfos;
		Dictionary<string, string> upgradeChains = _configManager.GetItemsConfig().UpgradeChains;
		if (!upgradeChains.ContainsKey(currentItem.itemId) || upgradeChains[currentItem.itemId] == null)
		{
			return null;
		}
		string text = upgradeChains[currentItem.itemId];
		return new GameItemEquipment(text, text, 1);
	}

	public GameItem TradeItem(GameItem[] items)
	{
		Dictionary<string, BigInteger> dictionary = new Dictionary<string, BigInteger>();
		foreach (GameItem gameItem in items)
		{
			if (dictionary.ContainsKey(gameItem.uuid))
			{
				dictionary[gameItem.uuid]++;
			}
			else
			{
				dictionary.Add(gameItem.uuid, 1);
			}
		}
		_metaGameHelper.RemoveItems(dictionary);
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		GameItem gameItem2 = items[0];
		string itemId = itemsConfig.UpgradeChains[gameItem2.itemId];
		GameItemEquipment result = _metaGameHelper.AddEquipmentItem(itemId);
		_gameSave.Trader.CountFreeTrades = Mathf.Max(_gameSave.Trader.CountFreeTrades - 1, 0);
		return result;
	}

	public GameItemEquipment GetNewItem()
	{
		int num = _tavernLogic.MaxEquipmentLevel();
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		List<string> list = new List<string>();
		foreach (GameItemInfo value in itemsConfig.EquipmentItemInfos.Values)
		{
			if (value.Level <= num && value.Rarity == GameItemRarity.Common)
			{
				list.Add(value.Id);
			}
		}
		_ = 10;
		int num2 = 3;
		int num3 = 1;
		UnityEngine.Random.Range(0f, 1f);
		if (0 == 0)
		{
			GameItemEquipment gameItemEquipment = _metaGameHelper.AddEquipmentItem(list[UnityEngine.Random.Range(0, list.Count)]);
			GameItemEquipment gameItemEquipment2 = (GameItemEquipment)gameItemEquipment.Clone();
			gameItemEquipment2.quantity = 1;
			return gameItemEquipment2;
		}
		throw new NotImplementedException();
	}

	public GameItem GetNewArtefact()
	{
		List<int> list = _tavernLogic.AvailableMetaArtefacts();
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		List<string> list2 = new List<string>();
		foreach (GameItemInfo value in itemsConfig.ArtefactItemInfos.Values)
		{
			if (list.Contains(value.Type))
			{
				list2.Add(value.Id);
			}
		}
		GameItem gameItem = (GameItem)_metaGameHelper.AddSimpleItem(list2[UnityEngine.Random.Range(0, list2.Count)], 1).Clone();
		gameItem.quantity = 1;
		return gameItem;
	}
}
