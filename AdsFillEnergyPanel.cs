using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Zenject;

public class AdsFillEnergyPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI valueText;

	[SerializeField]
	private TextMeshProUGUI gemsCostText;

	private MetaGameHelper _metaGameHelper;

	private AdvertisementService _advertisement;

	private PurchaseManager _purchase;

	private PopCurrencySpawner _popCurrencySpawner;

	private PopItemSpawner _popItemSpawner;

	private PurchaseManager _purchaseManager;

	private DailyTaskService _dailyTaskService;

	[Inject]
	public void Construct(MetaGameHelper metaGameHelper, AdvertisementService advertisement, PurchaseManager purchase, PopCurrencySpawner popCurrencySpawner, PopItemSpawner popItemSpawner, PurchaseManager purchaseManager, DailyTaskService dailyTaskService)
	{
		_metaGameHelper = metaGameHelper;
		_advertisement = advertisement;
		_purchase = purchase;
		_popCurrencySpawner = popCurrencySpawner;
		_popItemSpawner = popItemSpawner;
		_purchaseManager = purchaseManager;
		_dailyTaskService = dailyTaskService;
	}

	public override void Show()
	{
		base.Show();
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.FillEnergy, ref price);
		gemsCostText.text = price[CurrencyType.Gems].Format();
		valueText.text = 50.ToString();
	}

	public override void OnButtonCloseClicked()
	{
		OnCloseClick();
	}

	public void OnCloseClick()
	{
		_uiService.PopPanel();
	}

	public void OnFillEnergyClick()
	{
		_purchase.OnPurchasingAdsGoodsFinished += OnPurchasingAdsGoodsFinished;
		_advertisement.ShowRewardedVideo(PurchaseManager.AdsGoods.FillEnergy, _uiService);
	}

	private void OnPurchasingAdsGoodsFinished(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchase.OnPurchasingAdsGoodsFinished -= OnPurchasingAdsGoodsFinished;
		if (isSuccess)
		{
			_metaGameHelper.AddEnergy(50);
			_dailyTaskService.AddTaskValue(DailyTaskType.FillEnergy);
			_popCurrencySpawner.CreateEffect(CurrencyType.Energy);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.Energy, UnityEngine.Vector2.zero, $"+{50}");
		}
		_uiService.PopPanel();
	}

	public void OnFillEnergyGemsClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.FillEnergy, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_dailyTaskService.AddTaskValue(DailyTaskType.FillEnergy);
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnCompleteByGemsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.FillEnergy);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnCompleteByGemsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.FillEnergy)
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
			_metaGameHelper.AddEnergy(50);
			_popCurrencySpawner.CreateEffect(CurrencyType.Energy);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.Energy, UnityEngine.Vector2.zero, $"+{50}");
		}
		_uiService.PopPanel();
	}
}
