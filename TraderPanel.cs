using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TraderPanel : UIPanel
{
	[SerializeField]
	private Sprite whiteButtonSprite;

	[SerializeField]
	private Sprite whiteAButtonSprite;

	[SerializeField]
	private Sprite yellowButtonSprite;

	[SerializeField]
	private Sprite yellowAButtonSprite;

	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private Button allClassesButton;

	[SerializeField]
	private Button warriorClassButton;

	[SerializeField]
	private Button rangerClassButton;

	[SerializeField]
	private Button saboteurClassButton;

	[SerializeField]
	private Button allPartsButton;

	[SerializeField]
	private Button headPartButton;

	[SerializeField]
	private Button bodyPartButton;

	[SerializeField]
	private Button feetPartButton;

	[SerializeField]
	private Button weaponPartButton;

	[SerializeField]
	private TraderPanelItem itemTemplate;

	[SerializeField]
	private Transform itemContent;

	[SerializeField]
	private GameObject noItemsLabel;

	[SerializeField]
	private GameObject dummyLoader;

	[SerializeField]
	private TextMeshProUGUI refreshingCountFreeTradesText;

	[SerializeField]
	private TextMeshProUGUI refreshFreeTradesPriceText;

	[SerializeField]
	private Button refreshFreeTradesButton;

	[SerializeField]
	private Button refreshFreeTradesButtonAds;

	private SignalBus _signalBus;

	private ConfigManager _configManager;

	private ResourceLoader _resourceLoader;

	private MetaGameHelper _metaGameHelper;

	private CustomHeroService _customHeroService;

	private HeroEquipmentService _heroEquipmentService;

	private TraderService _traderService;

	private PurchaseManager _purchaseManager;

	private AdvertisementService _advertisement;

	private SteamAchievments _steamAchievments;

	private LocalizationManager _localizationManager;

	private GameSave _gameSave;

	private TraderPanelHeroClassType _selectedClass;

	private TraderPanelItemPartType _selectedItemPartId;

	private List<TraderPanelItem> _items;

	private List<GameItem> _cachedItems;

	[Inject]
	public void Construct(SignalBus signalBus, ConfigManager configManager, ResourceLoader resourceLoader, MetaGameHelper metaGameHelper, CustomHeroService customHeroService, HeroEquipmentService heroEquipmentService, TraderService traderService, PurchaseManager purchaseManager, AdvertisementService advertisement, LocalizationManager localizationManager, SteamAchievments steamAchievments, GameSave gameSave)
	{
		_signalBus = signalBus;
		_configManager = configManager;
		_resourceLoader = resourceLoader;
		_metaGameHelper = metaGameHelper;
		_customHeroService = customHeroService;
		_heroEquipmentService = heroEquipmentService;
		_steamAchievments = steamAchievments;
		_traderService = traderService;
		_purchaseManager = purchaseManager;
		_advertisement = advertisement;
		_localizationManager = localizationManager;
		_gameSave = gameSave;
	}

	private void SignalGameItemsChanged()
	{
		UpdateView(forceUpdate: true);
	}

	private void Start()
	{
		itemTemplate.gameObject.SetActive(value: false);
		UpdateRefreshFreeTradesButton();
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		refreshFreeTradesButton.onClick.AddListener(OnButtonRefreshFreeTradesClick);
		refreshFreeTradesButtonAds.onClick.AddListener(OnButtonRefreshFreeTradesAdsClick);
		allClassesButton.onClick.AddListener(OnButtonAllClassesClick);
		warriorClassButton.onClick.AddListener(OnButtonWarriorClassClick);
		rangerClassButton.onClick.AddListener(OnButtonRangerClassClick);
		saboteurClassButton.onClick.AddListener(OnButtonSaboteurClassClick);
		allPartsButton.onClick.AddListener(OnButtonAllPartsClassClick);
		headPartButton.onClick.AddListener(OnButtonHeadPartClassClick);
		bodyPartButton.onClick.AddListener(OnButtonBodyPartClassClick);
		feetPartButton.onClick.AddListener(OnButtonFeetPartClassClick);
		weaponPartButton.onClick.AddListener(OnButtonWeaponPartClassClick);
		_signalBus.Subscribe<SignalGameItemsChanged>(SignalGameItemsChanged);
	}

	private void Update()
	{
		UpdateRefreshingCountFreeTradesLabel();
	}

	private void UpdateRefreshingCountFreeTradesLabel()
	{
		TimeSpan refreshCountFreeTradesTimeSpan = _traderService.GetRefreshCountFreeTradesTimeSpan();
		string text = $"<br>{(int)refreshCountFreeTradesTimeSpan.TotalHours:00}:{refreshCountFreeTradesTimeSpan.Minutes:00}:{refreshCountFreeTradesTimeSpan.Seconds:00}";
		refreshingCountFreeTradesText.text = string.Format(_localizationManager.GetText("trader_changes_timer"), _traderService.GetCountFreeTrades(), _configManager.GetMetaConfig().MaxCountFreeTrades);
		refreshingCountFreeTradesText.text += text;
	}

	public override void Show()
	{
		base.Show();
		_selectedClass = TraderPanelHeroClassType.All;
		_selectedItemPartId = TraderPanelItemPartType.All;
		noItemsLabel.SetActive(value: false);
		dummyLoader.SetActive(value: false);
		UpdateRefreshFreeTradesButton();
		UpdateView(forceUpdate: true);
		_signalBus.Fire<SignalOpenTraderPanel>();
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire<SignalCloseTraderPanel>();
	}

	public void SetFilter(HeroClassType heroClass, GameItemPartId partId)
	{
		_selectedClass = heroClass switch
		{
			HeroClassType.Knight => TraderPanelHeroClassType.Warrior, 
			HeroClassType.Ranger => TraderPanelHeroClassType.Ranger, 
			HeroClassType.Saboteur => TraderPanelHeroClassType.Saboteur, 
			_ => throw new NotImplementedException(), 
		};
		TraderPanelItemPartType selectedItemPartId;
		switch (partId)
		{
		case GameItemPartId.head:
			selectedItemPartId = TraderPanelItemPartType.Head;
			break;
		case GameItemPartId.body:
			selectedItemPartId = TraderPanelItemPartType.Body;
			break;
		case GameItemPartId.hands:
			selectedItemPartId = TraderPanelItemPartType.Hands;
			break;
		case GameItemPartId.legs:
			selectedItemPartId = TraderPanelItemPartType.Legs;
			break;
		case GameItemPartId.feet:
			selectedItemPartId = TraderPanelItemPartType.Feet;
			break;
		case GameItemPartId.left_hand:
		case GameItemPartId.right_hand:
			selectedItemPartId = TraderPanelItemPartType.Weapon;
			break;
		default:
			throw new NotImplementedException();
		}
		_selectedItemPartId = selectedItemPartId;
		UpdateView(forceUpdate: false);
	}

	private void UpdateView(bool forceUpdate)
	{
		if (forceUpdate || _cachedItems == null)
		{
			_cachedItems = (from x in _metaGameHelper.GetItems()
				select x.Value).ToList();
			GameItemComparer comparer = new GameItemComparer(_configManager.GetItemsConfig().AllItemInfos);
			_cachedItems.Sort(comparer);
			_cachedItems.Reverse();
		}
		UpdateCategoryButtons();
		UpdateItemsContent();
	}

	private void UpdateCategoryButtons()
	{
		allClassesButton.GetComponent<Image>().sprite = ((_selectedClass == TraderPanelHeroClassType.All) ? whiteButtonSprite : yellowButtonSprite);
		allClassesButton.spriteState = ((_selectedClass == TraderPanelHeroClassType.All) ? GetActiveSpriteState() : GetInactiveSpriteState());
		warriorClassButton.GetComponent<Image>().sprite = ((_selectedClass == TraderPanelHeroClassType.Warrior) ? whiteButtonSprite : yellowButtonSprite);
		warriorClassButton.spriteState = ((_selectedClass == TraderPanelHeroClassType.Warrior) ? GetActiveSpriteState() : GetInactiveSpriteState());
		rangerClassButton.GetComponent<Image>().sprite = ((_selectedClass == TraderPanelHeroClassType.Ranger) ? whiteButtonSprite : yellowButtonSprite);
		rangerClassButton.spriteState = ((_selectedClass == TraderPanelHeroClassType.Ranger) ? GetActiveSpriteState() : GetInactiveSpriteState());
		saboteurClassButton.GetComponent<Image>().sprite = ((_selectedClass == TraderPanelHeroClassType.Saboteur) ? whiteButtonSprite : yellowButtonSprite);
		saboteurClassButton.spriteState = ((_selectedClass == TraderPanelHeroClassType.Saboteur) ? GetActiveSpriteState() : GetInactiveSpriteState());
		allPartsButton.GetComponent<Image>().sprite = ((_selectedItemPartId == TraderPanelItemPartType.All) ? whiteButtonSprite : yellowButtonSprite);
		allPartsButton.spriteState = ((_selectedItemPartId == TraderPanelItemPartType.All) ? GetActiveSpriteState() : GetInactiveSpriteState());
		headPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == TraderPanelItemPartType.Head) ? whiteButtonSprite : yellowButtonSprite);
		headPartButton.spriteState = ((_selectedItemPartId == TraderPanelItemPartType.Head) ? GetActiveSpriteState() : GetInactiveSpriteState());
		bodyPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == TraderPanelItemPartType.Body) ? whiteButtonSprite : yellowButtonSprite);
		bodyPartButton.spriteState = ((_selectedItemPartId == TraderPanelItemPartType.Body) ? GetActiveSpriteState() : GetInactiveSpriteState());
		feetPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == TraderPanelItemPartType.Feet) ? whiteButtonSprite : yellowButtonSprite);
		feetPartButton.spriteState = ((_selectedItemPartId == TraderPanelItemPartType.Feet) ? GetActiveSpriteState() : GetInactiveSpriteState());
		weaponPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == TraderPanelItemPartType.Weapon) ? whiteButtonSprite : yellowButtonSprite);
		weaponPartButton.spriteState = ((_selectedItemPartId == TraderPanelItemPartType.Weapon) ? GetActiveSpriteState() : GetInactiveSpriteState());
	}

	private void UpdateItemsContent()
	{
		if (_items != null)
		{
			foreach (TraderPanelItem item in _items)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_items = null;
		}
		_items = new List<TraderPanelItem>();
		List<CustomHero> list = _customHeroService.GetList();
		foreach (GameItem item2 in _traderService.GetItemsToTrade(_cachedItems, ItemFilter))
		{
			TraderPanelItem traderPanelItem = UnityEngine.Object.Instantiate(itemTemplate, itemContent);
			traderPanelItem.gameObject.SetActive(value: true);
			traderPanelItem.SetResourceLoader(_resourceLoader);
			traderPanelItem.SetConfigManager(_configManager);
			traderPanelItem.SetHeroEquipmentService(_heroEquipmentService);
			traderPanelItem.SetCustomHeroService(_customHeroService);
			traderPanelItem.SetAudioWrapper(_audioWrapper);
			traderPanelItem.Init(item2, _traderService.GetTradeResultFakeItem(item2), list);
			traderPanelItem.OnItemButtonClick += OnItemButtonClick;
			traderPanelItem.OnExchangeButtonClick += OnExchangeButtonClick;
			_items.Add(traderPanelItem);
		}
		noItemsLabel.SetActive(_items.Count == 0);
	}

	private void UpdateRefreshFreeTradesButton()
	{
		DateTime refreshFreeTradesAds = _gameSave.SimpleValues.RefreshFreeTradesAds;
		_ = DateTime.Now.ToLocalTime() - refreshFreeTradesAds;
		refreshFreeTradesButton.gameObject.SetActive(value: false);
		refreshFreeTradesButtonAds.gameObject.SetActive(value: false);
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.RefreshFreeTrades, ref price);
		refreshFreeTradesButton.gameObject.SetActive(value: true);
		refreshFreeTradesPriceText.text = price.First().Value.Format();
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}

	private void OnButtonAllClassesClick()
	{
		if (_selectedClass != TraderPanelHeroClassType.All)
		{
			_selectedClass = TraderPanelHeroClassType.All;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonWarriorClassClick()
	{
		if (_selectedClass != TraderPanelHeroClassType.Warrior)
		{
			_selectedClass = TraderPanelHeroClassType.Warrior;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonRangerClassClick()
	{
		if (_selectedClass != TraderPanelHeroClassType.Ranger)
		{
			_selectedClass = TraderPanelHeroClassType.Ranger;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonSaboteurClassClick()
	{
		if (_selectedClass != TraderPanelHeroClassType.Saboteur)
		{
			_selectedClass = TraderPanelHeroClassType.Saboteur;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonAllPartsClassClick()
	{
		if (_selectedItemPartId != TraderPanelItemPartType.All)
		{
			_selectedItemPartId = TraderPanelItemPartType.All;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonHeadPartClassClick()
	{
		if (_selectedItemPartId != TraderPanelItemPartType.Head)
		{
			_selectedItemPartId = TraderPanelItemPartType.Head;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonBodyPartClassClick()
	{
		if (_selectedItemPartId != TraderPanelItemPartType.Body)
		{
			_selectedItemPartId = TraderPanelItemPartType.Body;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonFeetPartClassClick()
	{
		if (_selectedItemPartId != TraderPanelItemPartType.Feet)
		{
			_selectedItemPartId = TraderPanelItemPartType.Feet;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonWeaponPartClassClick()
	{
		if (_selectedItemPartId != TraderPanelItemPartType.Weapon)
		{
			_selectedItemPartId = TraderPanelItemPartType.Weapon;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnItemButtonClick(GameItem item)
	{
		_uiService.GetPanel<EquipmentInfoPanel>().Init(null, (GameItemEquipment)item, putOnButtonEnabled: false, takeOffButtonEnabled: false, addButtonEnabled: false, removeButtonEnabled: false, changeButtonEnabled: false, getButtonEnabled: false, closePanelButtonEnabled: true);
		_uiService.PushPanel<EquipmentInfoPanel>();
	}

	private void OnExchangeButtonClick(TraderPanelItem item)
	{
		TraderExchangePanel panel = _uiService.GetPanel<TraderExchangePanel>();
		panel.SetItemsToTrade(new GameItem[2] { item.Ingredients, item.Ingredients }, _traderService.GetCountFreeTrades() > 0);
		panel.OnExchangeRequest = ExchangeItems;
		_uiService.PushPanel<TraderExchangePanel>();
	}

	private async void ExchangeItems(GameItem[] itemsToTrade)
	{
		dummyLoader.SetActive(value: true);
		await UniTask.Delay(TimeSpan.FromSeconds(2.0), DelayType.UnscaledDeltaTime);
		GameItem gameItem = _traderService.TradeItem(itemsToTrade);
		EquipmentInfoPanel panel = _uiService.GetPanel<EquipmentInfoPanel>();
		panel.OnGetButtonClick = OnGetUpgradedButtonClick;
		panel.Init(null, (GameItemEquipment)gameItem, putOnButtonEnabled: false, takeOffButtonEnabled: false, addButtonEnabled: false, removeButtonEnabled: false, changeButtonEnabled: false, getButtonEnabled: true, closePanelButtonEnabled: false);
		_uiService.PushPanel<EquipmentInfoPanel>();
		dummyLoader.SetActive(value: false);
	}

	private void OnGetUpgradedButtonClick(GameItemEquipment upgradedItem)
	{
		_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
	}

	private void OnButtonRefreshFreeTradesClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.RefreshFreeTrades, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnRefreshHeroShopGoodsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.RefreshFreeTrades);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private void OnButtonRefreshFreeTradesAdsClick()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnRefreshHeroShopGoodsPurchaseAdsFinished;
		_advertisement.ShowRewardedVideo(PurchaseManager.AdsGoods.RefreshFreeTrades, _uiService);
	}

	private async void OnRefreshHeroShopGoodsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.RefreshFreeTrades)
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
			_traderService.RefreshCountFreeTrades();
		}
		UpdateRefreshFreeTradesButton();
	}

	private async void OnRefreshHeroShopGoodsPurchaseAdsFinished(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		if (value == PurchaseManager.AdsGoods.RefreshFreeTrades)
		{
			_purchaseManager.OnPurchasingAdsGoodsFinished -= OnRefreshHeroShopGoodsPurchaseAdsFinished;
			await Task.Delay(500);
			_uiService.HidePanelBypassStack<SpinnerPanel>();
			if (isSuccess)
			{
				_traderService.RefreshCountFreeTrades();
				_gameSave.SimpleValues.RefreshFreeTradesAds = DateTime.Now;
			}
			UpdateRefreshFreeTradesButton();
		}
	}

	private bool ItemFilter(GameItemHeroClass itemHeroClass, GameItemPartId itemPartId)
	{
		if (ItemHeroClassFilter(itemHeroClass))
		{
			return ItemPartIdFilter(itemPartId);
		}
		return false;
	}

	private bool ItemHeroClassFilter(GameItemHeroClass item)
	{
		return _selectedClass switch
		{
			TraderPanelHeroClassType.All => true, 
			TraderPanelHeroClassType.Warrior => item == GameItemHeroClass.Knight, 
			TraderPanelHeroClassType.Ranger => item == GameItemHeroClass.Ranger, 
			TraderPanelHeroClassType.Saboteur => item == GameItemHeroClass.Saboteur, 
			_ => throw new NotImplementedException(), 
		};
	}

	private bool ItemPartIdFilter(GameItemPartId item)
	{
		return _selectedItemPartId switch
		{
			TraderPanelItemPartType.All => true, 
			TraderPanelItemPartType.Head => item == GameItemPartId.head, 
			TraderPanelItemPartType.Body => item == GameItemPartId.body, 
			TraderPanelItemPartType.Hands => item == GameItemPartId.hands, 
			TraderPanelItemPartType.Legs => item == GameItemPartId.legs, 
			TraderPanelItemPartType.Feet => item == GameItemPartId.feet, 
			TraderPanelItemPartType.Weapon => item == GameItemPartId.left_hand || item == GameItemPartId.right_hand, 
			_ => throw new NotImplementedException(), 
		};
	}

	private SpriteState GetActiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = whiteButtonSprite,
			pressedSprite = whiteAButtonSprite,
			selectedSprite = whiteButtonSprite,
			disabledSprite = allClassesButton.spriteState.disabledSprite
		};
	}

	private SpriteState GetInactiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = yellowButtonSprite,
			pressedSprite = yellowAButtonSprite,
			selectedSprite = yellowButtonSprite,
			disabledSprite = allClassesButton.spriteState.disabledSprite
		};
	}
}
