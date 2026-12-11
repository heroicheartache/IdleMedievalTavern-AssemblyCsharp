using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Zenject;

public class AdsIncreaseProfitPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI gemsCostText;

	private AdvertisementService _advertisement;

	private PurchaseManager _purchaseManager;

	private GameBonusService _gameBonusService;

	private MetaGameHelper _metaGameHelper;

	[Inject]
	public void Construct(AdvertisementService advertisement, PurchaseManager purchaseManager, GameBonusService gameBonusService, MetaGameHelper metaGameHelper)
	{
		_advertisement = advertisement;
		_purchaseManager = purchaseManager;
		_gameBonusService = gameBonusService;
		_metaGameHelper = metaGameHelper;
	}

	public override void Show()
	{
		base.Show();
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.IncreaseProfitX2, ref price);
		gemsCostText.text = price[CurrencyType.Gems].Format();
	}

	public override void OnButtonCloseClicked()
	{
		OnCloseClick();
	}

	public void OnCloseClick()
	{
		_uiService.PopPanel();
	}

	public void OnIncreaseProfitClick()
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnPurchasingAdsGoodsFinished;
		_advertisement.ShowRewardedVideo(PurchaseManager.AdsGoods.IncreaseProfitX2, _uiService);
	}

	private void OnPurchasingAdsGoodsFinished(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= OnPurchasingAdsGoodsFinished;
		_gameBonusService.Activate(GameBonusType.GoldBonus);
		_uiService.PopPanel();
	}

	public void OnIncreaseProfitGemsClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.IncreaseProfitX2, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnCompleteByGemsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.IncreaseProfitX2);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnCompleteByGemsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.IncreaseProfitX2)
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
			_gameBonusService.Activate(GameBonusType.GoldBonus);
		}
		_uiService.PopPanel();
	}
}
