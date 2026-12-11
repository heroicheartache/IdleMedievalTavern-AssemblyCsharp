using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TraderExchangePanel : UIPanel
{
	public delegate void OnExchangeRequestDelegate(GameItem[] itemsToTrade);

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button tradeByAdsButton;

	[SerializeField]
	private Button tradeByGemsButton;

	[SerializeField]
	private TextMeshProUGUI tradeByGemsQuantityText;

	[SerializeField]
	private Button tradeButton;

	private SignalBus _signalBus;

	private PurchaseManager _purchaseManager;

	private AdvertisementService _advertisementService;

	private MetaGameHelper _metaGameHelper;

	private AnalyticsService _analyticsService;

	private SteamAchievments _steamAchievments;

	private GameItem[] _itemsToTrade;

	private bool _isFree;

	public OnExchangeRequestDelegate OnExchangeRequest;

	[Inject]
	public void Construct(SignalBus signalBus, PurchaseManager purchaseManager, AdvertisementService advertisementService, MetaGameHelper metaGameHelper, AnalyticsService analyticsService, SteamAchievments steamAchievments)
	{
		_signalBus = signalBus;
		_purchaseManager = purchaseManager;
		_advertisementService = advertisementService;
		_metaGameHelper = metaGameHelper;
		_steamAchievments = steamAchievments;
		_analyticsService = analyticsService;
	}

	private void Start()
	{
		closeButton.onClick.AddListener(OnCloseButtonClick);
		tradeByAdsButton.onClick.AddListener(OnButtonTradeByAdsClick);
		tradeByGemsButton.onClick.AddListener(OnButtonTradeByGemsClick);
		tradeButton.onClick.AddListener(OnButtonTradeClick);
		UpdateTradeByGemsQuantityText();
	}

	public override void Show()
	{
		base.Show();
		tradeByAdsButton.gameObject.SetActive(value: false);
		tradeByGemsButton.gameObject.SetActive(!_isFree);
		tradeButton.gameObject.SetActive(_isFree);
		_signalBus.Fire(new SignalOpenTraderExchangePanel());
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire<SignalCloseTraderExchangePanel>();
	}

	public void SetItemsToTrade(GameItem[] items, bool isFree)
	{
		_itemsToTrade = items;
		_isFree = isFree;
	}

	private void UpdateTradeByGemsQuantityText()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.PaidTrade, ref price);
		tradeByGemsQuantityText.text = price[CurrencyType.Gems].ToString();
	}

	private void OnCloseButtonClick()
	{
		_uiService.PopPanel();
	}

	private void OnButtonTradeByAdsClick()
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnCompleteByAdsSuccess;
		_advertisementService.ShowRewardedVideo(PurchaseManager.AdsGoods.PaidTrade, _uiService);
	}

	private void OnCompleteByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= OnCompleteByAdsSuccess;
		_uiService.PopPanel();
		TradeItems();
	}

	private void OnButtonTradeByGemsClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.PaidTrade, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnCompleteByGemsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.PaidTrade);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnCompleteByGemsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.PaidTrade)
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
		TradeItems();
	}

	private void OnButtonTradeClick()
	{
		_steamAchievments.UpdateAchievment("award_change_equip", 1);
		_uiService.PopPanel();
		TradeItems();
	}

	private void TradeItems()
	{
		_analyticsService.SendExchangeFinishEvent();
		OnExchangeRequest?.Invoke(_itemsToTrade);
	}
}
