using System;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class TavernsMapPanel : UIPanel
{
	[SerializeField]
	private TavernsMapItem[] items;

	private GameSave _gameSave;

	private TavernSwitchService _tavernSwitchService;

	private AnalyticsService _analytics;

	[Inject]
	public void Construct(GameSave gameSave, TavernSwitchService tavernSwitchService, AnalyticsService analytics)
	{
		_gameSave = gameSave;
		_tavernSwitchService = tavernSwitchService;
		_analytics = analytics;
	}

	private void Start()
	{
		for (int i = 0; i < items.Length; i++)
		{
			items[i].OnButtonClick += OnButtonGoClick;
		}
	}

	public override void Show()
	{
		base.Show();
		UpdateItems();
	}

	private void UpdateItems()
	{
		int tavernNumber = _gameSave.SimpleValues.TavernNumber;
		int maxTavernNumber = _gameSave.SimpleValues.MaxTavernNumber;
		for (int i = 0; i < items.Length; i++)
		{
			int num = i + 1;
			if (num > maxTavernNumber)
			{
				items[i].Init(num, isActive: false, isUserHere: false, 0, 0, isAnyQuestCompleted: false);
				continue;
			}
			if (_gameSave.SimpleValues.GetIsNewTavern(num))
			{
				_gameSave.SimpleValues.SetIsNewTavern(num, value: false);
			}
			BigInteger otherTavernCoins = _gameSave.Currencies.GetOtherTavernCoins(num);
			List<MetaQuestInProgress> otherTavernCurrentInProgressMetaQuests = _gameSave.MetaQuests.GetOtherTavernCurrentInProgressMetaQuests(num);
			if (otherTavernCurrentInProgressMetaQuests == null)
			{
				items[i].Init(num, isActive: true, num == tavernNumber, otherTavernCoins, 0, isAnyQuestCompleted: false);
				continue;
			}
			int count = otherTavernCurrentInProgressMetaQuests.Count;
			bool isAnyQuestCompleted = false;
			foreach (MetaQuestInProgress item in otherTavernCurrentInProgressMetaQuests)
			{
				DateTime startTime = item.startTime;
				if ((startTime.AddSeconds(item.quest.completeDuration) - DateTime.UtcNow).TotalSeconds <= 0.0)
				{
					isAnyQuestCompleted = true;
					break;
				}
			}
			items[i].Init(num, isActive: true, num == tavernNumber, otherTavernCoins, count, isAnyQuestCompleted);
		}
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}

	private void OnButtonGoClick(int tavernNumber)
	{
		_tavernSwitchService.SwitchTavern(tavernNumber);
		if (_gameSave.SimpleValues.MaxTavernNumberEvent < tavernNumber - 1)
		{
			_analytics.SendOpenTavernEvent(tavernNumber - 1);
			_gameSave.SimpleValues.MaxTavernNumberEvent = tavernNumber - 1;
		}
	}
}
