using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class HeroInfoPanelAbilitySlot : MonoBehaviour
{
	public delegate void AbilitySlotButtonClickDelegate(HeroInfoPanelAbilitySlot slot);

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private Color iconColorPurchased;

	[SerializeField]
	private Color iconColorNotPurchased;

	[SerializeField]
	private TextMeshProUGUI levelText;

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

	public void UpdateView(CustomHero hero, HeroAbilitySlot slot, HeroAbilityInfo abilityInfo)
	{
		iconImage.sprite = _heroAbilityService.GetIconSprite(abilityInfo.Id);
		iconImage.color = ((slot.ability != null) ? iconColorPurchased : iconColorNotPurchased);
		if (slot.ability == null)
		{
			levelText.gameObject.SetActive(value: false);
			return;
		}
		levelText.gameObject.SetActive(value: true);
		levelText.text = _customHeroService.GetFinalHeroAbilityLevel(hero.characteristics, slot.rarity, slot.ability.level).ToString();
	}

	private void OnButtonClick()
	{
		OnAbilitySlotButtonClick?.Invoke(this);
	}
}
