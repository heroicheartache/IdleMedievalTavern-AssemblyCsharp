using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace HitTheKnife;

public class KnifeMinigameRewardPanel : UIPanel
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private CurrencyItem currencyRewardItemTemplate;

	[SerializeField]
	private Transform currencyRewardParent;

	[SerializeField]
	private EquipmentStorePanelItem itemRewardTemplate;

	[SerializeField]
	private Transform itemRewardParent;

	[SerializeField]
	private GameObject claimButtonGO;

	[SerializeField]
	private Button claimButton;

	private SignalBus _signalBus;

	private ConfigManager _configManager;

	private ResourceLoader _resourceLoader;

	private LocalizationManager _localizationManager;

	protected List<(CurrencyType, BigInteger)> CurrencyRewards;

	protected List<GameItem> ItemRewards;

	private List<CurrencyItem> _currencyItems;

	private List<EquipmentStorePanelItem> _items;

	[Inject]
	public void Construct(SignalBus signalBus, ConfigManager configManager, ResourceLoader resourceLoader, LocalizationManager localizationManager)
	{
		_signalBus = signalBus;
		_configManager = configManager;
		_resourceLoader = resourceLoader;
		_localizationManager = localizationManager;
	}

	public override void Show()
	{
		base.Show();
		UpdateView();
		_signalBus.Fire<SignalOpenMetaQuestRewardPanel>();
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire<SignalCloseMetaQuestRewardPanel>();
	}

	protected virtual void Start()
	{
		currencyRewardItemTemplate.gameObject.SetActive(value: false);
		itemRewardTemplate.gameObject.SetActive(value: false);
		closeButton.onClick.AddListener(OnButtonCloseClick);
		claimButton.onClick.AddListener(OnButtonClaimClick);
	}

	public void SetClaimButtonActive(bool active)
	{
		claimButtonGO.SetActive(active);
	}

	public void SetReward(List<string> items, List<(CurrencyType, BigInteger)> currency)
	{
		CurrencyRewards = new List<(CurrencyType, BigInteger)>();
		if (currency == null)
		{
			ItemRewards = new List<GameItem>();
			CurrencyRewards = new List<(CurrencyType, BigInteger)>();
			{
				foreach (string item in items)
				{
					ItemRewards.Add(new GameItemEquipment(item, 1));
				}
				return;
			}
		}
		if (currency[0].Item1 == CurrencyType.HeroScrolls)
		{
			CurrencyRewards.Add((CurrencyType.HeroScrolls, currency[0].Item2));
		}
		if (currency[0].Item1 == CurrencyType.SkillScrolls)
		{
			CurrencyRewards.Add((CurrencyType.SkillScrolls, currency[0].Item2));
		}
		CurrencyRewards = currency;
		ItemRewards = new List<GameItem>();
	}

	private void UpdateView()
	{
		ResetView();
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		foreach (var currencyReward in CurrencyRewards)
		{
			CurrencyItem currencyItem = Object.Instantiate(currencyRewardItemTemplate, currencyRewardParent);
			currencyItem.gameObject.SetActive(value: true);
			currencyItem.Construct(_resourceLoader);
			currencyItem.Init(currencyReward.Item1, currencyReward.Item2);
			_currencyItems.Add(currencyItem);
		}
		foreach (GameItem itemReward in ItemRewards)
		{
			EquipmentStorePanelItem equipmentStorePanelItem = Object.Instantiate(itemRewardTemplate, itemRewardParent);
			equipmentStorePanelItem.gameObject.SetActive(value: true);
			if (IsCurrencyItem(itemReward))
			{
				Sprite currencySprite = _resourceLoader.GetCurrencySprite(CurrencyTypeUtils.GetGameCurrency(itemReward.itemId));
				equipmentStorePanelItem.UpdateView(GameItemRarity.Common, currencySprite, itemReward.quantity);
			}
			else
			{
				GameItemInfo gameItemInfo = itemsConfig.AllItemInfos[itemReward.itemId];
				Sprite itemSprite = _resourceLoader.GetItemSprite(itemsConfig.AllItemInfos[itemReward.itemId].Image, itemsConfig.AllItemInfos[itemReward.itemId]);
				if (IsEquipmentItem(itemReward))
				{
					Sprite gameItemHeroClassIconSprite = _resourceLoader.GetGameItemHeroClassIconSprite(itemsConfig.AllItemInfos[itemReward.itemId].HeroClass);
					GameItemHeroClass heroClass = itemsConfig.AllItemInfos[itemReward.itemId].HeroClass;
					int level = itemsConfig.AllItemInfos[itemReward.itemId].Level;
					int subLevel = itemsConfig.AllItemInfos[itemReward.itemId].SubLevel;
					int power = itemsConfig.AllItemInfos[itemReward.itemId].Power;
					equipmentStorePanelItem.UpdateAsClothesView(gameItemInfo.Rarity, itemSprite, itemReward.quantity, power, heroClass, gameItemHeroClassIconSprite, level, subLevel);
				}
				else
				{
					equipmentStorePanelItem.UpdateView(gameItemInfo.Rarity, itemSprite, itemReward.quantity);
				}
			}
			equipmentStorePanelItem.SetItem(itemReward);
			equipmentStorePanelItem.OnItemButtonClick += OnItemRewardClick;
			_items.Add(equipmentStorePanelItem);
		}
	}

	private void OnItemRewardClick(EquipmentStorePanelItem itemView)
	{
		GameItem item = itemView.Item;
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

	private void ResetView()
	{
		if (_currencyItems != null)
		{
			foreach (CurrencyItem currencyItem in _currencyItems)
			{
				Object.Destroy(currencyItem.gameObject);
			}
			_currencyItems = null;
		}
		_currencyItems = new List<CurrencyItem>();
		if (_items != null)
		{
			foreach (EquipmentStorePanelItem item in _items)
			{
				Object.Destroy(item.gameObject);
			}
			_items = null;
		}
		_items = new List<EquipmentStorePanelItem>();
	}

	private bool IsCurrencyItem(GameItem item)
	{
		return CurrencyTypeUtils.IsCurrencyName(item.itemId);
	}

	private bool IsEquipmentItem(GameItem item)
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		return IsEquipmentItem(itemsConfig.AllItemInfos[item.itemId]);
	}

	private bool IsEquipmentItem(GameItemInfo itemInfo)
	{
		if (itemInfo.PartId != GameItemPartId.head && itemInfo.PartId != GameItemPartId.body && itemInfo.PartId != GameItemPartId.hands && itemInfo.PartId != GameItemPartId.legs && itemInfo.PartId != GameItemPartId.feet && itemInfo.PartId != GameItemPartId.left_hand)
		{
			return itemInfo.PartId == GameItemPartId.right_hand;
		}
		return true;
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonCloseClick();
	}

	protected virtual void OnButtonCloseClick()
	{
		_uiService.PopPanel();
	}

	protected virtual void OnButtonClaimClick()
	{
		_uiService.PopPanel();
	}
}
