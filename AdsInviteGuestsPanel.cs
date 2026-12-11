using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Zenject;

public class AdsInviteGuestsPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI valueText;

	[SerializeField]
	private TextMeshProUGUI gemsCostText;

	private MetaGameHelper _metaGameHelper;

	private CustomerSpawner _spawner;

	private AdvertisementService _advertisement;

	private PurchaseManager _purchaseManager;

	[Inject]
	public void Construct(MetaGameHelper metaGameHelper, CustomerSpawner spawner, AdvertisementService advertisement, PurchaseManager purchase)
	{
		_metaGameHelper = metaGameHelper;
		_spawner = spawner;
		_advertisement = advertisement;
		_purchaseManager = purchase;
	}

	public override void Show()
	{
		base.Show();
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.InvitePeople, ref price);
		gemsCostText.text = price[CurrencyType.Gems].Format();
		valueText.text = 4.ToString();
	}

	public override void OnButtonCloseClicked()
	{
		OnCloseClick();
	}

	public void OnCloseClick()
	{
		_uiService.PopPanel();
	}

	public void OnInvitePeopleClick()
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnPurchasingAdsGoodsFinished;
		_advertisement.ShowRewardedVideo(PurchaseManager.AdsGoods.InvitePeople, _uiService);
	}

	private void OnPurchasingAdsGoodsFinished(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= OnPurchasingAdsGoodsFinished;
		if (isSuccess)
		{
			_spawner.Spawn(4);
		}
		_uiService.PopPanel();
	}

	public void OnInvitePeopleGemsClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.InvitePeople, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnCompleteByGemsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.InvitePeople);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnCompleteByGemsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.InvitePeople)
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
			_spawner.Spawn(4);
		}
		_uiService.PopPanel();
	}
}
