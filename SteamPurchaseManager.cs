using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Steamworks;
using UnityEngine;
using Zenject;

public sealed class SteamPurchaseManager
{
	public enum SteamItems
	{
		GemsPack01 = 10,
		GemsPack02 = 20,
		GemsPack03 = 30,
		ManagerCaretaker = 40,
		ManagerSecretary = 50,
		ManagerFinancier = 60,
		ManagerCommandor = 70
	}

	private string DefaultCurrencyDefaultCurrency = "USD";

	private string DefaultCulture = "en-US";

	private PurchaseManager _purchaseManager;

	private UIService _uIService;

	private GameSave _gameSave;

	private const int GEMS_PACK_01_PRICE = 99;

	private const int GEMS_PACK_02_PRICE = 599;

	private const int GEMS_PACK_03_PRICE = 1099;

	private const int MANAGERS_PICE = 1199;

	private CultureInfo CurrencyCulture;

	private CallResult<SteamInventoryRequestPricesResult_t> _requestPricesCallback;

	private CallResult<SteamInventoryStartPurchaseResult_t> _startPurchaseCallback;

	private Callback<SteamInventoryResultReady_t> _steamInventoryResultReadyCallback;

	private Callback<SteamInventoryFullUpdate_t> _steamInventoryFullUpdateCallback;

	private Callback<SteamAPICall_t> _steamCallback;

	public string Currency { get; private set; }

	[Inject]
	public void Construct(PurchaseManager purchaseManager, GameSave gameSave)
	{
		_purchaseManager = purchaseManager;
		_gameSave = gameSave;
	}

	public void InitializePurchases()
	{
		SteamAPICall_t hAPICall = SteamInventory.RequestPrices();
		_requestPricesCallback = CallResult<SteamInventoryRequestPricesResult_t>.Create(OnRequestedPrices);
		_requestPricesCallback.Set(hAPICall);
		_steamInventoryFullUpdateCallback = Callback<SteamInventoryFullUpdate_t>.Create(OnSteamInventoryFullUpdate);
		RequestUserInventory();
	}

	public bool GetItemPrice(SteamItems item, out ulong price, out ulong basePrice)
	{
		bool itemPrice = SteamInventory.GetItemPrice(new SteamItemDef_t((int)item), out price, out basePrice);
		if (price != 0L && !string.IsNullOrEmpty(Currency))
		{
			switch (item)
			{
			case SteamItems.GemsPack01:
				_gameSave.Steam.SteamShopItems[0] = new SteamShopItem((int)price, Currency, item);
				break;
			case SteamItems.GemsPack02:
				_gameSave.Steam.SteamShopItems[1] = new SteamShopItem((int)price, Currency, item);
				break;
			case SteamItems.GemsPack03:
				_gameSave.Steam.SteamShopItems[2] = new SteamShopItem((int)price, Currency, item);
				break;
			case SteamItems.ManagerFinancier:
				_gameSave.Steam.SteamShopItems[3] = new SteamShopItem((int)price, Currency, item);
				break;
			}
			_gameSave.Steam.SteamShopItems = _gameSave.Steam.SteamShopItems;
		}
		else
		{
			price = (ulong)_gameSave.Steam.SteamShopItems.FirstOrDefault((SteamShopItem x) => x.SteamItemType == item).Price;
		}
		return itemPrice;
	}

	public void PurchaseItem(int productID, UIService uIService)
	{
		_uIService = uIService;
		SteamItemDef_t steamItemDef_t = new SteamItemDef_t(productID);
		SteamItemDef_t[] array = new SteamItemDef_t[1] { steamItemDef_t };
		uint[] punArrayQuantity = new uint[1] { 1u };
		SteamAPICall_t hAPICall = SteamInventory.StartPurchase(array, punArrayQuantity, (uint)array.Length);
		_startPurchaseCallback = CallResult<SteamInventoryStartPurchaseResult_t>.Create(OnItemPurchaseCompleted);
		_startPurchaseCallback.Set(hAPICall);
		_steamInventoryResultReadyCallback = Callback<SteamInventoryResultReady_t>.Create(OnSteamInventoryResultReady);
	}

