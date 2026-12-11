using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroAbilitySlotSmall : MonoBehaviour
{
	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private GameObject[] hideForEmpty;

	private ResourceLoader _resourceLoader;

	private HeroAbilityService _heroAbilityService;

	private CustomHeroService _customHeroService;

	public void SetResourceLoader(ResourceLoader resourceLoader)
	{
		_resourceLoader = resourceLoader;
	}

	public void SetHeroAbilityService(HeroAbilityService heroAbilityService)
	{
		_heroAbilityService = heroAbilityService;
	}

	public void SetCustomHeroService(CustomHeroService customHeroService)
	{
		_customHeroService = customHeroService;
	}

	public void UpdateView(HeroAbilitySlot slot)
	{
		bool flag = slot.ability == null;
		iconImage.gameObject.SetActive(!flag);
		levelText.gameObject.SetActive(!flag);
		GameObject[] array = hideForEmpty;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(!flag);
		}
		if (!flag)
		{
			string image = _heroAbilityService.GetInfo(slot.ability.id).Image;
			iconImage.sprite = _resourceLoader.GetHeroAbilitySprite(image);
			levelText.text = slot.ability.level.ToString();
		}
	}

	public void UpdateView(HeroAbilitySlot slot, CustomHeroCharacteristics characteristics)
	{
		bool flag = slot.ability == null;
		iconImage.gameObject.SetActive(!flag);
		levelText.gameObject.SetActive(!flag);
		GameObject[] array = hideForEmpty;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(!flag);
		}
		if (!flag)
		{
			string image = _heroAbilityService.GetInfo(slot.ability.id).Image;
			iconImage.sprite = _resourceLoader.GetHeroAbilitySprite(image);
			levelText.text = _customHeroService.GetFinalHeroAbilityLevel(characteristics, slot.rarity, slot.ability.level).ToString();
		}
	}
}
