using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MetaQuestForceCompletePanel : UIPanel
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button completeByAdsButton;

	[SerializeField]
	private Button completeByGemsButton;

	[SerializeField]
	private TextMeshProUGUI completeByGemsQuantityText;

	private SignalBus _signalBus;

	private MetaQuestsService _metaQuestsService;

	private GameSave _gameSave;

	private PurchaseManager _purchaseManager;

	private AdvertisementService _advertisementService;

	private MetaGameHelper _metaGameHelper;

	private MetaQuestInProgress _quest;

	[Inject]
	public void Construct(SignalBus signalBus, MetaQuestsService metaQuestsService, GameSave gameSave, PurchaseManager purchaseManager, AdvertisementService advertisementService, MetaGameHelper metaGameHelper)
	{
		_signalBus = signalBus;
		_metaQuestsService = metaQuestsService;
		_gameSave = gameSave;
		_purchaseManager = purchaseManager;
		_advertisementService = advertisementService;
		_metaGameHelper = metaGameHelper;
	}

	private void Start()
	{
		closeButton.onClick.AddListener(OnCloseButtonClick);
		completeByAdsButton.onClick.AddListener(OnButtonCompleteByAdsClick);
		completeByGemsButton.onClick.AddListener(OnButtonCompleteByGemsClick);
		UpdateCompleteByGemsQuantityText();
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalOpenMetaQuestForceCompletePanel>();
	}

	public void SetQuest(MetaQuestInProgress quest)
	{
		_quest = quest;
	}

	private void UpdateCompleteByGemsQuantityText()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.ForceCompleteQuest, ref price);
		completeByGemsQuantityText.text = price[CurrencyType.Gems].ToString();
	}

	private void OnCloseButtonClick()
	{
		_uiService.PopPanel();
	}

	private void OnButtonCompleteByAdsClick()
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnCompleteByAdsSuccess;
		_advertisementService.ShowRewardedVideo(PurchaseManager.AdsGoods.ForceCompleteQuest, _uiService);
	}

	private void OnCompleteByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= OnCompleteByAdsSuccess;
		_uiService.PopPanel();
		ForceCompleteQuest();
	}

	private void OnButtonCompleteByGemsClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.ForceCompleteQuest, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnCompleteByGemsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.ForceCompleteQuest);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnCompleteByGemsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.ForceCompleteQuest)
		{
			return;
		}
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnCompleteByGemsPurchaseFinished;
		await Task.Delay(500);
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
		}
		_uiService.PopPanel();
		ForceCompleteQuest();
	}

	private void ForceCompleteQuest()
	{
		List<MetaQuestInProgress> currentInProgressMetaQuests = _gameSave.MetaQuests.CurrentInProgressMetaQuests;
		currentInProgressMetaQuests.First((MetaQuestInProgress x) => x.uuid == _quest.uuid).startTime = DateTime.UtcNow.AddDays(-30.0);
		_gameSave.MetaQuests.CurrentInProgressMetaQuests = currentInProgressMetaQuests;
		_uiService.GetPanel<MetaQuestsPanel>().UpdateInProgressQuestsTabView();
		_signalBus.Fire<SignalMetaQuestForcedToComplete>();
	}
}
