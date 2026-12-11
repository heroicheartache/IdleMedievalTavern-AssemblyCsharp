using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MetaQuestsPanelNewItemSkillButton : MonoBehaviour
{
	public delegate void AbilitySlotButtonClickDelegate(MetaQuestsPanelNewItemSkillButton slot);

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private GameObject upgradeIcon;

	[SerializeField]
	private GameObject disabledImage;

	[SerializeField]
	private GameObject notEnoughLevel;

	private HeroAbilityService _heroAbilityService;

	private CustomHeroService _customHeroService;

	public AbilitySlotButtonClickDelegate OnAbilitySlotButtonClick;

	[Inject]
	public void Construct(HeroAbilityService heroAbilityService, CustomHeroService customHeroService)
	{
		_heroAbilityService = heroAbilityService;
		_customHeroService = customHeroService;
	}

	private void Start()
	{
		button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateView(Sprite icon, int level, bool needUpgrade, Color levelTextColor)
	{
		iconImage.sprite = icon;
		levelText.text = level.ToString();
		levelText.color = levelTextColor;
		upgradeIcon.SetActive(needUpgrade);
		button.interactable = needUpgrade;
		disabledImage.SetActive(!needUpgrade);
		notEnoughLevel.SetActive(needUpgrade);
	}

	private void OnButtonClick()
	{
		OnAbilitySlotButtonClick?.Invoke(this);
	}
}
