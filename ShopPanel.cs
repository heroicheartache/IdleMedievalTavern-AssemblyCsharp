using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ShopPanel : UIPanel
{
	[SerializeField]
	private Sprite creamButtonSprite;

	[SerializeField]
	private Sprite creamAButtonSprite;

	[SerializeField]
	private Sprite blueButtonSprite;

	[SerializeField]
	private Sprite blueAButtonSprite;

	[SerializeField]
	private Button[] tabsButtons;

	[SerializeField]
	private GameObject[] tabs;

	[SerializeField]
	private ScrollRect[] scrollRects;

	[SerializeField]
	private ShopItem[] coinsItems;

	[SerializeField]
	private ShopItem[] gemsItems;

	[SerializeField]
	private ShopItem scrollSkillsItem;

	[SerializeField]
	private ShopItem scrollHeroItem;

	[SerializeField]
	private ShopItem doubleScrollsItem;

	[SerializeField]
	private ShopItem equipmentWarriorItem;

	[SerializeField]
	private ShopItem equipmentRangerItem;

	[SerializeField]
	private ShopItem equipmentSaboteurItem;

	[SerializeField]
	private ShopItem managerItem01;

	[SerializeField]
	private ShopItem managerItem02;

	[SerializeField]
	private ShopItem managerItem03;

	[SerializeField]
	private ShopItem managerItem04;

	[SerializeField]
	private GameObject[] tutorialObjects;

	private SignalBus _signalBus;

	private ConfigManager _configManager;

	private GameSave _gameSave;

	private MetaGameHelper _metaGameHelper;

	private LocalizationManager _localization;

	private PurchaseManager _purchaseManager;

	private PopCurrencySpawner _popCurrencySpawner;

	private PopItemSpawner _popItemSpawner;

	private SteamPurchaseManager _steamPurchaseManager;

	private ITavernLogic _tavernLogic;

	public int TabIndex { get; set; }

	[Inject]
	public void Construct(SignalBus signalBus, ConfigManager configManager, GameSave gameSave, MetaGameHelper metaGameHelper, LocalizationManager localization, PurchaseManager purchaseManager, PopCurrencySpawner popCurrencySpawner, PopItemSpawner popItemSpawner, ITavernLogic tavernLogic, SteamPurchaseManager steamPurchaseManager)
	{
		_signalBus = signalBus;
		_configManager = configManager;
		_gameSave = gameSave;
		_metaGameHelper = metaGameHelper;
		_localization = localization;
		_purchaseManager = purchaseManager;
		_popCurrencySpawner = popCurrencySpawner;
		_popItemSpawner = popItemSpawner;
		_tavernLogic = tavernLogic;
		_steamPurchaseManager = steamPurchaseManager;
		ShowScrollsAndEquipment(value: false);
	}

	private void Start()
	{
		TabIndex = 0;
	}

	public void OnTabChanged(int index)
	{
		TabIndex = index;
		UpdateTabsButtons();
		for (int i = 0; i < tabs.Length; i++)
		{
			tabs[i].SetActive(i == index);
		}
		SetScrollRectValue(1f);
	}

	private void UpdateTabsButtons()
	{
		tabsButtons[0].GetComponent<Image>().sprite = ((TabIndex == 0) ? creamButtonSprite : blueButtonSprite);
		tabsButtons[0].spriteState = ((TabIndex == 0) ? GetActiveSpriteState() : GetInactiveSpriteState());
		tabsButtons[1].GetComponent<Image>().sprite = ((TabIndex == 1) ? creamButtonSprite : blueButtonSprite);
		tabsButtons[1].spriteState = ((TabIndex == 1) ? GetActiveSpriteState() : GetInactiveSpriteState());
		tabsButtons[2].GetComponent<Image>().sprite = ((TabIndex == 2) ? creamButtonSprite : blueButtonSprite);
		tabsButtons[2].spriteState = ((TabIndex == 2) ? GetActiveSpriteState() : GetInactiveSpriteState());
	}

	private SpriteState GetActiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = creamButtonSprite,
			pressedSprite = creamAButtonSprite,
			selectedSprite = creamButtonSprite,
			disabledSprite = tabsButtons[0].spriteState.disabledSprite
		};
	}

	private SpriteState GetInactiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = blueButtonSprite,
			pressedSprite = blueAButtonSprite,
			selectedSprite = blueButtonSprite,
			disabledSprite = tabsButtons[0].spriteState.disabledSprite
		};
	}

	public override void Show()
	{
		base.Show();
		InitCoinsItems();
		InitGemsItems();
		InitMetaGameplayItems();
		InitManagersItems();
		OnTabChanged(TabIndex);
		SetScrollRectValue(1f);
		_signalBus.Fire<SignalScrollsCurrenciesShow>();
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire<SignalScrollsCurrenciesHide>();
	}

	public void SetScrollRectValue(float value)
	{
		scrollRects[TabIndex].verticalNormalizedPosition = value;
	}

	public void ShowScrollsAndEquipment(bool value)
	{
		GameObject[] array = tutorialObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value);
		}
	}

	private void InitCoinsItems()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
		for (int i = 0; i <= 2; i++)
		{
			price.Clear();
			reward.Clear();
			PricesAndRewards.GetPrice((PurchaseManager.VirtualGoods)i, ref price);
			PricesAndRewards.GetReward((PurchaseManager.VirtualGoods)i, ref reward);
			coinsItems[i].Init(reward[CurrencyType.Coins].Format(), price[CurrencyType.Gems].Format(), _metaGameHelper.GetGems() >= price[CurrencyType.Gems]);
		}
	}

	private void InitGemsItems()
	{
		InitGemsItem(PurchaseManager.RealGoods.GemsPack01, SteamPurchaseManager.SteamItems.GemsPack01, gemsItems[0]);
		InitGemsItem(PurchaseManager.RealGoods.GemsPack02, SteamPurchaseManager.SteamItems.GemsPack02, gemsItems[1]);
		InitGemsItem(PurchaseManager.RealGoods.GemsPack03, SteamPurchaseManager.SteamItems.GemsPack03, gemsItems[2]);
	}

	private void InitGemsItem(PurchaseManager.RealGoods gemPack, SteamPurchaseManager.SteamItems steamItems, ShopItem item)
	{
		Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
		ulong price = 0uL;
		ulong basePrice = 0uL;
		reward.Clear();
		PricesAndRewards.GetReward(gemPack, ref reward);
		_steamPurchaseManager.GetItemPrice(steamItems, out price, out basePrice);
		SteamShopItem steamShopItem = _gameSave.Steam.SteamShopItems.FirstOrDefault((SteamShopItem x) => x.SteamItemType == steamItems);
		item.Init(reward[CurrencyType.Gems].Format(), (float)steamShopItem.Price / 100f + " " + steamShopItem.Currency);
	}

	private void InitMetaGameplayItems()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.ScrollsSkills01, ref price);
		PricesAndRewards.GetReward(PurchaseManager.VirtualGoods.ScrollsSkills01, ref reward);
		scrollSkillsItem.Init(reward[CurrencyType.SkillScrolls].Format(), price[CurrencyType.Gems].Format(), _metaGameHelper.GetGems() >= price[CurrencyType.Gems]);
		price.Clear();
		reward.Clear();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.ScrollsHero01, ref price);
		PricesAndRewards.GetReward(PurchaseManager.VirtualGoods.ScrollsHero01, ref reward);
		scrollHeroItem.Init(reward[CurrencyType.HeroScrolls].Format(), price[CurrencyType.Gems].Format(), _metaGameHelper.GetGems() >= price[CurrencyType.Gems]);
		price.Clear();
		reward.Clear();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.ScrollsSkillsHero01, ref price);
		PricesAndRewards.GetReward(PurchaseManager.VirtualGoods.ScrollsSkillsHero01, ref reward);
		doubleScrollsItem.Init(reward[CurrencyType.SkillScrolls].Format(), reward[CurrencyType.HeroScrolls].Format(), price[CurrencyType.Gems].Format(), _metaGameHelper.GetGems() >= price[CurrencyType.Gems]);
		price.Clear();
		reward.Clear();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.EquipmentWarriorPack, ref price);
		equipmentWarriorItem.Init(string.Empty, price[CurrencyType.Gems].Format(), _metaGameHelper.GetGems() >= price[CurrencyType.Gems]);
		price.Clear();
		reward.Clear();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.EquipmentRangerPack, ref price);
		equipmentRangerItem.Init(string.Empty, price[CurrencyType.Gems].Format(), _metaGameHelper.GetGems() >= price[CurrencyType.Gems]);
		price.Clear();
		reward.Clear();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.EquipmentSaboteurPack, ref price);
		equipmentSaboteurItem.Init(string.Empty, price[CurrencyType.Gems].Format(), _metaGameHelper.GetGems() >= price[CurrencyType.Gems]);
	}

	private void InitManagersItems()
	{
		InitManagerItem(PurchaseManager.RealGoods.ManagerCaretaker, managerItem01);
		InitManagerItem(PurchaseManager.RealGoods.ManagerSecretary, managerItem02);
		InitManagerItem(PurchaseManager.RealGoods.ManagerFinancier, managerItem03);
		InitManagerItem(PurchaseManager.RealGoods.ManagerCommandor, managerItem04);
	}

	private void InitManagerItem(PurchaseManager.RealGoods manager, ShopItem item)
	{
		Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
		ulong price = 0uL;
		ulong basePrice = 0uL;
		reward.Clear();
		PricesAndRewards.GetReward(manager, ref reward);
		_steamPurchaseManager.GetItemPrice(SteamPurchaseManager.SteamItems.ManagerFinancier, out price, out basePrice);
		SteamShopItem steamShopItem = _gameSave.Steam.SteamShopItems.FirstOrDefault((SteamShopItem x) => x.SteamItemType == SteamPurchaseManager.SteamItems.ManagerFinancier);
		item.Init("", (float)steamShopItem.Price / 100f + " " + steamShopItem.Currency, isActive: true, _gameSave.SimpleValues.GetPurchaseState(manager));
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}

	public void OnCoin01_Click()
	{
		if (coinsItems[0].IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingCoinPacksFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.CoinsPack01);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
	}

	public void OnCoin02_Click()
	{
		if (coinsItems[1].IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingCoinPacksFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.CoinsPack02);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
	}

	public void OnCoin03_Click()
	{
		if (coinsItems[2].IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingCoinPacksFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.CoinsPack03);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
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

	public void OnScrollsSkills01_Click()
	{
		if (scrollSkillsItem.IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingScrollsSkillsFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.ScrollsSkills01);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
	}

	public void OnScrollsHero01_Click()
	{
		if (scrollHeroItem.IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingScrollsHeroFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.ScrollsHero01);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
	}

	public void OnScrollsSkillsAndHero01_Click()
	{
		if (doubleScrollsItem.IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingScrollsDoublePacksFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.ScrollsSkillsHero01);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
	}

	public void OnEquipmentWarrior_Click()
	{
		if (equipmentWarriorItem.IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingEquipmentPacksFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.EquipmentWarriorPack);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
	}

	public void OnEquipmentRanger_Click()
	{
		if (equipmentRangerItem.IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingEquipmentPacksFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.EquipmentRangerPack);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
	}

	public void OnEquipmentSaboteur_Click()
	{
		if (equipmentSaboteurItem.IsEnoughCurrency)
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingEquipmentPacksFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.EquipmentSaboteurPack);
		}
		else
		{
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localization.GetText("msg_error_no_gems"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
		}
	}

	public void OnManager01_Click()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingManagersFinished;
		_purchaseManager.OnPurchasingRealGoodsFinished += OnPurchasingManagersFinished;
		_steamPurchaseManager.PurchaseItem(40, _uiService);
	}

	public void OnManager02_Click()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingManagersFinished;
		_purchaseManager.OnPurchasingRealGoodsFinished += OnPurchasingManagersFinished;
		_steamPurchaseManager.PurchaseItem(50, _uiService);
	}

	public void OnManager03_Click()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingManagersFinished;
		_purchaseManager.OnPurchasingRealGoodsFinished += OnPurchasingManagersFinished;
		_steamPurchaseManager.PurchaseItem(60, _uiService);
	}

	public void OnManager04_Click()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingManagersFinished;
		_purchaseManager.OnPurchasingRealGoodsFinished += OnPurchasingManagersFinished;
		_steamPurchaseManager.PurchaseItem(70, _uiService);
	}

	private async void OnPurchasingCoinPacksFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnPurchasingCoinPacksFinished;
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			PricesAndRewards.GetReward(value, ref reward);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_metaGameHelper.AddCurrencies(reward.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.Coins, UnityEngine.Vector2.zero, "+" + reward[CurrencyType.Coins].Format());
		}
		InitCoinsItems();
		InitMetaGameplayItems();
	}

	private async void OnPurchasingRealGoodsFinished(PurchaseManager.RealGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingRealGoodsFinished;
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetReward(value, ref reward);
			_metaGameHelper.AddCurrencies(reward.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_popCurrencySpawner.CreateEffect(CurrencyType.Gems);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.Gems, UnityEngine.Vector2.zero, $"+{(int)reward[CurrencyType.Gems]}");
		}
		InitCoinsItems();
		InitMetaGameplayItems();
		InitManagersItems();
	}

	private async void OnPurchasingScrollsSkillsFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnPurchasingScrollsSkillsFinished;
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			PricesAndRewards.GetReward(value, ref reward);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_metaGameHelper.AddCurrencies(reward.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_popCurrencySpawner.CreateEffect(CurrencyType.SkillScrolls);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.SkillScrolls, UnityEngine.Vector2.zero, "+" + reward[CurrencyType.SkillScrolls].Format());
		}
		InitCoinsItems();
		InitMetaGameplayItems();
	}

	private async void OnPurchasingScrollsHeroFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnPurchasingScrollsHeroFinished;
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			PricesAndRewards.GetReward(value, ref reward);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_metaGameHelper.AddCurrencies(reward.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_popCurrencySpawner.CreateEffect(CurrencyType.HeroScrolls);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.HeroScrolls, UnityEngine.Vector2.zero, "+" + reward[CurrencyType.HeroScrolls].Format());
		}
		InitCoinsItems();
		InitMetaGameplayItems();
	}

	private async void OnPurchasingScrollsDoublePacksFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnPurchasingScrollsDoublePacksFinished;
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			PricesAndRewards.GetReward(value, ref reward);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_metaGameHelper.AddCurrencies(reward.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_popCurrencySpawner.CreateEffect(CurrencyType.SkillScrolls);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.SkillScrolls, UnityEngine.Vector2.zero, "+" + reward[CurrencyType.SkillScrolls].Format());
			await Task.Delay(500);
			_popCurrencySpawner.CreateEffect(CurrencyType.HeroScrolls);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.HeroScrolls, UnityEngine.Vector2.zero, "+" + reward[CurrencyType.HeroScrolls].Format());
		}
		InitCoinsItems();
		InitMetaGameplayItems();
	}

	private async void OnPurchasingEquipmentPacksFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnPurchasingEquipmentPacksFinished;
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			Dictionary<string, GameItemInfo> allItemInfos = _configManager.GetItemsConfig().AllItemInfos;
			GameItemHeroClass heroClass = value switch
			{
				PurchaseManager.VirtualGoods.EquipmentWarriorPack => GameItemHeroClass.Knight, 
				PurchaseManager.VirtualGoods.EquipmentRangerPack => GameItemHeroClass.Ranger, 
				PurchaseManager.VirtualGoods.EquipmentSaboteurPack => GameItemHeroClass.Saboteur, 
				_ => throw new NotImplementedException(), 
			};
			HeroEquipmentSlot[] array = new HeroEquipmentSlot[5]
			{
				new HeroEquipmentSlot(GameItemPartId.head),
				new HeroEquipmentSlot(GameItemPartId.body),
				new HeroEquipmentSlot(GameItemPartId.feet),
				new HeroEquipmentSlot(GameItemPartId.left_hand),
				new HeroEquipmentSlot(GameItemPartId.right_hand)
			};
			for (int num = 0; num < array.Length; num++)
			{
				GameItemPartId partId = array[num].partId;
				IEnumerable<KeyValuePair<string, GameItemInfo>> source = allItemInfos.Where((KeyValuePair<string, GameItemInfo> x) => x.Value.HeroClass == heroClass && x.Value.PartId == partId && x.Value.Level <= _tavernLogic.MaxEquipmentLevel());
				int maxSuitEquipmentItems = source.Select((KeyValuePair<string, GameItemInfo> x) => x.Value.Level).Max();
				string key = source.First((KeyValuePair<string, GameItemInfo> x) => x.Value.Level == maxSuitEquipmentItems).Key;
				array[num].itemUUID = key;
			}
			List<GameItem> list = new List<GameItem>();
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				GameItem gameItem = _metaGameHelper.AddEquipmentItem(array[num2].itemUUID);
				list.Add((GameItem)gameItem.Clone());
			}
			MetaQuestRewardPanel panel = _uiService.GetPanel<MetaQuestRewardPanel>();
			panel.SetClaimButtonActive(active: true);
			panel.SetReward(list);
			_uiService.PushPanel<MetaQuestRewardPanel>();
		}
		InitCoinsItems();
		InitMetaGameplayItems();
	}

	private async void OnPurchasingManagersFinished(PurchaseManager.RealGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingManagersFinished;
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess && value == PurchaseManager.RealGoods.ManagerFinancier)
		{
			_configManager.LoadConfigs(2);
		}
		InitCoinsItems();
		InitMetaGameplayItems();
		InitManagersItems();
	}

	private void OnDisable()
	{
		_purchaseManager.OnPurchasingRealGoodsFinished -= OnPurchasingRealGoodsFinished;
	}
}
