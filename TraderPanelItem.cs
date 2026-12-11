using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TraderPanelItem : MonoBehaviour
{
	public delegate void ItemButtonClickDelegate(GameItem item);

	public delegate void ExchangeButtonClickDelegate(TraderPanelItem item);

	[SerializeField]
	private TraderPanelItemEquipmentItem itemA;

	[SerializeField]
	private TraderPanelItemEquipmentItem itemB;

	[SerializeField]
	private TraderPanelItemEquipmentItem itemC;

	[SerializeField]
	private Button exchangeButton;

	[SerializeField]
	private ButtonClickSfx[] buttonClickSfxArray;

	private ResourceLoader _resourceLoader;

	private ConfigManager _configManager;

	private HeroEquipmentService _heroEquipmentService;

	private CustomHeroService _customHeroService;

	private SteamAchievments _steamAchievments;

	public GameItem Ingredients { get; private set; }

	public GameItem Result { get; private set; }

	public event ItemButtonClickDelegate OnItemButtonClick;

	public event ExchangeButtonClickDelegate OnExchangeButtonClick;

	private void Start()
	{
		itemA.OnItemButtonClick += OnButtonItemClick;
		itemB.OnItemButtonClick += OnButtonItemClick;
		itemC.OnItemButtonClick += OnButtonItemClick;
		exchangeButton.onClick.AddListener(OnButtonExchangeClick);
	}

	public void SetResourceLoader(ResourceLoader resourceLoader)
	{
		_resourceLoader = resourceLoader;
		itemA.SetResourceLoader(resourceLoader);
		itemB.SetResourceLoader(resourceLoader);
		itemC.SetResourceLoader(resourceLoader);
	}

	public void SetConfigManager(ConfigManager configManager)
	{
		_configManager = configManager;
		itemA.SetConfigManager(configManager);
		itemB.SetConfigManager(configManager);
		itemC.SetConfigManager(configManager);
	}

	public void SetHeroEquipmentService(HeroEquipmentService heroEquipmentService)
	{
		_heroEquipmentService = heroEquipmentService;
		itemA.SetHeroEquipmentService(heroEquipmentService);
		itemB.SetHeroEquipmentService(heroEquipmentService);
		itemC.SetHeroEquipmentService(heroEquipmentService);
	}

	public void SetCustomHeroService(CustomHeroService customHeroService)
	{
		_customHeroService = customHeroService;
		itemA.SetCustomHeroService(customHeroService);
		itemB.SetCustomHeroService(customHeroService);
		itemC.SetCustomHeroService(customHeroService);
	}

	public void SetAudioWrapper(AudioWrapper audioWrapper)
	{
		ButtonClickSfx[] array = buttonClickSfxArray;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Construct(audioWrapper);
		}
	}

	public void Init(GameItem ingredients, GameItem result, List<CustomHero> customHeroes)
	{
		Ingredients = ingredients;
		Result = result;
		itemA.Init(ingredients, customHeroes);
		itemB.Init(ingredients, customHeroes);
		itemC.Init(result, customHeroes);
	}

	private void OnButtonItemClick(TraderPanelItemEquipmentItem item)
	{
		OnItemButtonClick?.Invoke(item.Item);
	}

	private void OnButtonExchangeClick()
	{
		OnExchangeButtonClick?.Invoke(this);
	}
}
