using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public abstract class BaseHeroInfoPanel : UIPanel
{
	public delegate void GoRightButtonClickDelegate();

	public delegate void GoLeftButtonClickDelegate();

	public delegate void AbilitySlotButtonClickDelegate(int slotIndex);

	public delegate void EquipmentSlotButtonClickDelegate(int slotViewIndex, GameItemPartId slotPartId);

	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private Button goRightButton;

	[SerializeField]
	private Button goLeftButton;

	[SerializeField]
	private TextMeshProUGUI heroClassText;

	[SerializeField]
	private Image tavernSkillImage;

	[SerializeField]
	private RawImage heroFullBodyImage;

	[SerializeField]
	private TextMeshProUGUI tavernSkillText;

	[SerializeField]
	private TextMeshProUGUI heroLevelText;

	[SerializeField]
	private TextMeshProUGUI heroPowerText;

	[SerializeField]
	protected HeroInfoPanelEquipmentSlot[] equipmentSlots;

	[SerializeField]
	private Image[] heroClassIconImage;

	[SerializeField]
	private HeroInfoPanelAbilitySlot[] abilitySlots;

	[SerializeField]
	private Image topImage;

	[SerializeField]
	private Color warriorColor;

	[SerializeField]
	private Color rangerColor;

	[SerializeField]
	private Color saboteurColor;

	protected SignalBus _signalBus;

	private LocalizationManager _localizationManager;

	private ResourceLoader _resourceLoader;

	protected MetaGameHelper _metaGameHelper;

	private ConfigManager _configManager;

	private HeroNamesService _heroNamesService;

	private HeroAvatarService _heroAvatarService;

	private CustomHeroService _customHeroService;

	private HeroAbilityService _heroAbilityService;

	public GoRightButtonClickDelegate OnGoRightButtonClick;

	public GoLeftButtonClickDelegate OnGoLeftButtonClick;

	public AbilitySlotButtonClickDelegate OnAbilitySlotButtonClick;

	public EquipmentSlotButtonClickDelegate OnEquipmentSlotButtonClick;

	[Inject]
	private void Construct(SignalBus signalBus, LocalizationManager localizationManager, ResourceLoader resourceLoader, MetaGameHelper metaGameHelper, ConfigManager configManager, HeroNamesService heroNamesService, HeroAvatarService heroAvatarService, CustomHeroService customHeroService, HeroAbilityService heroAbilityService)
	{
		_signalBus = signalBus;
		_localizationManager = localizationManager;
		_resourceLoader = resourceLoader;
		_metaGameHelper = metaGameHelper;
		_configManager = configManager;
		_heroNamesService = heroNamesService;
		_heroAvatarService = heroAvatarService;
		_customHeroService = customHeroService;
		_heroAbilityService = heroAbilityService;
	}

	protected virtual void Start()
	{
		SubscribeBaseCallbacks();
		SubscribeOptionalCallbacks();
	}

	private void SubscribeBaseCallbacks()
	{
		HeroInfoPanelAbilitySlot[] array = abilitySlots;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnAbilitySlotButtonClick = OnButtonAbilitySlotClick;
		}
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		goRightButton.onClick.AddListener(OnButtonGoRightClick);
		goLeftButton.onClick.AddListener(OnButtonGoLeftClick);
		HeroInfoPanelEquipmentSlot[] array2 = equipmentSlots;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].OnEquipmentSlotClick += OnEquipmentSlotClick;
		}
	}

	protected virtual void SubscribeOptionalCallbacks()
	{
	}

	public void UpdateBaseView(CustomHero customHero)
	{
		CustomHeroCharacteristics characteristics = customHero.characteristics;
		titleText.text = _heroNamesService.GetLocalizedHeroName(characteristics.nameIndex, characteristics.gender);
		heroClassText.text = GetHeroClassText(characteristics.heroClass);
		tavernSkillImage.sprite = _resourceLoader.GetHeroTavernAbilitySprite(characteristics.tavernAbility);
		tavernSkillText.text = GetTavernAbilityText(characteristics.tavernAbility);
		Image[] array = heroClassIconImage;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sprite = _resourceLoader.GetHeroClassIconSprite(characteristics.heroClass);
		}
		if (customHero.characteristics.heroClass == HeroClassType.Saboteur)
		{
			topImage.color = saboteurColor;
		}
		else if (customHero.characteristics.heroClass == HeroClassType.Ranger)
		{
			topImage.color = rangerColor;
		}
		else
		{
			topImage.color = warriorColor;
		}
		UpdateParamsView(characteristics);
		UpdateAbilitySlotsView(customHero);
		UpdateEquipmentSlotsView(characteristics);
		UpdateAvatarView(customHero);
	}

	public void UpdateParamsView(CustomHeroCharacteristics characteristics)
	{
		heroLevelText.text = characteristics.level.ToString();
		heroPowerText.text = _customHeroService.GetFinalHeroPower(characteristics.equipmentSlots, characteristics.basePower, characteristics.level).ToString();
	}

	public void UpdateAbilitySlotsView(CustomHero customHero)
	{
		CustomHeroCharacteristics characteristics = customHero.characteristics;
		List<HeroAbilityInfo> allInfo = _heroAbilityService.GetAllInfo(characteristics.heroClass, anyClassInclude: false);
		for (int i = 0; i < abilitySlots.Length; i++)
		{
			HeroAbilityInfo abilityInfo = allInfo[i];
			HeroAbilitySlot slot = characteristics.abilitySlots[i];
			abilitySlots[i].UpdateView(customHero, slot, abilityInfo);
		}
	}

	public void UpdateEquipmentSlotsView(CustomHeroCharacteristics characteristics)
	{
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		int i;
		for (i = 0; i < equipmentSlots.Length; i++)
		{
			HeroEquipmentSlot heroEquipmentSlot = characteristics.equipmentSlots.FirstOrDefault((HeroEquipmentSlot x) => x.partId == equipmentSlots[i].PartID);
			if (heroEquipmentSlot != null)
			{
				Sprite itemIconSprite = null;
				Sprite itemClassSprite = null;
				GameItemHeroClass heroClass = GameItemHeroClass.Any;
				int itemLevel = 1;
				int stars = 3;
				BigInteger power = 0;
				GameItemRarity rarity = GameItemRarity.Common;
				if (!string.IsNullOrEmpty(heroEquipmentSlot.itemUUID))
				{
					GameItemInfo gameItemInfo = itemsConfig.AllItemInfos[heroEquipmentSlot.itemUUID];
					itemIconSprite = _resourceLoader.GetItemSprite(gameItemInfo.Image, gameItemInfo);
					rarity = gameItemInfo.Rarity;
					itemClassSprite = _resourceLoader.GetGameItemHeroClassIconSprite(gameItemInfo.HeroClass);
					heroClass = gameItemInfo.HeroClass;
					itemLevel = gameItemInfo.Level;
					stars = gameItemInfo.SubLevel;
					power = gameItemInfo.Power;
				}
				equipmentSlots[i].UpdateView(rarity, itemIconSprite, 1, power, heroClass, itemClassSprite, itemLevel, stars);
			}
		}
	}

	public void UpdateAvatarView(CustomHero customHero)
	{
		heroFullBodyImage.texture = _heroAvatarService.GetAvatar(customHero);
	}

	private string GetHeroClassText(HeroClassType heroClass)
	{
		return heroClass switch
		{
			HeroClassType.Knight => _localizationManager.GetText("class_warrior"), 
			HeroClassType.Ranger => _localizationManager.GetText("class_ranger"), 
			HeroClassType.Saboteur => _localizationManager.GetText("class_saboteur"), 
			_ => throw new NotImplementedException(), 
		};
	}

	private string GetTavernAbilityText(TavernAbilityType tavernAbility)
	{
		HeroesConfig heroesConfig = _configManager.GetHeroesConfig();
		return tavernAbility switch
		{
			TavernAbilityType.Culinary => string.Format(_localizationManager.GetText("skill_tavern_1_desc"), Mathf.RoundToInt(heroesConfig.CulinaryTavernAbilityProfitBoost * 100f)), 
			TavernAbilityType.Sommelier => string.Format(_localizationManager.GetText("skill_tavern_2_desc"), Mathf.RoundToInt(heroesConfig.SommelierTavernAbilityProfitBoost * 100f)), 
			TavernAbilityType.Humorist => string.Format(_localizationManager.GetText("skill_tavern_3_desc"), Mathf.RoundToInt(heroesConfig.HumoristTavernAbilityProfitBoost * 100f)), 
			TavernAbilityType.Sybarite => string.Format(_localizationManager.GetText("skill_tavern_4_desc"), Mathf.RoundToInt(heroesConfig.SybariteTavernAbilityProfitBoost * 100f)), 
			TavernAbilityType.Herbalist => string.Format(_localizationManager.GetText("skill_tavern_5_desc"), Mathf.RoundToInt(heroesConfig.HerbalistTavernAbilityProfitBoost * 100f)), 
			_ => throw new NotImplementedException(), 
		};
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}

	private void OnButtonGoRightClick()
	{
		OnGoRightButtonClick?.Invoke();
	}

	private void OnButtonGoLeftClick()
	{
		OnGoLeftButtonClick?.Invoke();
	}

	private void OnEquipmentSlotClick(HeroInfoPanelEquipmentSlot slot)
	{
		int num = MiscExtensions.IndexOf(equipmentSlots, slot);
		OnEquipmentSlotButtonClick?.Invoke(num, equipmentSlots[num].PartID);
	}

	private void OnButtonAbilitySlotClick(HeroInfoPanelAbilitySlot slot)
	{
		int slotIndex = Array.IndexOf(abilitySlots, slot);
		OnAbilitySlotButtonClick?.Invoke(slotIndex);
	}
}
