using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillAddingPanelItem : MonoBehaviour
{
	public delegate void SkillButtonClickDelegate(SkillAddingPanelItem item);

	[SerializeField]
	private Button button;

	[SerializeField]
	private GameObject commonIcon;

	[SerializeField]
	private GameObject rareIcon;

	[SerializeField]
	private GameObject legendaryIcon;

	[SerializeField]
	private Image[] iconImages;

	[SerializeField]
	private TextMeshProUGUI nameText;

	public event SkillButtonClickDelegate OnSkillButtonClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonSkillClick);
	}

	public void UpdateView(string localizedName, HeroAbilityRarityType rarity, Sprite iconSprite)
	{
		commonIcon.SetActive(rarity == HeroAbilityRarityType.Common);
		rareIcon.SetActive(rarity == HeroAbilityRarityType.Rare);
		legendaryIcon.SetActive(rarity == HeroAbilityRarityType.Legendary);
		Image[] array = iconImages;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sprite = iconSprite;
		}
		nameText.text = localizedName;
	}

	private void OnButtonSkillClick()
	{
		OnSkillButtonClick?.Invoke(this);
	}
}
