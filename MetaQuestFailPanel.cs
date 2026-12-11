using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MetaQuestFailPanel : UIPanel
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

	private PurchaseManager _purchaseManager;

	private AdvertisementService _advertisementService;

	private MetaGameHelper _metaGameHelper;

	private MetaQuestInProgress _quest;

	[Inject]
	public void Construct(SignalBus signalBus, MetaQuestsService metaQuestsService, PurchaseManager purchaseManager, AdvertisementService advertisementService, MetaGameHelper metaGameHelper)
	{
		_signalBus = signalBus;
		_metaQuestsService = metaQuestsService;
		_purchaseManager = purchaseManager;
		_advertisementService = advertisementService;
		_metaGameHelper = metaGameHelper;
	}

	private void Start()
	{
		closeButton.onClick.AddListener(OnCloseButtonClick);
		completeByAdsButton.onClick.AddListener(OnButtonCompleteByAdsClick);
		completeByGemsButton.onClick.AddListener(OnButtonCompleteByGemsClick);
		_signalBus.Subscribe<ISignalGemsChanged>(SignalGemsChanged);
		UpdateCompleteByGemsQuantityText();
	}

	public override void Show()
	{
		base.Show();
		SignalGemsChanged();
	}

	private void SignalGemsChanged()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.CompleteFailQuest, ref price);
		bool interactable = _metaGameHelper.IsEnoughCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
		completeByGemsButton.interactable = interactable;
	}

	public void SetQuest(MetaQuestInProgress quest)
	{
		_quest = quest;
	}

	private void UpdateCompleteByGemsQuantityText()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.CompleteFailQuest, ref price);
		completeByGemsQuantityText.text = price[CurrencyType.Gems].ToString();
	}

	private void OnCloseButtonClick()
	{
		_uiService.PopPanel();
		_metaQuestsService.ClaimQuest(_quest, forceSuccess: false);
	}

	private void OnButtonCompleteByAdsClick()
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnCompleteByAdsSuccess;
		_advertisementService.ShowRewardedVideo(PurchaseManager.AdsGoods.CompleteFailQuest, _uiService);
	}

	private void OnCompleteByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= OnCompleteByAdsSuccess;
		_uiService.PopPanel();
		MetaQuestResultPanel panel = _uiService.GetPanel<MetaQuestResultPanel>();
		panel.SetClaimButtonActive(active: true);
		panel.SetQuest(_quest, forceSuccess: true);
		_uiService.PushPanel<MetaQuestResultPanel>();
	}

	private void OnButtonCompleteByGemsClick()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingVirtualGoodsFinished += OnCompleteByGemsPurchaseFinished;
		_purchaseManager.Purchase(PurchaseManager.VirtualGoods.CompleteFailQuest);
	}

	private async void OnCompleteByGemsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.CompleteFailQuest)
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
			_uiService.PopPanel();
			MetaQuestResultPanel panel = _uiService.GetPanel<MetaQuestResultPanel>();
			panel.SetClaimButtonActive(active: true);
			panel.SetQuest(_quest, forceSuccess: true);
			_uiService.PushPanel<MetaQuestResultPanel>();
		}
		else
		{
			_uiService.PopPanel();
		}
	}
}
