using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MetaQuestsPanelNewItem : MonoBehaviour
{
	public delegate void CurrentHeroAddButtonClickDelegate();

	public delegate void CurrentHeroLevelButtonClickDelegate();

	public delegate void AbilitySlotButtonClickDelegate(string requirementId, int requirementLevel);

	public delegate void EquipmentSlotButtonClickDelegate(GameItemPartId partId);

	public delegate void IncreaseCostButtonClickDelegate();

	public delegate void ConvinceButtonClickDelegate();

	public delegate void TakeQuestButtonClickDelegate();

	public delegate void RejectQuestButtonClickDelegate(bool ads);

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private Image thumbnailImage;

	[SerializeField]
	private TextMeshProUGUI rewardValueText;

	[SerializeField]
	private Color suitParameterColor;

	[SerializeField]
	private Color notSuitParameterColor;

	[SerializeField]
	private Image heroClassImage;

	[SerializeField]
	private TextMeshProUGUI heroLevelText;

	[SerializeField]
	private GameObject basePowerObject;

	[SerializeField]
	private TextMeshProUGUI basePowerText;

	[SerializeField]
	private GameObject[] abilityObjects;

	[SerializeField]
	private Image[] abilityIconImages;

	[SerializeField]
	private TextMeshProUGUI[] abilityLevelTexts;

	[SerializeField]
	private RawImage currentHeroPreview;

	[SerializeField]
	private TextMeshProUGUI currentHeroNameText;

	[SerializeField]
	private TextMeshProUGUI currentHeroPowerText;

	[SerializeField]
	private GameObject currentHeroNotEnoughPower;

	[SerializeField]
	private TextMeshProUGUI currentHeroLevelText;

	[SerializeField]
	private Button currentHeroAddButton;

	[SerializeField]
	private Image currentHeroClassImage;

	[SerializeField]
	private Image currentHeroLevelUpgradeReadyImage;

	[SerializeField]
	private Button currentHeroLevelButton;

	[SerializeField]
	private GameObject currentHeroNotEnoughLevel;

	[SerializeField]
	private MetaQuestsPanelNewItemSkillButton[] currentAbilityButtons;

	[SerializeField]
	private HeroInfoPanelEquipmentSlot[] currentEquipmentSlotButtons;

	[SerializeField]
	private Button increaseCostButton;

	[SerializeField]
	private GameObject increaseCostButtonCostContainer;

	[SerializeField]
	private GameObject increaseCostButtonRewardIcon;

	[SerializeField]
	private TextMeshProUGUI[] increaseCostButtonCostValueTexts;

	[SerializeField]
	private Button convinceButton;

	[SerializeField]
	private GameObject convinceButtonCostContainer;

	[SerializeField]
	private GameObject convinceButtonRewardIcon;

	[SerializeField]
	private TextMeshProUGUI[] convinceCostButtonCostValueTexts;

	[SerializeField]
	private Button takeQuestButton;

	[SerializeField]
	private Button rejectQuestButton;

	[SerializeField]
	private Button rejectAdsQuestButton;

	[SerializeField]
	private GameObject[] disableWithoutHero;

	[SerializeField]
	private Button increaseCostGemsButton;

	[SerializeField]
	private TextMeshProUGUI[] increaseCostGemsButtonCostValueTexts;

	[SerializeField]
	private Button convinceGemsButton;

	[SerializeField]
	private TextMeshProUGUI[] convinceCostButtonGemsCostValueTexts;

	private SignalBus _signalBus;

	private ResourceLoader _resourceLoader;

	private MetaQuestsService _metaQuestsService;

	private HeroAbilityService _heroAbilityService;

	private GameSave _gameSave;

	private HeroNamesService _heroNamesService;

	private HeroAvatarService _heroAvatarService;

	private CustomHeroService _customHeroService;

	private ConfigManager _configManager;

	private MetaGameHelper _metaGameHelper;

	private DailyTaskService _dailyTaskService;

	private SteamADSManager _steamADSManager;

	public MetaQuest Quest { get; private set; }

	public CustomHero Hero { get; private set; }

	public event CurrentHeroAddButtonClickDelegate OnCurrentHeroAddButtonClick;

	public event CurrentHeroLevelButtonClickDelegate OnCurrentHeroLevelButtonClick;

	public event AbilitySlotButtonClickDelegate OnAbilitySlotButtonClick;

	public event EquipmentSlotButtonClickDelegate OnEquipmentSlotButtonClick;

	public event IncreaseCostButtonClickDelegate OnIncreaseCostButtonClick;

	public event IncreaseCostButtonClickDelegate OnIncreaseCostGemsButtonClick;

	public event ConvinceButtonClickDelegate OnConvinceButtonClick;

	public event ConvinceButtonClickDelegate OnConvinceGemsButtonClick;

	public event TakeQuestButtonClickDelegate OnTakeQuestButtonClick;

	public event RejectQuestButtonClickDelegate OnRejectQuestButtonClick;

	[Inject]
	public void Construct(SignalBus signalBus, ResourceLoader resourceLoader, MetaQuestsService metaQuestsService, HeroAbilityService heroAbilityService, GameSave gameSave, HeroNamesService heroNamesService, HeroAvatarService heroAvatarService, CustomHeroService customHeroService, ConfigManager configManager, SteamADSManager steamADSManager, MetaGameHelper metaGameHelper, DailyTaskService dailyTaskService)
	{
		_signalBus = signalBus;
		_resourceLoader = resourceLoader;
		_metaQuestsService = metaQuestsService;
		_heroAbilityService = heroAbilityService;
		_gameSave = gameSave;
		_heroNamesService = heroNamesService;
		_heroAvatarService = heroAvatarService;
		_customHeroService = customHeroService;
		_configManager = configManager;
		_metaGameHelper = metaGameHelper;
		_dailyTaskService = dailyTaskService;
		_steamADSManager = steamADSManager;
	}

	private void Start()
	{
		currentHeroAddButton.onClick.AddListener(OnButtonCurrentHeroAddClick);
		currentHeroLevelButton.onClick.AddListener(OnButtonCurrentHeroLevelButtonClick);
		MetaQuestsPanelNewItemSkillButton[] array = currentAbilityButtons;
		foreach (MetaQuestsPanelNewItemSkillButton obj in array)
		{
			obj.OnAbilitySlotButtonClick = (MetaQuestsPanelNewItemSkillButton.AbilitySlotButtonClickDelegate)Delegate.Combine(obj.OnAbilitySlotButtonClick, new MetaQuestsPanelNewItemSkillButton.AbilitySlotButtonClickDelegate(OnButtonAbilitySlotClick));
		}
		HeroInfoPanelEquipmentSlot[] array2 = currentEquipmentSlotButtons;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].OnEquipmentSlotClick += OnButtonEquipmentSlotClick;
		}
		increaseCostButton.onClick.AddListener(OnButtonIncreaseCostClick);
		increaseCostGemsButton.onClick.AddListener(OnButtonIncreaseGemsCostClick);
		convinceButton.onClick.AddListener(OnButtonConvinceClick);
		convinceGemsButton.onClick.AddListener(OnButtonConvinceGemsClick);
		takeQuestButton.onClick.AddListener(OnButtonTakeQuestClick);
		rejectQuestButton.onClick.AddListener(OnButtonRejectQuestClick);
		rejectAdsQuestButton.onClick.AddListener(OnButtonRejectQuestAdsClick);
	}

	public void SetData(MetaQuest quest, CustomHero hero)
	{
		Quest = quest;
		Hero = hero;
	}

	public void UpdateView()
	{
		titleText.text = _metaQuestsService.GetLocalizedName(Quest.id);
		thumbnailImage.sprite = _metaQuestsService.GetThumbnailSprite(Quest.id);
		rewardValueText.text = (Quest.costIncreased ? (Quest.coinsReward * 2) : Quest.coinsReward).Format();
		heroClassImage.sprite = _resourceLoader.GetQuestHeroClassIconSprite(Quest.heroRequirements.heroClass);
		heroLevelText.text = Quest.heroRequirements.level.ToString();
		basePowerObject.SetActive(Quest.heroRequirements.power > 0);
		basePowerText.text = Quest.heroRequirements.power.ToString();
		for (int i = 0; i < abilityObjects.Length; i++)
		{
			if (Quest.heroRequirements.abilities.Count > i)
			{
				abilityObjects[i].SetActive(value: true);
				abilityIconImages[i].sprite = _heroAbilityService.GetIconSprite(Quest.heroRequirements.abilities[i].id);
				abilityLevelTexts[i].text = Quest.heroRequirements.abilities[i].level.ToString();
			}
			else
			{
				abilityObjects[i].SetActive(value: false);
			}
		}
		if (Hero != null)
		{
			currentHeroPreview.gameObject.SetActive(value: true);
			currentHeroPreview.texture = _heroAvatarService.GetAvatar(Hero);
			currentHeroNameText.text = _heroNamesService.GetLocalizedHeroName(Hero.characteristics.nameIndex, Hero.characteristics.gender);
			int finalHeroPower = _customHeroService.GetFinalHeroPower(Hero.characteristics.equipmentSlots, Hero.characteristics.basePower, Hero.characteristics.level);
			currentHeroPowerText.text = finalHeroPower.ToString();
			currentHeroPowerText.color = ((finalHeroPower >= Quest.heroRequirements.power) ? suitParameterColor : notSuitParameterColor);
			currentHeroNotEnoughPower.SetActive(finalHeroPower < Quest.heroRequirements.power);
			currentHeroLevelText.text = Hero.characteristics.level.ToString();
			currentHeroLevelText.color = ((Hero.characteristics.level >= Quest.heroRequirements.level) ? suitParameterColor : notSuitParameterColor);
			currentHeroClassImage.sprite = _resourceLoader.GetHeroClassIconSprite(Hero.characteristics.heroClass);
			currentHeroLevelUpgradeReadyImage.gameObject.SetActive(Hero.characteristics.level < Quest.heroRequirements.level);
			currentHeroLevelButton.interactable = Hero.characteristics.level < Quest.heroRequirements.level;
			currentHeroNotEnoughLevel.SetActive(Hero.characteristics.level < Quest.heroRequirements.level);
			int j;
			for (j = 0; j < abilityObjects.Length; j++)
			{
				if (Quest.heroRequirements.abilities.Count > j)
				{
					currentAbilityButtons[j].gameObject.SetActive(value: true);
					int num = Hero.characteristics.abilitySlots.FirstOrDefault((HeroAbilitySlot x) => x.ability != null && x.ability.id == Quest.heroRequirements.abilities[j].id)?.ability.level ?? 0;
					_ = Quest.heroRequirements.abilities[j].level - num;
					_ = 0;
					bool needUpgrade = Quest.heroRequirements.abilities[j].level > num;
					Color levelTextColor = ((Quest.heroRequirements.abilities[j].level > num) ? notSuitParameterColor : suitParameterColor);
					Sprite iconSprite = _heroAbilityService.GetIconSprite(Quest.heroRequirements.abilities[j].id);
					currentAbilityButtons[j].UpdateView(iconSprite, num, needUpgrade, levelTextColor);
				}
				else
				{
					currentAbilityButtons[j].gameObject.SetActive(value: false);
				}
			}
			ItemsConfig itemsConfig = _configManager.GetItemsConfig();
			int i2;
			for (i2 = 0; i2 < currentEquipmentSlotButtons.Length; i2++)
			{
				HeroEquipmentSlot heroEquipmentSlot = Hero.characteristics.equipmentSlots.FirstOrDefault((HeroEquipmentSlot x) => x.partId == currentEquipmentSlotButtons[i2].PartID);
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
					currentEquipmentSlotButtons[i2].UpdateView(rarity, itemIconSprite, 1, power, heroClass, itemClassSprite, itemLevel, stars);
				}
			}
		}
		else
		{
			currentHeroPreview.gameObject.SetActive(value: false);
			currentHeroNameText.text = string.Empty;
			currentHeroPowerText.text = "0";
			currentHeroPowerText.color = notSuitParameterColor;
			currentHeroLevelText.text = "0";
			currentHeroLevelText.color = notSuitParameterColor;
			currentHeroClassImage.sprite = _resourceLoader.GetQuestHeroClassIconSprite(Quest.heroRequirements.heroClass);
			currentHeroLevelUpgradeReadyImage.gameObject.SetActive(value: false);
			for (int num2 = 0; num2 < abilityObjects.Length; num2++)
			{
				if (Quest.heroRequirements.abilities.Count > num2)
				{
					currentAbilityButtons[num2].gameObject.SetActive(value: true);
					Sprite iconSprite2 = _heroAbilityService.GetIconSprite(Quest.heroRequirements.abilities[num2].id);
					currentAbilityButtons[num2].UpdateView(iconSprite2, 0, needUpgrade: false, notSuitParameterColor);
				}
				else
				{
					currentAbilityButtons[num2].gameObject.SetActive(value: false);
				}
			}
			HeroInfoPanelEquipmentSlot[] array = currentEquipmentSlotButtons;
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				array[num3].UpdateView(GameItemRarity.Common, null, 1, 0, GameItemHeroClass.Any, null, 1, 3);
			}
		}
		GameObject[] array2 = disableWithoutHero;
		for (int num3 = 0; num3 < array2.Length; num3++)
		{
			array2[num3].SetActive(Hero != null);
		}
		UpdateButtonsGroup();
	}

	public void UpdateButtonsGroup()
	{
		increaseCostButton.gameObject.SetActive(value: false);
		increaseCostGemsButton.gameObject.SetActive(value: false);
		convinceButton.gameObject.SetActive(value: false);
		convinceGemsButton.gameObject.SetActive(value: false);
		takeQuestButton.gameObject.SetActive(value: false);
		rejectQuestButton.gameObject.SetActive(value: false);
		rejectAdsQuestButton.gameObject.SetActive(value: false);
		if (Hero != null)
		{
			TextMeshProUGUI[] array;
			if (_metaQuestsService.CanTakeQuest(Quest, Hero))
			{
				bool flag = _metaGameHelper.GetEnergy() >= _configManager.GetMetaConfig().IncreaseCostEnergyCost;
				bool flag2 = _steamADSManager.AdNetwork.IsServiceAvailable();
				bool active = _metaQuestsService.CanIncreaseCost(Quest) && (flag | flag2);
				increaseCostGemsButton.gameObject.SetActive(active);
				increaseCostButton.gameObject.SetActive(active);
				increaseCostButton.interactable = flag;
				increaseCostButtonCostContainer.SetActive(value: true);
				increaseCostButtonRewardIcon.SetActive(value: false);
				array = increaseCostButtonCostValueTexts;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].text = _configManager.GetMetaConfig().IncreaseCostEnergyCost.Format();
				}
				Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
				PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.MetaQuestRewardX2, ref price);
				array = increaseCostGemsButtonCostValueTexts;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].text = price[CurrencyType.Gems].Format();
				}
				takeQuestButton.gameObject.SetActive(value: true);
				return;
			}
			bool flag3 = _metaGameHelper.GetEnergy() >= _configManager.GetMetaConfig().ConvinceEnergyCost;
			bool flag4 = _steamADSManager.AdNetwork.IsServiceAvailable();
			bool flag5 = _metaQuestsService.CanConvince(Quest, Hero) && (flag3 | flag4);
			convinceGemsButton.gameObject.SetActive(flag5);
			convinceButton.gameObject.SetActive(flag5);
			convinceButtonCostContainer.SetActive(flag3);
			convinceButtonRewardIcon.SetActive(!flag3);
			array = convinceCostButtonCostValueTexts;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].text = _configManager.GetMetaConfig().ConvinceEnergyCost.Format();
			}
			Dictionary<CurrencyType, BigInteger> price2 = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.MetaQuestConvince, ref price2);
			array = convinceCostButtonGemsCostValueTexts;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].text = price2[CurrencyType.Gems].Format();
			}
			if (!flag5)
			{
				rejectQuestButton.gameObject.SetActive(_metaQuestsService.RejectedQuests < 3);
				rejectAdsQuestButton.gameObject.SetActive(!rejectQuestButton.gameObject.activeSelf);
			}
		}
		else
		{
			rejectQuestButton.gameObject.SetActive(_metaQuestsService.RejectedQuests < 3);
			rejectAdsQuestButton.gameObject.SetActive(!rejectQuestButton.gameObject.activeSelf);
		}
	}

	private void OnButtonCurrentHeroAddClick()
	{
		OnCurrentHeroAddButtonClick?.Invoke();
	}

	private void OnButtonCurrentHeroLevelButtonClick()
	{
		if (Hero != null)
		{
			OnCurrentHeroLevelButtonClick?.Invoke();
		}
	}

	private void OnButtonAbilitySlotClick(MetaQuestsPanelNewItemSkillButton skillButton)
	{
		if (Hero != null)
		{
			int index = MiscExtensions.IndexOf(currentAbilityButtons, skillButton);
			HeroAbility heroAbility = Quest.heroRequirements.abilities[index];
			OnAbilitySlotButtonClick?.Invoke(heroAbility.id, heroAbility.level);
		}
	}

	private void OnButtonEquipmentSlotClick(HeroInfoPanelEquipmentSlot equipmentSlotButton)
	{
		if (Hero != null)
		{
			OnEquipmentSlotButtonClick?.Invoke(equipmentSlotButton.PartID);
		}
	}

	private void OnButtonIncreaseCostClick()
	{
		OnIncreaseCostButtonClick?.Invoke();
	}

	private void OnButtonIncreaseGemsCostClick()
	{
		OnIncreaseCostGemsButtonClick?.Invoke();
	}

	private void OnButtonConvinceClick()
	{
		OnConvinceButtonClick?.Invoke();
	}

	private void OnButtonConvinceGemsClick()
	{
		OnConvinceGemsButtonClick?.Invoke();
	}

	private void OnButtonTakeQuestClick()
	{
		OnTakeQuestButtonClick?.Invoke();
		_dailyTaskService.AddTaskValue(DailyTaskType.MetaQuest);
	}

	private void OnButtonRejectQuestClick()
	{
		OnRejectQuestButtonClick?.Invoke(ads: false);
	}

	private void OnButtonRejectQuestAdsClick()
	{
		OnRejectQuestButtonClick?.Invoke(ads: true);
	}
}
