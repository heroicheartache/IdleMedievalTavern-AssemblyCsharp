using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ModestTree;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ChangeEquipmentStorePanel : UIPanel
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
	private Sprite greyButtonSprite;

	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private Button prevButton;

	[SerializeField]
	private Button nextButton;

	[SerializeField]
	private ChangeEquipmentStorePanelPageButton pageButtonTemplate;

	[SerializeField]
	private Transform pageButtonContent;

	[SerializeField]
	private int maxPageButtons;

	[SerializeField]
	private ChangeEquipmentStorePanelItem itemTemplate;

	[SerializeField]
	private Transform itemContent;

	[SerializeField]
	private Button traderButton;

	private SignalBus _signalBus;

	private ConfigManager _configManager;

	private ResourceLoader _resourceLoader;

	private MetaGameHelper _metaGameHelper;

	private CustomHeroService _customHeroService;

	private HeroEquipmentService _heroEquipmentService;

	private CustomHero _selectedHero;

	private HeroEquipmentSlot _selectedSlot;

	private int _selectedPage;

	private int _countPages;

	private List<ChangeEquipmentStorePanelItem> _items;

	private List<ChangeEquipmentStorePanelPageButton> _pageButtons;

	private List<GameItem> _cachedItems;

	[Inject]
	public void Construct(SignalBus signalBus, ConfigManager configManager, ResourceLoader resourceLoader, MetaGameHelper metaGameHelper, CustomHeroService customHeroService, HeroEquipmentService heroEquipmentService)
	{
		_signalBus = signalBus;
		_configManager = configManager;
		_resourceLoader = resourceLoader;
		_metaGameHelper = metaGameHelper;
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
		prevButton.onClick.AddListener(OnButtonPrevButtonClick);
		nextButton.onClick.AddListener(OnButtonNextButtonClick);
		traderButton.onClick.AddListener(OnButtonTraderClick);
	}

	public override void Show()
	{
		base.Show();
		_selectedPage = 1;
		UpdateView(forceUpdate: true);
		_signalBus.Fire<SignalOpenChangeEquipmentStorePanel>();
		_signalBus.Fire<SignalScrollsCurrenciesHide>();
	}

	public override void Hide()
	{
		base.Hide();
		_selectedHero = null;
		_selectedSlot = null;
		_selectedPage = 0;
		_countPages = 0;
		_signalBus.Fire<SignalScrollsCurrenciesRestore>();
	}

	public void Init(CustomHero customHero, HeroEquipmentSlot slot)
	{
		_selectedHero = customHero;
		_selectedSlot = slot;
	}

	private void UpdateView(bool forceUpdate)
	{
		if (_selectedHero == null || _selectedSlot == null)
		{
			return;
		}
		if (forceUpdate || _cachedItems == null)
		{
			_cachedItems = (from x in _metaGameHelper.GetItems()
				select x.Value).ToList();
			GameItemComparer comparer = new GameItemComparer(_configManager.GetItemsConfig().AllItemInfos);
			_cachedItems.Sort(comparer);
			_cachedItems.Reverse();
		}
		List<GameItem> filteredItems = GetFilteredItems();
		UpdateItemsContent(filteredItems);
		UpdatePageButtons(filteredItems);
	}

	private void UpdateItemsContent(List<GameItem> filteredItems)
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		if (_items != null)
		{
			foreach (ChangeEquipmentStorePanelItem item in _items)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_items = null;
		}
		_items = new List<ChangeEquipmentStorePanelItem>();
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
			BigInteger quantity = filteredItem.quantity;
			string itemId = filteredItem.itemId;
			BigInteger power = itemsConfig.AllItemInfos[itemId].Power;
			GameItemRarity rarity = itemsConfig.AllItemInfos[itemId].Rarity;
			Sprite itemSprite = _resourceLoader.GetItemSprite(itemsConfig.AllItemInfos[itemId].Image, itemsConfig.AllItemInfos[itemId]);
			GameItemHeroClass heroClass = itemsConfig.AllItemInfos[itemId].HeroClass;
			Sprite gameItemHeroClassIconSprite = _resourceLoader.GetGameItemHeroClassIconSprite(heroClass);
			int level = itemsConfig.AllItemInfos[itemId].Level;
			int subLevel = itemsConfig.AllItemInfos[itemId].SubLevel;
			Dictionary<string, GameItem> items = _metaGameHelper.GetItems();
			GameItemEquipment gameItemEquipment = (GameItemEquipment)((!string.IsNullOrEmpty(_selectedSlot.itemUUID)) ? items[_selectedSlot.itemUUID] : null);
			BigInteger prevPower = ((gameItemEquipment != null) ? itemsConfig.AllItemInfos[gameItemEquipment.itemId].Power : 0);
			ChangeEquipmentStorePanelItem changeEquipmentStorePanelItem = UnityEngine.Object.Instantiate(itemTemplate, itemContent);
			changeEquipmentStorePanelItem.gameObject.SetActive(value: true);
			changeEquipmentStorePanelItem.SetItem(filteredItem);
			changeEquipmentStorePanelItem.UpdateView(rarity, itemSprite, quantity, power, prevPower, gameItemHeroClassIconSprite, heroClass, level, subLevel);
			changeEquipmentStorePanelItem.OnItemButtonClick += OnItemButtonClick;
			_items.Add(changeEquipmentStorePanelItem);
			num3++;
		}
	}

	private void UpdatePageButtons(List<GameItem> filteredItems)
	{
		if (_pageButtons != null)
		{
			foreach (ChangeEquipmentStorePanelPageButton pageButton in _pageButtons)
			{
				UnityEngine.Object.Destroy(pageButton.gameObject);
			}
			_pageButtons = null;
		}
		_pageButtons = new List<ChangeEquipmentStorePanelPageButton>();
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
			ChangeEquipmentStorePanelPageButton changeEquipmentStorePanelPageButton = UnityEngine.Object.Instantiate(pageButtonTemplate, pageButtonContent);
			changeEquipmentStorePanelPageButton.gameObject.SetActive(value: true);
			changeEquipmentStorePanelPageButton.Init(item + 1);
			changeEquipmentStorePanelPageButton.OnPageButtonClick += OnPageButtonClick;
			_pageButtons.Add(changeEquipmentStorePanelPageButton);
		}
		for (int j = 0; j < _pageButtons.Count; j++)
		{
			Button component = _pageButtons[j].GetComponent<Button>();
			component.GetComponent<Image>().sprite = ((_pageButtons[j].PageNumber == _selectedPage) ? creamButtonSprite : blueButtonSprite);
			component.spriteState = ((_pageButtons[j].PageNumber == _selectedPage) ? GetActiveSpriteState() : GetInactiveSpriteState());
		}
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}

	private void OnItemButtonClick(ChangeEquipmentStorePanelItem viewItem)
	{
		Dictionary<string, GameItem> items = _metaGameHelper.GetItems();
		GameItemEquipment gameItemEquipment = (GameItemEquipment)((!string.IsNullOrEmpty(_selectedSlot.itemUUID)) ? items[_selectedSlot.itemUUID] : null);
		GameItemEquipment rightItem = (GameItemEquipment)viewItem.Item;
		EquipmentInfoPanel panel = _uiService.GetPanel<EquipmentInfoPanel>();
		panel.OnPutOnButtonClick = OnAddButtonClick;
		panel.OnChangeButtonClick = OnChangeButtonClick;
		panel.Init(gameItemEquipment, rightItem, gameItemEquipment == null, takeOffButtonEnabled: false, addButtonEnabled: false, removeButtonEnabled: false, gameItemEquipment != null, getButtonEnabled: false, closePanelButtonEnabled: true);
		_uiService.PushPanel<EquipmentInfoPanel>();
	}

	private void OnAddButtonClick(GameItem newItem)
	{
		int slotIndex = MiscExtensions.IndexOf(_selectedHero.characteristics.equipmentSlots, _selectedSlot);
		_heroEquipmentService.ChangeEquipment(_selectedHero, slotIndex, (GameItemEquipment)newItem);
		_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
		_uiService.HidePanelBypassStack<ChangeEquipmentStorePanel>();
	}

	private void OnChangeButtonClick(GameItem newItem)
	{
		int slotIndex = MiscExtensions.IndexOf(_selectedHero.characteristics.equipmentSlots, _selectedSlot);
		_heroEquipmentService.ChangeEquipment(_selectedHero, slotIndex, (GameItemEquipment)newItem);
		_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
		_uiService.HidePanelBypassStack<ChangeEquipmentStorePanel>();
	}

	private void OnPageButtonClick(ChangeEquipmentStorePanelPageButton button)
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
		_uiService.GetPanel<TraderPanel>().SetFilter(_selectedHero.characteristics.heroClass, _selectedSlot.partId);
	}

	private List<GameItem> GetFilteredItems()
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		List<GameItem> cachedItems = _cachedItems;
		List<GameItem> list = new List<GameItem>();
		List<CustomHero> list2 = _customHeroService.GetList();
		foreach (GameItem item in cachedItems)
		{
			if (!(_heroEquipmentService.GetCountUnusedEquipment(item.uuid, list2) == 0L))
			{
				string itemId = item.itemId;
				GameItemInfo gameItemInfo = itemsConfig.AllItemInfos[itemId];
				if (IsHeroClassEquals(_selectedHero.characteristics.heroClass, gameItemInfo.HeroClass) && _selectedSlot.partId == gameItemInfo.PartId)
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

	private bool IsHeroClassEquals(HeroClassType a, GameItemHeroClass b)
	{
		return a switch
		{
			HeroClassType.Knight => b == GameItemHeroClass.Knight, 
			HeroClassType.Ranger => b == GameItemHeroClass.Ranger, 
			HeroClassType.Saboteur => b == GameItemHeroClass.Saboteur, 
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
			disabledSprite = greyButtonSprite
		};
	}

	private SpriteState GetInactiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = blueButtonSprite,
			pressedSprite = blueAButtonSprite,
			selectedSprite = blueButtonSprite,
			disabledSprite = greyButtonSprite
		};
	}
}
