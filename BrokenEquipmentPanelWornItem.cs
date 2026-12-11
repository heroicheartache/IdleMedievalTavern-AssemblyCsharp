using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BrokenEquipmentPanelWornItem : MonoBehaviour
{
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
	private Image bottomPanel;

	[SerializeField]
	private Color colorWarrior;

	[SerializeField]
	private Color colorRanger;

	[SerializeField]
	private Color colorSaboteur;

	private ResourceLoader _resourceLoader;

	private ConfigManager _configManager;

	private UIService _uiService;

	private GameItem _item;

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

	public void SetUIService(UIService uiService)
	{
		_uiService = uiService;
	}

	public void Init(string itemId)
	{
		_item = new GameItemEquipment(itemId, itemId, 1);
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		Sprite itemSprite = _resourceLoader.GetItemSprite(itemsConfig.AllItemInfos[itemId].Image, itemsConfig.AllItemInfos[itemId]);
		Sprite gameItemHeroClassIconSprite = _resourceLoader.GetGameItemHeroClassIconSprite(itemsConfig.AllItemInfos[itemId].HeroClass);
		GameItemHeroClass heroClass = itemsConfig.AllItemInfos[itemId].HeroClass;
		int subLevel = itemsConfig.AllItemInfos[itemId].SubLevel;
		int power = itemsConfig.AllItemInfos[itemId].Power;
		iconImage.sprite = itemSprite;
		powerValueText.text = power.ToString();
		classIconImage.sprite = gameItemHeroClassIconSprite;
		rareImage.SetActive(itemsConfig.AllItemInfos[itemId].Rarity.Equals(GameItemRarity.Rare));
		legendaryImage.SetActive(itemsConfig.AllItemInfos[itemId].Rarity.Equals(GameItemRarity.Legendary));
		Image image = bottomPanel;
		image.color = heroClass switch
		{
			GameItemHeroClass.Saboteur => colorSaboteur, 
			GameItemHeroClass.Ranger => colorRanger, 
			_ => colorWarrior, 
		};
		for (int i = 0; i < starImages.Length; i++)
		{
			starImages[i].gameObject.SetActive(i < subLevel);
		}
	}

	private void OnButtonItemClick()
	{
		_uiService.GetPanel<EquipmentInfoPanel>().Init(null, (GameItemEquipment)_item, putOnButtonEnabled: false, takeOffButtonEnabled: false, addButtonEnabled: false, removeButtonEnabled: false, changeButtonEnabled: false, getButtonEnabled: false, closePanelButtonEnabled: true);
		_uiService.PushPanel<EquipmentInfoPanel>();
	}
}
