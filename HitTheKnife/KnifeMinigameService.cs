using System;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

namespace HitTheKnife;

public class KnifeMinigameService : ITickable
{
	private GameSave gameSave;

	private SignalBus signalBus;

	private MetaGameHelper metaGameHelper;

	private ConfigManager configManager;

	private AnalyticsService analyticsService;

	private List<int> claimedLevels = new List<int>();

	private const int maxEquipmentLevel = 1;

	private bool isReset;

	[Inject]
	public void Construct(GameSave _gameSave, SignalBus _signalBus, MetaGameHelper _metaGameHelper, ConfigManager _configManager, AnalyticsService _analyticsService)
	{
		gameSave = _gameSave;
		signalBus = _signalBus;
		metaGameHelper = _metaGameHelper;
		configManager = _configManager;
		analyticsService = _analyticsService;
	}

	public void Tick()
	{
		if (gameSave.SavesLoaded)
		{
			CheckReloadTime();
		}
	}

	public void ClaimRewards(int level, out List<(CurrencyType, BigInteger)> currecies, out List<string> items)
	{
		GameItemRarity gameItemRarity = GameItemRarity.Common;
		currecies = null;
		items = null;
		if (level == 1 || level == 5 || level == 10)
		{
			switch (level)
			{
			case 1:
				gameItemRarity = GameItemRarity.Legendary;
				break;
			case 5:
				gameItemRarity = GameItemRarity.Rare;
				break;
			case 10:
				gameItemRarity = GameItemRarity.Common;
				break;
			}
			items = GetRandomEquipmentReward(gameItemRarity);
			int index = UnityEngine.Random.Range(0, items.Count);
			string text = items[index];
			items.Clear();
			items.Add(text);
			metaGameHelper.AddEquipmentItem(text);
		}
		else
		{
			currecies = new List<(CurrencyType, BigInteger)>
			{
				(CurrencyType.HeroScrolls, UnityEngine.Random.Range(5, 11) + (15 - level)),
				(CurrencyType.SkillScrolls, UnityEngine.Random.Range(5, 11) + UnityEngine.Random.Range(5, 11) + (15 - level))
			};
			int index2 = UnityEngine.Random.Range(0, 2);
			currecies.RemoveAt(index2);
		}
		switch (level)
		{
		case 2:
		case 3:
		case 4:
			metaGameHelper.AddCurrencies(currecies);
			break;
		case 6:
		case 7:
		case 8:
		case 9:
			metaGameHelper.AddCurrencies(currecies);
			break;
		case 11:
		case 12:
		case 13:
		case 14:
			metaGameHelper.AddCurrencies(currecies);
			break;
		}
		claimedLevels = gameSave.Minigame.ClaimedLevels;
		claimedLevels.Add(level);
		gameSave.Minigame.ClaimedLevels = claimedLevels;
		int tavernNumber = gameSave.SimpleValues.TavernNumber;
		GetEventNumber();
		gameSave.Currencies.GetOtherTavernRating(tavernNumber);
	}

	public TimeSpan GetRefreshTimeSpan()
	{
		DateTime now = DateTime.Now;
		DateTime lastTimeReloadGame = gameSave.Minigame.LastTimeReloadGame;
		return new DateTime(lastTimeReloadGame.Year, lastTimeReloadGame.Month, lastTimeReloadGame.Day).AddDays(1.0) - now;
	}

	public int GetCountReloadsSinceLastRefresh()
	{
		DateTime lastTimeReloadGame = gameSave.Minigame.LastTimeReloadGame;
		DateTime dateTime = new DateTime(lastTimeReloadGame.Year, lastTimeReloadGame.Month, lastTimeReloadGame.Day).AddDays(1.0);
		return (int)(DateTime.Now - dateTime).TotalDays;
	}

	public string GetTimeToReload()
	{
		TimeSpan refreshTimeSpan = GetRefreshTimeSpan();
		return $"{(int)refreshTimeSpan.TotalHours:00}:{refreshTimeSpan.Minutes:00}:{refreshTimeSpan.Seconds:00}";
	}

	public void ResetMinigame()
	{
		isReset = true;
	}

	private List<string> GetRandomEquipmentReward(GameItemRarity gameItemRarity)
	{
		List<string> list = new List<string>();
		ItemsConfig itemsConfig = configManager.GetItemsConfig();
		int maxTavernNumber = gameSave.SimpleValues.MaxTavernNumber;
		int num = 0;
		switch ((maxTavernNumber < 1) ? 1 : maxTavernNumber)
		{
		case 1:
			num = 7;
			break;
		case 2:
			num = 13;
			break;
		case 3:
			num = 18;
			break;
		case 4:
			num = 26;
			break;
		case 5:
			num = 36;
			break;
		case 6:
			num = 50;
			break;
		case 7:
			num = 70;
			break;
		case 8:
			num = 90;
			break;
		case 9:
			num = 120;
			break;
		case 10:
			num = 150;
			break;
		case 11:
			num = 180;
			break;
		case 12:
			num = 210;
			break;
		case 13:
			num = 240;
			break;
		case 14:
			num = 270;
			break;
		case 15:
			num = 300;
			break;
		case 16:
			num = 330;
			break;
		case 17:
			num = 360;
			break;
		}
		foreach (GameItemInfo value in itemsConfig.EquipmentItemInfos.Values)
		{
			if (value.Level == num && value.Rarity == gameItemRarity)
			{
				list.Add(value.Id);
			}
		}
		return list;
	}

	private void CheckReloadTime()
	{
		if (GetRefreshTimeSpan() <= TimeSpan.Zero || isReset)
		{
			int countReloadsSinceLastRefresh = GetCountReloadsSinceLastRefresh();
			gameSave.Minigame.ReloadCounter += countReloadsSinceLastRefresh;
			gameSave.Minigame.LastTimeReloadGame = DateTime.Now;
			gameSave.Minigame.CompletedLevels = 0;
			gameSave.Minigame.ClaimedLevels = new List<int>();
			gameSave.Minigame.LastCurrentLevel = 0;
			gameSave.Minigame.LastLevelCompleted = false;
			signalBus.Fire<OnKnifeMinigameReloaded>();
			isReset = false;
		}
	}

	public int GetEventNumber()
	{
		return gameSave.Minigame.ReloadCounter + 1;
	}
}