	private void RequestUserInventory()
	{
		SteamInventory.GetAllItems(out var _);
	}

	private void OnRequestedPrices(SteamInventoryRequestPricesResult_t pCallback, bool bIOFailure)
	{
		Currency = pCallback.m_rgchCurrency;
		CurrencyCulture = ResolveCurrencyCulture(Currency, DefaultCulture);
	}

	private CultureInfo ResolveCurrencyCulture(string currency, string defaultCulture)
	{
		CultureInfo cultureInfo = CultureInfo.GetCultures(CultureTypes.SpecificCultures | CultureTypes.InstalledWin32Cultures).FirstOrDefault((CultureInfo x) => new RegionInfo(x.Name).ISOCurrencySymbol == currency);
		if (_gameSave.Steam.SteamShopItems.Count == 0)
		{
			List<SteamShopItem> steamShopItems = new List<SteamShopItem>
			{
				new SteamShopItem(99, DefaultCurrencyDefaultCurrency, SteamItems.GemsPack01),
				new SteamShopItem(599, DefaultCurrencyDefaultCurrency, SteamItems.GemsPack02),
				new SteamShopItem(1099, DefaultCurrencyDefaultCurrency, SteamItems.GemsPack03),
				new SteamShopItem(1199, DefaultCurrencyDefaultCurrency, SteamItems.ManagerFinancier)
			};
			_gameSave.Steam.SteamShopItems = steamShopItems;
		}
		if (cultureInfo == null)
		{
			cultureInfo = new CultureInfo(defaultCulture);
		}
		return cultureInfo;
	}

	private void OnItemPurchaseCompleted(SteamInventoryStartPurchaseResult_t pCallback, bool bIOFailure)
	{
		if (bIOFailure || pCallback.m_result != EResult.k_EResultOK)
		{
			Debug.LogError("Item purchase failed: " + pCallback.m_result);
		}
		else
		{
			Debug.Log("Item purchase successful!");
		}
		_uIService.HidePanelBypassStack<SpinnerPanel>();
	}

	private void OnSteamInventoryResultReady(SteamInventoryResultReady_t result)
	{
		if (result.m_result == EResult.k_EResultOK && result.m_handle != SteamInventoryResult_t.Invalid)
		{
			ProcessInventoryResult(result.m_handle);
		}
		_steamInventoryResultReadyCallback.Unregister();
		_steamInventoryResultReadyCallback = null;
		RequestUserInventory();
	}

	private void OnSteamInventoryFullUpdate(SteamInventoryFullUpdate_t result)
	{
		if (result.m_handle != SteamInventoryResult_t.Invalid)
		{
			ProcessInventoryResult(result.m_handle);
		}
		Debug.Log(result.m_handle);
	}

	private void ProcessInventoryResult(SteamInventoryResult_t inventoryResult)
	{
		EResult resultStatus = SteamInventory.GetResultStatus(inventoryResult);
		try
		{
			if (resultStatus != EResult.k_EResultOK)
			{
				return;
			}
			uint punOutItemsArraySize = 0u;
			if (!SteamInventory.GetResultItems(inventoryResult, null, ref punOutItemsArraySize))
			{
				return;
			}
			SteamItemDetails_t[] array = new SteamItemDetails_t[punOutItemsArraySize];
			if (!SteamInventory.GetResultItems(inventoryResult, array, ref punOutItemsArraySize))
			{
				return;
			}
			SteamItemDetails_t[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				SteamItemDetails_t steamItemDetails_t = array2[i];
				if (array.Length <= 1)
				{
					string name = Enum.GetName(typeof(SteamItems), (int)steamItemDetails_t.m_iDefinition);
					SteamItems steamItems = (SteamItems)Enum.Parse(typeof(SteamItems), name);
					_purchaseManager.Purchase(_purchaseManager.GetRealGoods(steamItems));
				}
			}
		}
		finally
		{
			SteamInventory.DestroyResult(inventoryResult);
		}
	}
}
