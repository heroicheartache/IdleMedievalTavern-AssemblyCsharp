using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class HeroShopPanel : UIPanel
{
	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private ScrollRect itemsScrollRect;

	[SerializeField]
	private HeroShopPanelItem itemTemplate;

	[SerializeField]
	private Transform itemsParent;

	[SerializeField]
	private TextMeshProUGUI refreshingShopListText;

	[SerializeField]
	private Button refreshShopListButton;

	[SerializeField]
	private TextMeshProUGUI refreshShopListPriceText;

	private SignalBus _signalBus;

	private ResourceLoader _resourceLoader;

	private GameSave _gameSave;

	private CustomHeroService _customHeroService;

	private HeroInfoPanelController _heroInfoPanelController;

	private HeroNamesService _heroNamesService;

	private HeroAvatarService _heroAvatarService;

	private HeroShopService _heroShopService;

	private MetaGameHelper _metaGameHelper;

	private LocalizationManager _localizationManager;

	private PurchaseManager _purchaseManager;

	private SteamAchievments _steamAchievments;

	private List<HeroShopGoods> _cachedGoods;

	private List<HeroShopPanelItem> _items;

	private bool _selectForQuest;

	private MetaQuest _selectForQuestData;

	private SelectHeroUIDelegate _selectCallback;

	[Inject]
	public void Construct(SignalBus signalBus, ResourceLoader resourceLoader, GameSave gameSave, CustomHeroService customHeroService, HeroInfoPanelController heroInfoPanelController, HeroNamesService heroNamesService, HeroAvatarService heroAvatarService, HeroShopService heroShopService, MetaGameHelper metaGameHelper, LocalizationManager localizationManager, SteamAchievments steamAchievments, PurchaseManager purchaseManager)
	{
		_signalBus = signalBus;
		_resourceLoader = resourceLoader;
		_gameSave = gameSave;
		_customHeroService = customHeroService;
		_heroInfoPanelController = heroInfoPanelController;
		_heroNamesService = heroNamesService;
		_steamAchievments = steamAchievments;
		_heroAvatarService = heroAvatarService;
		_heroShopService = heroShopService;
		_metaGameHelper = metaGameHelper;
		_localizationManager = localizationManager;
		_purchaseManager = purchaseManager;
		_signalBus.Subscribe<SignalCustomHeroHired>(() =>
		{
			UpdateView(forceUpdate: true);
		});
		_signalBus.Subscribe<SignalHeroShopGoodsRefresh>(() =>
		{
			UpdateView(forceUpdate: true);
		});
	}

	private void Start()
	{
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		refreshShopListButton.onClick.AddListener(OnButtonRefreshShopListClick);
		UpdateRefreshShopListButton();
		itemTemplate.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		UpdateRefreshingShopListLabel();
	}

	private void UpdateRefreshingShopListLabel()
	{
		TimeSpan refreshTimeSpan = _heroShopService.GetRefreshTimeSpan();
		string arg = $"<br>{(int)refreshTimeSpan.TotalHours:00}:{refreshTimeSpan.Minutes:00}:{refreshTimeSpan.Seconds:00}";
		refreshingShopListText.text = string.Format(_localizationManager.GetText("hero_shop_panel_timer"), arg);
	}

	public override void Show()
	{
		base.Show();
		itemsScrollRect.verticalNormalizedPosition = 1f;
		UpdateView(forceUpdate: true);
		UpdateRefreshShopListButton();
		_signalBus.Fire<SignalOpenHeroShopPanel>();
	}

	public override void Hide()
	{
		base.Hide();
		_selectForQuest = false;
		_selectForQuestData = null;
		_selectCallback = null;
		_signalBus.Fire<SignalCloseHeroShopPanel>();
	}

	public void SetSelectForQuest(MetaQuest metaQuest, SelectHeroUIDelegate callback)
	{
		_selectForQuest = true;
		_selectForQuestData = metaQuest;
		_selectCallback = callback;
	}

	public void UpdateView(bool forceUpdate)
	{
		if (forceUpdate || _cachedGoods == null)
		{
			_cachedGoods = _heroShopService.GetList();
		}
		if (_items != null)
		{
			foreach (HeroShopPanelItem item in _items)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_items = null;
		}
		_items = new List<HeroShopPanelItem>();
		foreach (HeroShopGoods cachedGood in _cachedGoods)
		{
			HeroShopPanelItem heroShopPanelItem = UnityEngine.Object.Instantiate(itemTemplate, itemsParent);
			heroShopPanelItem.SetResourceLoader(_resourceLoader);
			heroShopPanelItem.SetHeroNamesService(_heroNamesService);
			heroShopPanelItem.SetHeroAvatarService(_heroAvatarService);
			heroShopPanelItem.SetCustomHeroService(_customHeroService);
			heroShopPanelItem.SetGameSavingSystem(_gameSave);
			heroShopPanelItem.SetHeroShopService(_heroShopService);
			heroShopPanelItem.SetMetaGameHelper(_metaGameHelper);
			heroShopPanelItem.SetLocalizationManaher(_localizationManager);
			heroShopPanelItem.SetData(cachedGood);
			heroShopPanelItem.UpdateView();
			heroShopPanelItem.OnHeroTeamPanelPlayerHeroItemClick += OnHeroShopPanelPlayerHeroItemClick;
			heroShopPanelItem.gameObject.SetActive(value: true);
			_items.Add(heroShopPanelItem);
		}
	}

	private void UpdateRefreshShopListButton()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.RefreshHeroShopGoods, ref price);
		refreshShopListPriceText.text = price.First().Value.Format();
	}

	private void OnHeroShopPanelPlayerHeroItemClick(HeroShopPanelItem item)
	{
		List<HeroShopGoods> list = _heroShopService.GetList();
		HeroShopGoods goods = list.First((HeroShopGoods x) => x.uuid == item.Goods.uuid);
		if (goods.hired)
		{
			return;
		}
		int heroGoodsIndex = list.FindIndex((HeroShopGoods x) => x.uuid == goods.uuid);
		_heroInfoPanelController.OpenShopHeroInfoPanel(heroGoodsIndex, (CustomHero purchasedHero) =>
		{
			if (_selectForQuest && _selectForQuestData.heroRequirements.heroClass == (QuestHeroClass)purchasedHero.characteristics.heroClass)
			{
				_selectCallback?.Invoke(purchasedHero);
				_uiService.HidePanelBypassStack<ShopHeroInfoPanel>();
				_uiService.HidePanelBypassStack<HeroShopPanel>();
				_uiService.HidePanelBypassStack<HeroTeamPanel>();
			}
			else
			{
				_uiService.GetPanel<HeroTeamPanel>().UpdateView(forceUpdate: true);
				_uiService.PopPanel();
				_uiService.HidePanelBypassStack<HeroShopPanel>();
			}
		});
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}

	private void OnButtonRefreshShopListClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.RefreshHeroShopGoods, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnRefreshHeroShopGoodsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.RefreshHeroShopGoods);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnRefreshHeroShopGoodsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.RefreshHeroShopGoods)
		{
			return;
		}
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnRefreshHeroShopGoodsPurchaseFinished;
		await Task.Delay(500);
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
		}
		_heroShopService.RefreshList();
	}
}
