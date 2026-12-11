using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroTeamPanelItem : MonoBehaviour
{
	public delegate void OnItemClickDelegate(HeroTeamPanelItem item);

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image classImage;

	[SerializeField]
	private Image tavernAbilityImage;

	[SerializeField]
	private RawImage heroPreviewImage;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private TextMeshProUGUI powerText;

	[SerializeField]
	private GameObject busyBlocker;

	[SerializeField]
	private TextMeshProUGUI busyText;

	private ResourceLoader _resourceLoader;

	private HeroNamesService _heroNamesService;

	private HeroAvatarService _heroAvatarService;

	private CustomHeroService _customHeroService;

	private MetaQuestsService _metaQuestsService;

	private GameSave _gameSave;

	private HeroAbilityService _heroAbilityService;

	private LocalizationManager _localizationManager;

	public CustomHero Hero { get; private set; }

	public event OnItemClickDelegate OnHeroTeamPanelPlayerHeroItemClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonClick);
	}

	public void SetResourceLoader(ResourceLoader resourceLoader)
	{
		_resourceLoader = resourceLoader;
	}

	public void SetHeroNamesService(HeroNamesService heroNamesService)
	{
		_heroNamesService = heroNamesService;
	}

	public void SetHeroAvatarService(HeroAvatarService heroAvatarService)
	{
		_heroAvatarService = heroAvatarService;
	}

	public void SetCustomHeroService(CustomHeroService customHeroService)
	{
		_customHeroService = customHeroService;
	}

	public void SetMetaQuestService(MetaQuestsService metaQuestsService)
	{
		_metaQuestsService = metaQuestsService;
	}

	public void SetGamingSavingSystem(GameSave gameSave)
	{
		_gameSave = gameSave;
	}

	public void SetLocalizationManaher(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;
	}

	public void SetHeroAbilityService(HeroAbilityService heroAbilityService)
	{
		_heroAbilityService = heroAbilityService;
	}

	public void SetHero(CustomHero hero)
	{
		Hero = hero;
	}

	public void UpdateView(CustomHero customHero)
	{
		CustomHeroCharacteristics characteristics = customHero.characteristics;
		classImage.sprite = _resourceLoader.GetHeroClassIconSprite(characteristics.heroClass);
		tavernAbilityImage.sprite = _resourceLoader.GetHeroTavernAbilitySprite(characteristics.tavernAbility);
		nameText.text = _heroNamesService.GetLocalizedHeroName(characteristics.nameIndex, characteristics.gender);
		UpdatePreview(customHero);
		UpdateParams(characteristics);
		busyText.text = _localizationManager.GetText("lbl_busy");
		busyBlocker.SetActive(_metaQuestsService.IsHeroOnQuest(customHero));
	}

	public void UpdatePreview(CustomHero customHero)
	{
		heroPreviewImage.texture = _heroAvatarService.GetAvatar(customHero);
	}

	public void UpdateParams(CustomHeroCharacteristics characteristics)
	{
		levelText.text = characteristics.level.ToString();
		powerText.text = _customHeroService.GetFinalHeroPower(characteristics.equipmentSlots, characteristics.basePower, characteristics.level).ToString();
	}

	private void OnButtonClick()
	{
		OnHeroTeamPanelPlayerHeroItemClick?.Invoke(this);
	}
}
