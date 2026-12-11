using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Zenject;

public class OfflinePanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI valueText;

	[SerializeField]
	private TextMeshProUGUI passedTimeText;

	[SerializeField]
	private TextMeshProUGUI gemsCostText;

	[SerializeField]
	private GameObject managersPanel;

	private MetaGameHelper _metaGameHelper;

	private AdvertisementService _advertisement;

	private PurchaseManager _purchase;

	private PopCurrencySpawner _popCurrencySpawner;

	private PopItemSpawner _popItemSpawner;

	private LocalizationManager _localizationManager;

	private GameSave _gameSave;

	private PurchaseManager _purchaseManager;

	private BigInteger _profit;

	private TimeSpan _passedTime;

	[Inject]
	public void Construct(MetaGameHelper metaGameHelper, AdvertisementService advertisement, PurchaseManager purchase, PopCurrencySpawner popCurrencySpawner, PopItemSpawner popItemSpawner, LocalizationManager localizationManager, GameSave gameSave, PurchaseManager purchaseManager)
	{
		_metaGameHelper = metaGameHelper;
		_advertisement = advertisement;
		_purchase = purchase;
		_popCurrencySpawner = popCurrencySpawner;
		_popItemSpawner = popItemSpawner;
		_localizationManager = localizationManager;
		_gameSave = gameSave;
		_purchaseManager = purchaseManager;
	}

	public void Init(BigInteger profit, TimeSpan passedTime)
	{
		_profit = profit;
		_passedTime = passedTime;
	}

	public override void Show()
	{
		base.Show();
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.OfflineRewardX2, ref price);
		gemsCostText.text = price[CurrencyType.Gems].Format();
		valueText.text = _profit.Format();
		string text = "";
		if ((int)_passedTime.TotalHours > 0)
		{
			text = text + (int)_passedTime.TotalHours + " " + _localizationManager.GetText("hour").Replace(".", "");
		}
		if (_passedTime.Minutes > 0)
		{
			text += (string.IsNullOrEmpty(text) ? "" : " ");
			text = text + _passedTime.Minutes + " " + _localizationManager.GetText("min").Replace(".", "");
		}
		int num = (_gameSave.SimpleValues.GetPurchaseState(PurchaseManager.RealGoods.ManagerCaretaker) ? 10 : 2);
		passedTimeText.text = string.Format(_localizationManager.GetText("offline_passed_time"), text, num);
		managersPanel.SetActive(!_gameSave.SimpleValues.GetPurchaseState(PurchaseManager.RealGoods.ManagerCaretaker));
	}

	public override void OnButtonCloseClicked()
	{
		_metaGameHelper.AddCoins(_profit);
		_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
		_popItemSpawner.CreatePopCurrency2D(CurrencyType.Coins, UnityEngine.Vector2.zero, "+" + _profit.Format());
		_uiService.PopPanel();
		_profit = 0;
	}

	public void OnButtonManagerHireClicked()
	{
		managersPanel.SetActive(value: false);
		_uiService.GetPanel<ShopPanel>().TabIndex = 2;
		_uiService.PushPanel<ShopPanel>();
	}

	public void OnButtonProfitX2Clicked()
	{
		_purchase.OnPurchasingAdsGoodsFinished += OnPurchasingAdsGoodsFinished;
		_advertisement.ShowRewardedVideo(PurchaseManager.AdsGoods.OfflineRewardX2, _uiService);
	}

	private void OnPurchasingAdsGoodsFinished(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchase.OnPurchasingAdsGoodsFinished -= OnPurchasingAdsGoodsFinished;
		if (isSuccess)
		{
			_metaGameHelper.AddCoins(_profit * 2);
		}
		else
		{
			_metaGameHelper.AddCoins(_profit);
		}
		_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
		_popItemSpawner.CreatePopCurrency2D(CurrencyType.Coins, UnityEngine.Vector2.zero, "+" + _profit.Format());
		_uiService.PopPanel();
		_profit = 0;
	}

	public void OnButtonGemsProfitX2Click()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.OfflineRewardX2, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnCompleteByGemsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.OfflineRewardX2);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnCompleteByGemsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.OfflineRewardX2)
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
			_metaGameHelper.AddCoins(_profit * 2);
		}
		else
		{
			_metaGameHelper.AddCoins(_profit);
		}
		_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
		_popItemSpawner.CreatePopCurrency2D(CurrencyType.Coins, UnityEngine.Vector2.zero, "+" + _profit.Format());
		_uiService.PopPanel();
		_profit = 0;
	}
}
