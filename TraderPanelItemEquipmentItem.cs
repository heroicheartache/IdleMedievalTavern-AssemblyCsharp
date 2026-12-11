using System.Collections.Generic;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TraderPanelItemEquipmentItem : MonoBehaviour
{
	public delegate void ItemButtonClickDelegate(TraderPanelItemEquipmentItem item);

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private Image classIconImage;

	[SerializeField]
	private GameObject rareImage;

	[SerializeField]
	private GameObject legendaryImage;

	[SerializeField]
	private Image[] starImages;

	[SerializeField]
	private TextMeshProUGUI powerValueText;

	[SerializeField]
	private TextMeshProUGUI quantityText;

	[SerializeField]
	private Image bottomPanel;

	[SerializeField]
	private Color colorWarrior;

	[SerializeField]
	private Color colorRanger;

	[SerializeField]
	private Color colorSaboteur;

	private ResourceLoader _resourceLoader;

	private ConfigManager _configManager;

	private HeroEquipmentService _heroEquipmentService;

	private CustomHeroService _customHeroService;

	public GameItem Item { get; private set; }

	public event ItemButtonClickDelegate OnItemButtonClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonItemClick);
	}

	public void SetResourceLoader(ResourceLoader resourceLoader)
	{
		_resourceLoader = resourceLoader;
	}

	public void SetConfigManager(ConfigManager configManager)
	{
		_configManager = configManager;
	}

	public void SetHeroEquipmentService(HeroEquipmentService heroEquipmentService)
	{
		_heroEquipmentService = heroEquipmentService;
	}

	public void SetCustomHeroService(CustomHeroService customHeroService)
	{
		_customHeroService = customHeroService;
	}

	public void Init(GameItem item, List<CustomHero> customHeroes)
	{
		Item = item;
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		string itemId = item.itemId;
		BigInteger bigInteger = item.quantity - _heroEquipmentService.GetCountUsedEquipment(item.uuid, customHeroes);
		Sprite itemSprite = _resourceLoader.GetItemSprite(itemsConfig.AllItemInfos[itemId].Image, itemsConfig.AllItemInfos[itemId]);
		Sprite gameItemHeroClassIconSprite = _resourceLoader.GetGameItemHeroClassIconSprite(itemsConfig.AllItemInfos[itemId].HeroClass);
		GameItemHeroClass heroClass = itemsConfig.AllItemInfos[itemId].HeroClass;
		int subLevel = itemsConfig.AllItemInfos[itemId].SubLevel;
		int power = itemsConfig.AllItemInfos[itemId].Power;
		iconImage.sprite = itemSprite;
		quantityText.text = ((bigInteger < 99L) ? bigInteger.Format() : "99");
		powerValueText.text = power.ToString();
		classIconImage.sprite = gameItemHeroClassIconSprite;
		rareImage.SetActive(itemsConfig.AllItemInfos[itemId].Rarity.Equals(GameItemRarity.Rare));
		legendaryImage.SetActive(itemsConfig.AllItemInfos[itemId].Rarity.Equals(GameItemRarity.Legendary));
		switch (heroClass)
		{
		case GameItemHeroClass.Saboteur:
			bottomPanel.color = colorSaboteur;
			break;
		case GameItemHeroClass.Ranger:
			bottomPanel.color = colorRanger;
			break;
		default:
			bottomPanel.color = colorWarrior;
			break;
		}
		for (int i = 0; i < starImages.Length; i++)
		{
			starImages[i].gameObject.SetActive(i < subLevel);
		}
	}

	private void OnButtonItemClick()
	{
		OnItemButtonClick?.Invoke(this);
	}
}
