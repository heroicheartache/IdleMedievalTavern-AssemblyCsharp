using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class DailyGoalsPanel : UIPanel
{
	[SerializeField]
	private DailyGoalsItem[] items;

	[SerializeField]
	private Button _takeRewardButton;

	[SerializeField]
	private TextMeshProUGUI _refreshTimeLable;

	private ResourceLoader _resourceLoader;

	private PurchaseManager _purchaseManager;

	private SignalBus _signalBus;

	private CameraInput _cameraInput;

	private LocalizationManager _localizationManager;

	private ConfigManager _configManager;

	private DailyTaskService _dailyTaskService;

	private MetaGameHelper _metaGameHelper;

	private GameSave _gameSave;

	private bool _isInteractableButton = true;

	private const string refreshTextKey = "daily_goals_refresh_in";

	[Inject]
	public void Construct(LocalizationManager localizationManager, UIService uiService, SignalBus signalBus, CameraInput cameraInput, ResourceLoader resourceLoader, ConfigManager configManager, GameSave gameSave, DailyTaskService dailyTaskService, PurchaseManager purchaseManager, MetaGameHelper metaGameHelper)
	{
		_localizationManager = localizationManager;
		_dailyTaskService = dailyTaskService;
		_resourceLoader = resourceLoader;
		_configManager = configManager;
		_cameraInput = cameraInput;
		_uiService = uiService;
		_signalBus = signalBus;
		_gameSave = gameSave;
		_purchaseManager = purchaseManager;
		_metaGameHelper = metaGameHelper;
		_takeRewardButton.onClick.AddListener(TakeRewardClick);
	}

	public override void Show()
	{
		base.Show();
		_isInteractableButton = true;
		if (_gameSave.DailyTask.ActiveTasks.Count == 0)
		{
			_dailyTaskService.ChangeRandomTasks(items.Length);
		}
		for (int i = 0; i < items.Length; i++)
		{
			items[i].Init(i);
			if (items[i].GetComplitedPanel() && _isInteractableButton)
			{
				_takeRewardButton.interactable = !_gameSave.DailyTask.IsTakeReward;
				continue;
			}
			_takeRewardButton.interactable = false;
			_isInteractableButton = false;
		}
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonCloseClick();
	}

	public void OnButtonCloseClick()
	{
		_uiService.PopPanel();
	}

	public void OnButtonClaimClick()
	{
		_uiService.PopPanel();
	}

	private void Update()
	{
		_refreshTimeLable.text = string.Format(_localizationManager.GetText("daily_goals_refresh_in"), _dailyTaskService.GetTimeToReload());
	}

	private void TakeRewardClick()
	{
		DailyQuestResultPanel panel = _uiService.GetPanel<DailyQuestResultPanel>();
		panel.SetClaimButtonActive(active: true);
		List<GameItem> list = new List<GameItem>();
		GameItem gameItem = _metaGameHelper.AddEquipmentItem(GetRandomEquipmentReward()[UnityEngine.Random.Range(0, GetRandomEquipmentReward().Count)]);
		list.Add((GameItem)gameItem.Clone());
		panel.SetReward(list, CurrencyType.Gems, 20);
		_uiService.PushPanel<DailyQuestResultPanel>();
	}

	private List<string> GetRandomEquipmentReward()
	{
		GameItemRarity gameItemRarity = (GameItemRarity)Enum.GetValues(typeof(GameItemRarity)).GetValue(new System.Random().Next(Enum.GetValues(typeof(GameItemRarity)).Length));
		List<string> list = new List<string>();
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		int maxTavernNumber = _gameSave.SimpleValues.MaxTavernNumber;
		int num = 0;
		switch (maxTavernNumber)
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
}
