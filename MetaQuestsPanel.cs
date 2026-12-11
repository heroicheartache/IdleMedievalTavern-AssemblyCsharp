using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MetaQuestsPanel : UIPanel
{
	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private Button newQuestsTabButton;

	[SerializeField]
	private Button inProgressQuestsTabButton;

	[SerializeField]
	private TextMeshProUGUI[] inProgressQuestsTabQuantityTexts;

	[SerializeField]
	private GameObject[] inProgressQuestsTabNotDots;

	[SerializeField]
	private GameObject newQuestsTab;

	[SerializeField]
	private GameObject inProgressQuestsTab;

	[SerializeField]
	private MetaQuestsPanelNewItem newQuestItem;

	[SerializeField]
	private MetaQuestsPanelInProgressItem inProgressQuestItemTemplate;

	[SerializeField]
	private Transform inProgressItemsParent;

	[SerializeField]
	private ScrollRect inProgressItemsScrollRect;

	[SerializeField]
	private TextMeshProUGUI energyRewardText;

	private SignalBus _signalBus;

	private LocalizationManager _localizationManager;

	private ConfigManager _configManager;

	private PurchaseManager _purchaseManager;

	private MetaGameHelper _metaGameHelper;

	private MetaQuestsService _metaQuestsService;

	private GameSave _gameSave;

	private AdvertisementService _advertisementService;

	private HeroAbilityService _heroAbilityService;

	private HeroEquipmentService _heroEquipmentService;

	private AnalyticsService _analytics;

	private PopCurrencySpawner _popCurrencySpawner;

	private List<MetaQuestsPanelInProgressItem> _inProgressItems;

	private MetaQuest _questToConvince;

	private CustomHero _questHeroToConvince;

	private MetaQuest _questToIncreaseCost;

	private MetaQuest _questToReject;

	private float _lastTimerUpdateTime;

	[Inject]
	public void Construct(SignalBus signalBus, LocalizationManager localizationManager, ConfigManager configManager, PurchaseManager purchaseManager, MetaGameHelper metaGameHelper, MetaQuestsService metaQuestsService, GameSave gameSave, AdvertisementService advertisementService, HeroAbilityService heroAbilityService, HeroEquipmentService heroEquipmentService, AnalyticsService analytics, PopCurrencySpawner popCurrencySpawner)
	{
		_signalBus = signalBus;
		_localizationManager = localizationManager;
		_configManager = configManager;
		_purchaseManager = purchaseManager;
		_metaGameHelper = metaGameHelper;
		_metaQuestsService = metaQuestsService;
		_gameSave = gameSave;
		_advertisementService = advertisementService;
		_heroAbilityService = heroAbilityService;
		_heroEquipmentService = heroEquipmentService;
		_analytics = analytics;
		_popCurrencySpawner = popCurrencySpawner;
	}

	private void Start()
	{
		energyRewardText.text = "+" + _configManager.GetMetaConfig().TakeQuestEnergyReward.Format();
		inProgressQuestItemTemplate.gameObject.SetActive(value: false);
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		newQuestsTabButton.onClick.AddListener(OnButtonNewQuestsTabClick);
		inProgressQuestsTabButton.onClick.AddListener(OnButtonInProgressQuestsTabClick);
		newQuestItem.OnCurrentHeroAddButtonClick += NewQuestItem_OnCurrentHeroAddButtonClick;
		newQuestItem.OnCurrentHeroLevelButtonClick += NewQuestItem_OnCurrentHeroLevelButtonClick;
		newQuestItem.OnAbilitySlotButtonClick += NewQuestItem_OnAbilitySlotButtonClick;
		newQuestItem.OnEquipmentSlotButtonClick += NewQuestItem_OnEquipmentSlotButtonClick;
		newQuestItem.OnIncreaseCostButtonClick += NewQuestItem_OnIncreaseCostButtonClick;
		newQuestItem.OnIncreaseCostGemsButtonClick += NewQuestItem_OnIncreaseCostGemsButtonClick;
		newQuestItem.OnConvinceButtonClick += NewQuestItem_OnConvinceButtonClick;
		newQuestItem.OnConvinceGemsButtonClick += NewQuestItem_OnConvinceGemsButtonClick;
		newQuestItem.OnTakeQuestButtonClick += NewQuestItem_OnTakeQuestButtonClick;
		newQuestItem.OnRejectQuestButtonClick += NewQuestItem_OnRejectQuestButtonClick;
		_signalBus.Subscribe<ISignalCurrencyChanged>(UpdateInProgressQuestsForceFinishButtons);
		_signalBus.Subscribe<SignalNewMetaQuestsRefresh>(UpdateNewQuestsTabView);
		_signalBus.Subscribe((SignalMetaQuestCostIncreased signal) =>
		{
			newQuestItem.SetData(signal.Quest, newQuestItem.Hero);
			newQuestItem.UpdateView();
		});
		_signalBus.Subscribe((SignalMetaQuestConvinced signal) =>
		{
			newQuestItem.SetData(signal.Quest, newQuestItem.Hero);
			newQuestItem.UpdateButtonsGroup();
		});
		_signalBus.Subscribe((SignalMetaQuestCostIncreased signal) =>
		{
			newQuestItem.SetData(signal.Quest, newQuestItem.Hero);
			newQuestItem.UpdateButtonsGroup();
		});
		_signalBus.Subscribe((SignalHeroUpgraded signal) =>
		{
			if (newQuestItem.Hero != null && newQuestItem.Hero.uuid == signal.Hero.uuid)
			{
				_uiService.HidePanelBypassStack<HeroLevelPanel>();
				newQuestItem.UpdateView();
			}
		});
		_signalBus.Subscribe((SignalHeroEquipmentChanged signal) =>
		{
			if (newQuestItem.Hero != null && newQuestItem.Hero.uuid == signal.Hero.uuid)
			{
				newQuestItem.UpdateView();
			}
		});
		_signalBus.Subscribe((SignalHeroAbilityBought signal) =>
		{
			if (newQuestItem.Hero != null && newQuestItem.Hero.uuid == signal.Hero.uuid)
			{
				newQuestItem.UpdateView();
			}
		});
		_signalBus.Subscribe((SignalHeroAbilityUpgraded signal) =>
		{
			if (newQuestItem.Hero != null && newQuestItem.Hero.uuid == signal.Hero.uuid)
			{
				_uiService.HidePanelBypassStack<SkillInfoPanel>();
				newQuestItem.UpdateView();
			}
		});
		_signalBus.Subscribe<SignalMetaQuestsInProgressChanged>(UpdateInProgressQuestsTabView);
		_signalBus.Subscribe<SignalMetaQuestsInProgressChanged>(UpdateInProgressQuestsTabQuantity);
		_signalBus.Subscribe<SignalMetaQuestsInProgressChanged>(UpdateInProgressQuestsTabNotDot);
		_signalBus.Subscribe<SignalAnyInProgressQuestTimeUpdate>(UpdateInProgressQuestsTabNotDot);
		UpdateInProgressQuestsTabQuantity();
		UpdateInProgressQuestsTabNotDot();
	}

	private void Update()
	{
		if (!(Time.time - _lastTimerUpdateTime >= 1f))
		{
			return;
		}
		if (_inProgressItems != null)
		{
			foreach (MetaQuestsPanelInProgressItem inProgressItem in _inProgressItems)
			{
				inProgressItem.UpdateTimerView(inProgressItem.Quest);
				inProgressItem.UpdateForceFinishButton(inProgressItem.Quest);
				inProgressItem.UpdateResultsButton(inProgressItem.Quest);
			}
		}
		_lastTimerUpdateTime = Time.time;
	}

	public override void Show()
	{
		base.Show();
		SetAndUpdateNewQuestsTab();
		_signalBus.Fire<SignalOpenMetaQuestsPanel>();
		_signalBus.Fire<SignalScrollsCurrenciesShow>();
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire<SignalCloseMetaQuestsPanel>();
		_signalBus.Fire<SignalScrollsCurrenciesHide>();
	}

	private void UpdateInProgressQuestsTabQuantity()
	{
		int count = _metaQuestsService.GetCurrentInProgressQuests().Count;
		TextMeshProUGUI[] array = inProgressQuestsTabQuantityTexts;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = $"({count})";
		}
	}

	private void UpdateInProgressQuestsTabNotDot()
	{
		bool active = false;
		foreach (MetaQuestInProgress currentInProgressQuest in _metaQuestsService.GetCurrentInProgressQuests())
		{
			DateTime startTime = currentInProgressQuest.startTime;
			if ((startTime.AddSeconds(currentInProgressQuest.quest.completeDuration) - DateTime.UtcNow).TotalSeconds <= 0.0)
			{
				active = true;
				break;
			}
		}
		GameObject[] array = inProgressQuestsTabNotDots;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(active);
		}
	}

	private void UpdateInProgressQuestsForceFinishButtons()
	{
		if (_inProgressItems == null)
		{
			return;
		}
		foreach (MetaQuestsPanelInProgressItem inProgressItem in _inProgressItems)
		{
			inProgressItem.UpdateForceFinishButton(inProgressItem.Quest);
		}
	}

	public void SetAndUpdateNewQuestsTab()
	{
		newQuestsTab.SetActive(value: true);
		inProgressQuestsTab.SetActive(value: false);
		UpdateNewQuestsTabView();
	}

	public void SetAndUpdateInProgressQuestsTab()
	{
		newQuestsTab.SetActive(value: false);
		inProgressQuestsTab.SetActive(value: true);
		inProgressItemsScrollRect.verticalNormalizedPosition = 1f;
		UpdateInProgressQuestsTabView();
	}

	public void UpdateNewQuestsTabView()
	{
		MetaQuest metaQuest = _metaQuestsService.GetCurrentNewQuests().FirstOrDefault();
		newQuestItem.gameObject.SetActive(metaQuest != null);
		newQuestItem.SetData(metaQuest, null);
		newQuestItem.UpdateView();
	}

	private void NewQuestItem_OnCurrentHeroAddButtonClick()
	{
		_uiService.GetPanel<HeroTeamPanel>().SetSelectForQuest(newQuestItem.Quest, (CustomHero hero) =>
		{
			newQuestItem.SetData(newQuestItem.Quest, hero);
			newQuestItem.UpdateView();
			_uiService.PopPanel();
		});
		_uiService.PushPanel<HeroTeamPanel>();
	}

	private void NewQuestItem_OnCurrentHeroLevelButtonClick()
	{
		int num = newQuestItem.Quest.heroRequirements.level - newQuestItem.Hero.characteristics.level;
		if (num <= 0)
		{
			num = 1;
		}
		_uiService.GetPanel<HeroLevelPanel>().SetData(newQuestItem.Hero, num);
		_uiService.PushPanel<HeroLevelPanel>();
	}

	private void NewQuestItem_OnAbilitySlotButtonClick(string requirementId, int requirementLevel)
	{
		List<HeroAbilityInfo> allInfo = _heroAbilityService.GetAllInfo(newQuestItem.Hero.characteristics.heroClass, anyClassInclude: false);
		int num = allInfo.FindIndex((HeroAbilityInfo x) => x.Id == requirementId);
		HeroAbilitySlot heroAbilitySlot = newQuestItem.Hero.characteristics.abilitySlots[num];
		HeroAbility ability = heroAbilitySlot.ability ?? _heroAbilityService.GetNewHeroAbility(allInfo[num].Id);
		int num2 = heroAbilitySlot.ability?.level ?? 0;
		int num3 = requirementLevel - num2;
		if (num3 <= 0)
		{
			num3 = 1;
		}
		_uiService.GetPanel<SkillInfoPanel>().SetData(newQuestItem.Hero, heroAbilitySlot, ability, num3, justForInfo: false);
		_uiService.PushPanel<SkillInfoPanel>();
	}

	private void NewQuestItem_OnEquipmentSlotButtonClick(GameItemPartId slotPartId)
	{
		HeroEquipmentSlot slot = newQuestItem.Hero.characteristics.equipmentSlots.First((HeroEquipmentSlot x) => x.partId == slotPartId);
		if (string.IsNullOrEmpty(slot.itemUUID))
		{
			_uiService.GetPanel<ChangeEquipmentStorePanel>().Init(newQuestItem.Hero, slot);
			_uiService.PushPanel<ChangeEquipmentStorePanel>();
			return;
		}
		GameItemEquipment rightItem = (GameItemEquipment)_metaGameHelper.GetItems()[slot.itemUUID];
		EquipmentInfoPanel panel = _uiService.GetPanel<EquipmentInfoPanel>();
		panel.OnPutOnButtonClick = (GameItemEquipment newItem) =>
		{
			int slotIndex = MiscExtensions.IndexOf(newQuestItem.Hero.characteristics.equipmentSlots, slot);
			_heroEquipmentService.ChangeEquipment(newQuestItem.Hero, slotIndex, newItem);
			_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
		};
		panel.OnTakeOffButtonClick = () =>
		{
			int slotIndex = MiscExtensions.IndexOf(newQuestItem.Hero.characteristics.equipmentSlots, slot);
			_heroEquipmentService.RemoveEquipment(newQuestItem.Hero, slotIndex);
			_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
		};
		panel.OnChangeButtonClick = (GameItemEquipment newItem) =>
		{
			_uiService.GetPanel<ChangeEquipmentStorePanel>().Init(newQuestItem.Hero, slot);
			_uiService.PushPanel<ChangeEquipmentStorePanel>();
			_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
		};
		panel.Init(null, rightItem, putOnButtonEnabled: false, takeOffButtonEnabled: true, addButtonEnabled: false, removeButtonEnabled: false, changeButtonEnabled: true, getButtonEnabled: false, closePanelButtonEnabled: true);
		_uiService.PushPanel<EquipmentInfoPanel>();
	}

	private void NewQuestItem_OnIncreaseCostGemsButtonClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.MetaQuestRewardX2, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnIncreaseCostByGemsFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.MetaQuestRewardX2);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnIncreaseCostByGemsFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.MetaQuestRewardX2)
		{
			return;
		}
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnIncreaseCostByGemsFinished;
		await Task.Delay(500);
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_metaQuestsService.IncreaseCostQuest(newQuestItem.Quest);
		}
	}

	private void NewQuestItem_OnIncreaseCostButtonClick()
	{
		if (_metaGameHelper.GetEnergy() >= _configManager.GetMetaConfig().IncreaseCostEnergyCost)
		{
			_metaGameHelper.RemoveEnergy(_configManager.GetMetaConfig().IncreaseCostEnergyCost);
			_metaQuestsService.IncreaseCostQuest(newQuestItem.Quest);
		}
	}

	private void IncreaseCostByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= IncreaseCostByAdsSuccess;
		if (isSuccess)
		{
			_metaQuestsService.IncreaseCostQuest(_questToIncreaseCost);
		}
	}

	private void NewQuestItem_OnConvinceGemsButtonClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.MetaQuestConvince, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnConvinceCostByGemsFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.MetaQuestConvince);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnConvinceCostByGemsFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.MetaQuestConvince)
		{
			return;
		}
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnConvinceCostByGemsFinished;
		await Task.Delay(500);
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_metaQuestsService.ConvinceQuest(newQuestItem.Quest, newQuestItem.Hero);
		}
	}

	private void NewQuestItem_OnConvinceButtonClick()
	{
		if (_metaGameHelper.GetEnergy() >= _configManager.GetMetaConfig().ConvinceEnergyCost)
		{
			_metaGameHelper.RemoveEnergy(_configManager.GetMetaConfig().ConvinceEnergyCost);
			_metaQuestsService.ConvinceQuest(newQuestItem.Quest, newQuestItem.Hero);
			return;
		}
		_purchaseManager.OnPurchasingAdsGoodsFinished += ConvinceByAdsSuccess;
		_questToConvince = newQuestItem.Quest;
		_questHeroToConvince = newQuestItem.Hero;
		_advertisementService.ShowRewardedVideo(PurchaseManager.AdsGoods.MetaQuestConvince, _uiService);
	}

	private void ConvinceByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= ConvinceByAdsSuccess;
		if (isSuccess)
		{
			_metaQuestsService.ConvinceQuest(_questToConvince, _questHeroToConvince);
		}
	}

	private void NewQuestItem_OnTakeQuestButtonClick()
	{
		_metaQuestsService.TakeQuest(newQuestItem.Quest, newQuestItem.Hero);
		SetAndUpdateInProgressQuestsTab();
		_metaGameHelper.AddEnergy(_configManager.GetMetaConfig().TakeQuestEnergyReward);
		_popCurrencySpawner.CreateEffect(CurrencyType.Energy);
		_analytics.SendQuestStatusEvent("complete", "meta", _gameSave.Currencies.Rating.ToString());
	}

	private void NewQuestItem_OnRejectQuestButtonClick(bool ads)
	{
		if (ads)
		{
			_purchaseManager.OnPurchasingAdsGoodsFinished += RejectByAdsSuccess;
			_questToReject = newQuestItem.Quest;
			_advertisementService.ShowRewardedVideo(PurchaseManager.AdsGoods.MetaQuestReject, _uiService);
		}
		else
		{
			_metaQuestsService.RejectQuest(newQuestItem.Quest, resetCounter: false);
			SetAndUpdateNewQuestsTab();
		}
		_analytics.SendQuestStatusEvent("rejected", "meta", _gameSave.Currencies.Rating.ToString());
	}

	private void RejectByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= RejectByAdsSuccess;
		if (isSuccess)
		{
			_metaQuestsService.RejectQuest(_questToReject, resetCounter: true);
			SetAndUpdateNewQuestsTab();
		}
	}

	public void UpdateInProgressQuestsTabView()
	{
		if (_inProgressItems != null)
		{
			foreach (MetaQuestsPanelInProgressItem inProgressItem in _inProgressItems)
			{
				UnityEngine.Object.Destroy(inProgressItem.gameObject);
			}
			_inProgressItems = null;
		}
		_inProgressItems = new List<MetaQuestsPanelInProgressItem>();
		List<MetaQuestInProgress> currentInProgressQuests = _metaQuestsService.GetCurrentInProgressQuests();
		if (currentInProgressQuests == null)
		{
			return;
		}
		foreach (MetaQuestInProgress item in currentInProgressQuests)
		{
			MetaQuestsPanelInProgressItem metaQuestsPanelInProgressItem = UnityEngine.Object.Instantiate(inProgressQuestItemTemplate, inProgressItemsParent);
			metaQuestsPanelInProgressItem.SetMetaQuestService(_metaQuestsService);
			metaQuestsPanelInProgressItem.SetLocalizationManager(_localizationManager);
			metaQuestsPanelInProgressItem.SetQuest(item);
			metaQuestsPanelInProgressItem.UpdateView();
			metaQuestsPanelInProgressItem.OnForceFinishButtonClick += InProgressQuestItem_OnForceFinishButtonClick;
			metaQuestsPanelInProgressItem.OnResultsButtonClick += InProgressQuestItem_OnResultsButtonClick;
			metaQuestsPanelInProgressItem.gameObject.SetActive(value: true);
			_inProgressItems.Add(metaQuestsPanelInProgressItem);
		}
	}

	private void InProgressQuestItem_OnForceFinishButtonClick(MetaQuestsPanelInProgressItem item)
	{
		if (_gameSave.Tutorial.TutorialStage == 6)
		{
			List<MetaQuestInProgress> currentInProgressMetaQuests = _gameSave.MetaQuests.CurrentInProgressMetaQuests;
			currentInProgressMetaQuests.First((MetaQuestInProgress x) => x.uuid == item.Quest.uuid).startTime = DateTime.UtcNow.AddDays(-30.0);
			_gameSave.MetaQuests.CurrentInProgressMetaQuests = currentInProgressMetaQuests;
			_uiService.GetPanel<MetaQuestsPanel>().UpdateInProgressQuestsTabView();
			_signalBus.Fire<SignalMetaQuestForcedToComplete>();
		}
		else
		{
			_uiService.GetPanel<MetaQuestForceCompletePanel>().SetQuest(item.Quest);
			_uiService.PushPanel<MetaQuestForceCompletePanel>();
		}
	}

	private void InProgressQuestItem_OnResultsButtonClick(MetaQuestsPanelInProgressItem item)
	{
		if (item.Quest.success)
		{
			MetaQuestResultPanel panel = _uiService.GetPanel<MetaQuestResultPanel>();
			panel.SetClaimButtonActive(active: true);
			panel.SetQuest(item.Quest, forceSuccess: false);
			_uiService.PushPanel<MetaQuestResultPanel>();
		}
		else
		{
			_uiService.GetPanel<MetaQuestFailPanel>().SetQuest(item.Quest);
			_uiService.PushPanel<MetaQuestFailPanel>();
		}
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}

	private void OnButtonNewQuestsTabClick()
	{
		SetAndUpdateNewQuestsTab();
	}

	private void OnButtonInProgressQuestsTabClick()
	{
		SetAndUpdateInProgressQuestsTab();
	}
}
