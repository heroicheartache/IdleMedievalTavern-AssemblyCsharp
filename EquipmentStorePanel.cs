using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class EquipmentStorePanel : UIPanel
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
	private Button handsPartButton;

	[SerializeField]
	private Button legsPartButton;

	[SerializeField]
	private Button feetPartButton;

	[SerializeField]
	private Button weaponPartButton;

	[SerializeField]
	private Button artefactsPartButton;

	[SerializeField]
	private Button prevButton;

	[SerializeField]
	private Button nextButton;

	[SerializeField]
	private EquipmentStorePanelPageButton pageButtonTemplate;

	[SerializeField]
	private Transform pageButtonContent;

	[SerializeField]
	private int maxPageButtons;

	[SerializeField]
	private EquipmentStorePanelItem itemTemplate;

	[SerializeField]
	private Transform itemContent;

	[SerializeField]
	private Button traderButton;

	private SignalBus _signalBus;

	private ConfigManager _configManager;

	private ResourceLoader _resourceLoader;

	private MetaGameHelper _metaGameHelper;

	private LocalizationManager _localizationManager;

	private CustomHeroService _customHeroService;

	private HeroEquipmentService _heroEquipmentService;

	private EquipmentStorePanelHeroClassType _selectedClass;

	private EquipmentStorePanelItemPartType _selectedItemPartId;

	private int _selectedPage;

	private int _countPages;

	private List<EquipmentStorePanelItem> _items;

	private List<EquipmentStorePanelPageButton> _pageButtons;

	private List<GameItem> _cachedItems;

	[Inject]
	public void Construct(SignalBus signalBus, ConfigManager configManager, ResourceLoader resourceLoader, MetaGameHelper metaGameHelper, LocalizationManager localizationManager, CustomHeroService customHeroService, HeroEquipmentService heroEquipmentService)
	{
		_signalBus = signalBus;
		_configManager = configManager;
		_resourceLoader = resourceLoader;
		_metaGameHelper = metaGameHelper;
		_localizationManager = localizationManager;
		_customHeroService = customHeroService;
		_heroEquipmentService = heroEquipmentService;
		_signalBus.Subscribe<SignalGameItemsChanged>(SignalGameItemsChanged);
	}

	private void SignalGameItemsChanged()
	{
		UpdateView(forceUpdate: true);
	}

	private void Start()
	{
		pageButtonTemplate.gameObject.SetActive(value: false);
		itemTemplate.gameObject.SetActive(value: false);
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		allClassesButton.onClick.AddListener(OnButtonAllClassesClick);
		warriorClassButton.onClick.AddListener(OnButtonWarriorClassClick);
		rangerClassButton.onClick.AddListener(OnButtonRangerClassClick);
		saboteurClassButton.onClick.AddListener(OnButtonSaboteurClassClick);
		allPartsButton.onClick.AddListener(OnButtonAllPartsClassClick);
		headPartButton.onClick.AddListener(OnButtonHeadPartClassClick);
		bodyPartButton.onClick.AddListener(OnButtonBodyPartClassClick);
		handsPartButton.onClick.AddListener(OnButtonHandsPartClassClick);
		legsPartButton.onClick.AddListener(OnButtonLegsPartClassClick);
		feetPartButton.onClick.AddListener(OnButtonFeetPartClassClick);
		weaponPartButton.onClick.AddListener(OnButtonWeaponPartClassClick);
		artefactsPartButton.onClick.AddListener(OnButtonArtefactsPartClassClick);
		prevButton.onClick.AddListener(OnButtonPrevButtonClick);
		nextButton.onClick.AddListener(OnButtonNextButtonClick);
		traderButton.onClick.AddListener(OnButtonTraderClick);
	}

	public override void Show()
	{
		base.Show();
		_selectedClass = EquipmentStorePanelHeroClassType.All;
		_selectedItemPartId = EquipmentStorePanelItemPartType.All;
		_selectedPage = 1;
		UpdateView(forceUpdate: true);
		_signalBus.Fire<SignalOpenEquipmentStorePanel>();
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire<SignalCloseEquipmentStorePanel>();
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
		List<GameItem> filteredItems = GetFilteredItems();
		UpdateCategoryButtons();
		UpdateItemsContent(filteredItems);
		UpdatePageButtons(filteredItems);
	}

	private void UpdateCategoryButtons()
	{
		allClassesButton.GetComponent<Image>().sprite = ((_selectedClass == EquipmentStorePanelHeroClassType.All) ? creamButtonSprite : blueButtonSprite);
		allClassesButton.spriteState = ((_selectedClass == EquipmentStorePanelHeroClassType.All) ? GetActiveSpriteState() : GetInactiveSpriteState());
		warriorClassButton.GetComponent<Image>().sprite = ((_selectedClass == EquipmentStorePanelHeroClassType.Warrior) ? creamButtonSprite : blueButtonSprite);
		warriorClassButton.spriteState = ((_selectedClass == EquipmentStorePanelHeroClassType.Warrior) ? GetActiveSpriteState() : GetInactiveSpriteState());
		rangerClassButton.GetComponent<Image>().sprite = ((_selectedClass == EquipmentStorePanelHeroClassType.Ranger) ? creamButtonSprite : blueButtonSprite);
		rangerClassButton.spriteState = ((_selectedClass == EquipmentStorePanelHeroClassType.Ranger) ? GetActiveSpriteState() : GetInactiveSpriteState());
		saboteurClassButton.GetComponent<Image>().sprite = ((_selectedClass == EquipmentStorePanelHeroClassType.Saboteur) ? creamButtonSprite : blueButtonSprite);
		saboteurClassButton.spriteState = ((_selectedClass == EquipmentStorePanelHeroClassType.Saboteur) ? GetActiveSpriteState() : GetInactiveSpriteState());
		allPartsButton.GetComponent<Image>().sprite = ((_selectedItemPartId == EquipmentStorePanelItemPartType.All) ? creamButtonSprite : blueButtonSprite);
		allPartsButton.spriteState = ((_selectedItemPartId == EquipmentStorePanelItemPartType.All) ? GetActiveSpriteState() : GetInactiveSpriteState());
		headPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Head) ? creamButtonSprite : blueButtonSprite);
		headPartButton.spriteState = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Head) ? GetActiveSpriteState() : GetInactiveSpriteState());
		bodyPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Body) ? creamButtonSprite : blueButtonSprite);
		bodyPartButton.spriteState = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Body) ? GetActiveSpriteState() : GetInactiveSpriteState());
		handsPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Hands) ? creamButtonSprite : blueButtonSprite);
		handsPartButton.spriteState = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Hands) ? GetActiveSpriteState() : GetInactiveSpriteState());
		legsPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Legs) ? creamButtonSprite : blueButtonSprite);
		legsPartButton.spriteState = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Legs) ? GetActiveSpriteState() : GetInactiveSpriteState());
		feetPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Feet) ? creamButtonSprite : blueButtonSprite);
		feetPartButton.spriteState = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Feet) ? GetActiveSpriteState() : GetInactiveSpriteState());
		weaponPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Weapon) ? creamButtonSprite : blueButtonSprite);
		weaponPartButton.spriteState = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Weapon) ? GetActiveSpriteState() : GetInactiveSpriteState());
		artefactsPartButton.GetComponent<Image>().sprite = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Artefacts) ? creamButtonSprite : blueButtonSprite);
		artefactsPartButton.spriteState = ((_selectedItemPartId == EquipmentStorePanelItemPartType.Artefacts) ? GetActiveSpriteState() : GetInactiveSpriteState());
	}

	private void UpdateItemsContent(List<GameItem> filteredItems)
	{
		List<CustomHero> list = _customHeroService.GetList();
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		if (_items != null)
		{
			foreach (EquipmentStorePanelItem item in _items)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_items = null;
		}
		_items = new List<EquipmentStorePanelItem>();
		int num = CalculateMaxItemsOnPage();
		int num2 = (_selectedPage - 1) * num;
		int num3 = 0;
		foreach (GameItem filteredItem in filteredItems)
		{
			if (num3 < num2)
			{
				num3++;
				continue;
			}
			if (_items.Count >= num)
			{
				break;
			}
			BigInteger quantity = filteredItem.quantity - _heroEquipmentService.GetCountUsedEquipment(filteredItem.uuid, list);
			EquipmentStorePanelItem equipmentStorePanelItem = UnityEngine.Object.Instantiate(itemTemplate, itemContent);
			equipmentStorePanelItem.gameObject.SetActive(value: true);
			if (IsCurrencyItem(filteredItem))
			{
				Sprite currencySprite = _resourceLoader.GetCurrencySprite(CurrencyTypeUtils.GetGameCurrency(filteredItem.itemId));
				equipmentStorePanelItem.UpdateView(GameItemRarity.Common, currencySprite, quantity);
			}
			else
			{
				string itemId = filteredItem.itemId;
				GameItemRarity rarity = itemsConfig.AllItemInfos[itemId].Rarity;
				Sprite itemSprite = _resourceLoader.GetItemSprite(itemsConfig.AllItemInfos[itemId].Image, itemsConfig.AllItemInfos[itemId]);
				if (IsEquipmentItem(filteredItem))
				{
					Sprite gameItemHeroClassIconSprite = _resourceLoader.GetGameItemHeroClassIconSprite(itemsConfig.AllItemInfos[itemId].HeroClass);
					GameItemHeroClass heroClass = itemsConfig.AllItemInfos[itemId].HeroClass;
					int level = itemsConfig.AllItemInfos[itemId].Level;
					int subLevel = itemsConfig.AllItemInfos[itemId].SubLevel;
					int power = itemsConfig.AllItemInfos[itemId].Power;
					equipmentStorePanelItem.UpdateAsClothesView(rarity, itemSprite, quantity, power, heroClass, gameItemHeroClassIconSprite, level, subLevel);
				}
				else
				{
					equipmentStorePanelItem.UpdateView(rarity, itemSprite, quantity);
				}
			}
			equipmentStorePanelItem.SetItem(filteredItem);
			equipmentStorePanelItem.OnItemButtonClick += OnItemButtonClick;
			_items.Add(equipmentStorePanelItem);
			num3++;
		}
	}

	private void UpdatePageButtons(List<GameItem> filteredItems)
	{
		if (_pageButtons != null)
		{
			foreach (EquipmentStorePanelPageButton pageButton in _pageButtons)
			{
				UnityEngine.Object.Destroy(pageButton.gameObject);
			}
			_pageButtons = null;
		}
		_pageButtons = new List<EquipmentStorePanelPageButton>();
		List<int> list = new List<int>();
		int num = CalculateMaxItemsOnPage();
		_countPages = Mathf.Max(Mathf.CeilToInt((float)filteredItems.Count / (float)num), 1);
		int num2 = _selectedPage - 1;
		int num3 = Mathf.Min(_countPages, (maxPageButtons % 2 == 0) ? (maxPageButtons + 1) : maxPageButtons);
		int num4 = 0;
		int num5 = 0;
		int num6 = num3 - 1;
		bool flag = false;
		while (num6 > 0)
		{
			if (flag)
			{
				if (num2 + num5 + 1 < _countPages)
				{
					num5++;
					num6--;
				}
			}
			else if (num2 - num4 - 1 >= 0)
			{
				num4++;
				num6--;
			}
			flag = !flag;
		}
		for (int i = num2 - num4; i <= num2 + num5; i++)
		{
			list.Add(i);
		}
		if (list.Count > 0 && list[0] != 0)
		{
			list[0] = 0;
		}
		if (list.Count > 0 && list[^1] != 0)
		{
			list[^1] = _countPages - 1;
		}
		if (list.Count == 0)
		{
			list.Add(0);
		}
		foreach (int item in list)
		{
			EquipmentStorePanelPageButton equipmentStorePanelPageButton = UnityEngine.Object.Instantiate(pageButtonTemplate, pageButtonContent);
			equipmentStorePanelPageButton.gameObject.SetActive(value: true);
			equipmentStorePanelPageButton.Init(item + 1);
			equipmentStorePanelPageButton.OnPageButtonClick += OnPageButtonClick;
			_pageButtons.Add(equipmentStorePanelPageButton);
		}
		for (int j = 0; j < _pageButtons.Count; j++)
		{
			Button component = _pageButtons[j].GetComponent<Button>();
			component.GetComponent<Image>().sprite = ((_pageButtons[j].PageNumber == _selectedPage) ? creamButtonSprite : blueButtonSprite);
			component.spriteState = ((_pageButtons[j].PageNumber == _selectedPage) ? GetActiveSpriteState() : GetInactiveSpriteState());
		}
	}

	private bool IsCurrencyItem(GameItem item)
	{
		return CurrencyTypeUtils.IsCurrencyName(item.itemId);
	}

	private bool IsEquipmentItem(GameItem item)
	{
		GameItemInfo gameItemInfo = _configManager.GetItemsConfig().AllItemInfos[item.itemId];
		if (gameItemInfo.PartId != GameItemPartId.head && gameItemInfo.PartId != GameItemPartId.body && gameItemInfo.PartId != GameItemPartId.hands && gameItemInfo.PartId != GameItemPartId.legs && gameItemInfo.PartId != GameItemPartId.feet && gameItemInfo.PartId != GameItemPartId.left_hand)
		{
			return gameItemInfo.PartId == GameItemPartId.right_hand;
		}
		return true;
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
		if (_selectedClass != EquipmentStorePanelHeroClassType.All)
		{
			_selectedClass = EquipmentStorePanelHeroClassType.All;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonWarriorClassClick()
	{
		if (_selectedClass != EquipmentStorePanelHeroClassType.Warrior)
		{
			_selectedClass = EquipmentStorePanelHeroClassType.Warrior;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonRangerClassClick()
	{
		if (_selectedClass != EquipmentStorePanelHeroClassType.Ranger)
		{
			_selectedClass = EquipmentStorePanelHeroClassType.Ranger;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonSaboteurClassClick()
	{
		if (_selectedClass != EquipmentStorePanelHeroClassType.Saboteur)
		{
			_selectedClass = EquipmentStorePanelHeroClassType.Saboteur;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonAllPartsClassClick()
	{
		if (_selectedItemPartId != EquipmentStorePanelItemPartType.All)
		{
			_selectedItemPartId = EquipmentStorePanelItemPartType.All;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonHeadPartClassClick()
	{
		if (_selectedItemPartId != EquipmentStorePanelItemPartType.Head)
		{
			_selectedItemPartId = EquipmentStorePanelItemPartType.Head;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonBodyPartClassClick()
	{
		if (_selectedItemPartId != EquipmentStorePanelItemPartType.Body)
		{
			_selectedItemPartId = EquipmentStorePanelItemPartType.Body;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonHandsPartClassClick()
	{
		if (_selectedItemPartId != EquipmentStorePanelItemPartType.Hands)
		{
			_selectedItemPartId = EquipmentStorePanelItemPartType.Hands;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonLegsPartClassClick()
	{
		if (_selectedItemPartId != EquipmentStorePanelItemPartType.Legs)
		{
			_selectedItemPartId = EquipmentStorePanelItemPartType.Legs;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonFeetPartClassClick()
	{
		if (_selectedItemPartId != EquipmentStorePanelItemPartType.Feet)
		{
			_selectedItemPartId = EquipmentStorePanelItemPartType.Feet;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonWeaponPartClassClick()
	{
		if (_selectedItemPartId != EquipmentStorePanelItemPartType.Weapon)
		{
			_selectedItemPartId = EquipmentStorePanelItemPartType.Weapon;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonArtefactsPartClassClick()
	{
		if (_selectedItemPartId != EquipmentStorePanelItemPartType.Artefacts)
		{
			_selectedItemPartId = EquipmentStorePanelItemPartType.Artefacts;
			_selectedPage = 1;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnItemButtonClick(EquipmentStorePanelItem viewItem)
	{
		GameItem item = viewItem.Item;
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		if (IsCurrencyItem(item))
		{
			SimpleItemInfoPanel panel = _uiService.GetPanel<SimpleItemInfoPanel>();
			GameItemRarity rarity = GameItemRarity.Common;
			Sprite currencySprite = _resourceLoader.GetCurrencySprite(CurrencyTypeUtils.GetGameCurrency(item.itemId));
			string text = _localizationManager.GetText(CurrencyTypeUtils.GetGameCurrency(item.itemId).GetLocalizedNameKey());
			string text2 = _localizationManager.GetText(CurrencyTypeUtils.GetGameCurrency(item.itemId).GetLocalizedDescKey());
			panel.UpdateView(rarity, currencySprite, text, text2);
			_uiService.PushPanel<SimpleItemInfoPanel>();
		}
		else if (IsEquipmentItem(item))
		{
			_uiService.GetPanel<EquipmentInfoPanel>().Init(null, (GameItemEquipment)item, putOnButtonEnabled: false, takeOffButtonEnabled: false, addButtonEnabled: false, removeButtonEnabled: false, changeButtonEnabled: false, getButtonEnabled: false, closePanelButtonEnabled: true);
			_uiService.PushPanel<EquipmentInfoPanel>();
		}
		else
		{
			SimpleItemInfoPanel panel2 = _uiService.GetPanel<SimpleItemInfoPanel>();
			string itemId = item.itemId;
			GameItemRarity rarity2 = itemsConfig.AllItemInfos[itemId].Rarity;
			Sprite itemSprite = _resourceLoader.GetItemSprite(itemsConfig.AllItemInfos[itemId].Image, itemsConfig.AllItemInfos[itemId]);
			string text3 = _localizationManager.GetText(itemsConfig.AllItemInfos[itemId].Title);
			string text4 = _localizationManager.GetText(itemsConfig.AllItemInfos[itemId].Text);
			panel2.UpdateView(rarity2, itemSprite, text3, text4);
			_uiService.PushPanel<SimpleItemInfoPanel>();
		}
	}

	private void OnPageButtonClick(EquipmentStorePanelPageButton button)
	{
		if (_selectedPage != button.PageNumber)
		{
			_selectedPage = button.PageNumber;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonPrevButtonClick()
	{
		int num = Mathf.Clamp(_selectedPage - 1, 1, _countPages);
		if (_selectedPage != num)
		{
			_selectedPage = num;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonNextButtonClick()
	{
		int num = Mathf.Clamp(_selectedPage + 1, 1, _countPages);
		if (_selectedPage != num)
		{
			_selectedPage = num;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonTraderClick()
	{
		_uiService.PushPanel<TraderPanel>();
	}

	private List<GameItem> GetFilteredItems()
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		List<GameItem> cachedItems = _cachedItems;
		List<GameItem> list = new List<GameItem>();
		List<CustomHero> list2 = _customHeroService.GetList();
		foreach (GameItem item in cachedItems)
		{
			if (IsCurrencyItem(item))
			{
				if (_selectedItemPartId == EquipmentStorePanelItemPartType.All || _selectedItemPartId == EquipmentStorePanelItemPartType.Artefacts)
				{
					list.Add(item);
				}
			}
			else if (!(_heroEquipmentService.GetCountUnusedEquipment(item.uuid, list2) == 0L))
			{
				string itemId = item.itemId;
				GameItemInfo gameItemInfo = itemsConfig.AllItemInfos[itemId];
				if (IsHeroClassEquals(_selectedClass, gameItemInfo.HeroClass) && IsItemPartEquals(_selectedItemPartId, gameItemInfo.PartId))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private int CalculateMaxItemsOnPage()
	{
		RectTransform component = itemContent.GetComponent<RectTransform>();
		GridLayoutGroup component2 = itemContent.GetComponent<GridLayoutGroup>();
		float width = component.rect.width;
		float height = component.rect.height;
		UnityEngine.Vector2 cellSize = component2.cellSize;
		UnityEngine.Vector2 spacing = component2.spacing;
		RectOffset padding = component2.padding;
		width -= (float)padding.horizontal;
		height -= (float)padding.vertical;
		int num = 0;
		int num2 = 0;
		float num3 = 0f;
		while (num3 < width && !(num3 + cellSize.x >= width))
		{
			num++;
			num3 += spacing.x;
			num3 += cellSize.x;
		}
		float num4 = 0f;
		while (num4 < height && !(num4 + cellSize.y >= height))
		{
			num2++;
			num4 += spacing.y;
			num4 += cellSize.y;
		}
		return num * num2;
	}

	private bool IsHeroClassEquals(EquipmentStorePanelHeroClassType a, GameItemHeroClass b)
	{
		return a switch
		{
			EquipmentStorePanelHeroClassType.All => true, 
			EquipmentStorePanelHeroClassType.Warrior => b == GameItemHeroClass.Knight, 
			EquipmentStorePanelHeroClassType.Ranger => b == GameItemHeroClass.Ranger, 
			EquipmentStorePanelHeroClassType.Saboteur => b == GameItemHeroClass.Saboteur, 
			_ => throw new NotImplementedException(), 
		};
	}

	private bool IsItemPartEquals(EquipmentStorePanelItemPartType a, GameItemPartId b)
	{
		return a switch
		{
			EquipmentStorePanelItemPartType.All => true, 
			EquipmentStorePanelItemPartType.Head => b == GameItemPartId.head, 
			EquipmentStorePanelItemPartType.Body => b == GameItemPartId.body, 
			EquipmentStorePanelItemPartType.Hands => b == GameItemPartId.hands, 
			EquipmentStorePanelItemPartType.Legs => b == GameItemPartId.legs, 
			EquipmentStorePanelItemPartType.Feet => b == GameItemPartId.feet, 
			EquipmentStorePanelItemPartType.Weapon => b == GameItemPartId.left_hand || b == GameItemPartId.right_hand, 
			EquipmentStorePanelItemPartType.Artefacts => b == GameItemPartId.artefact, 
			_ => throw new NotImplementedException(), 
		};
	}

	private SpriteState GetActiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = creamButtonSprite,
			pressedSprite = creamAButtonSprite,
			selectedSprite = creamButtonSprite,
			disabledSprite = allClassesButton.spriteState.disabledSprite
		};
	}

	private SpriteState GetInactiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = blueButtonSprite,
			pressedSprite = blueAButtonSprite,
			selectedSprite = blueButtonSprite,
			disabledSprite = allClassesButton.spriteState.disabledSprite
		};
	}
}
