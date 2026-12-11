using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class FastGemsShopPanel : UIPanel
{
	[SerializeField]
	private ShopItem[] gemsItems;

	private MetaGameHelper _metaGameHelper;

	private PurchaseManager _purchaseManager;

	private PopCurrencySpawner _popCurrencySpawner;

	private PopItemSpawner _popItemSpawner;

	private SteamPurchaseManager _steamPurchaseManager;

	private GameSave _gameSave;

	[Inject]
	public void Construct(MetaGameHelper metaGameHelper, PurchaseManager purchaseManager, PopCurrencySpawner popCurrencySpawner, PopItemSpawner popItemSpawner, SteamPurchaseManager steamPurchaseManager, GameSave gameSave)
	{
		_metaGameHelper = metaGameHelper;
		_purchaseManager = purchaseManager;
		_popCurrencySpawner = popCurrencySpawner;
		_popItemSpawner = popItemSpawner;
		_steamPurchaseManager = steamPurchaseManager;
		_gameSave = gameSave;
	}

	public override void Show()
	{
		base.Show();
		InitGemsItems();
	}

	private void InitGemsItems()
	{
		InitGemsItem(PurchaseManager.RealGoods.GemsPack01, SteamPurchaseManager.SteamItems.GemsPack01, gemsItems[0]);
		InitGemsItem(PurchaseManager.RealGoods.GemsPack02, SteamPurchaseManager.SteamItems.GemsPack02, gemsItems[1]);
		InitGemsItem(PurchaseManager.RealGoods.GemsPack03, SteamPurchaseManager.SteamItems.GemsPack03, gemsItems[2]);
	}

	private void InitGemsItem(PurchaseManager.RealGoods gemPack, SteamPurchaseManager.SteamItems steamItemType, ShopItem item)
	{
		Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
		ulong price = 0uL;
		ulong basePrice = 0uL;
		reward.Clear();
		PricesAndRewards.GetReward(gemPack, ref reward);
		_steamPurchaseManager.GetItemPrice(steamItemType, out price, out basePrice);
		SteamShopItem steamShopItem = _gameSave.Steam.SteamShopItems.FirstOrDefault((SteamShopItem x) => x.SteamItemType == steamItemType);
		item.Init(reward[CurrencyType.Gems].Format(), (float)steamShopItem.Price / 100f + " " + steamShopItem.Currency);
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.HidePanelBypassStack<FastGemsShopPanel>();
	}

	public void OnGem01_Click()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingRealGoodsFinished;
		_purchaseManager.OnPurchasingRealGoodsFinished += OnPurchasingRealGoodsFinished;
		_steamPurchaseManager.PurchaseItem(10, _uiService);
	}

	public void OnGem02_Click()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingRealGoodsFinished;
		_purchaseManager.OnPurchasingRealGoodsFinished += OnPurchasingRealGoodsFinished;
		_steamPurchaseManager.PurchaseItem(20, _uiService);
	}

	public void OnGem03_Click()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingRealGoodsFinished;
		_purchaseManager.OnPurchasingRealGoodsFinished += OnPurchasingRealGoodsFinished;
		_steamPurchaseManager.PurchaseItem(30, _uiService);
	}

	private async void OnPurchasingRealGoodsFinished(PurchaseManager.RealGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingRealGoodsFinished;
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetReward(value, ref reward);
			_metaGameHelper.AddCurrencies(reward.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_popCurrencySpawner.CreateEffect(CurrencyType.Gems);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.Gems, UnityEngine.Vector2.zero, $"+{(int)reward[CurrencyType.Gems]}");
		}
	}

	private void OnDisable()
	{
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingRealGoodsFinished;
	}
}
