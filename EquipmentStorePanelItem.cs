using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentStorePanelItem : MonoBehaviour
{
	public delegate void ItemButtonClickDelegate(EquipmentStorePanelItem item);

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

	public GameItem Item { get; private set; }

	public event ItemButtonClickDelegate OnItemButtonClick;

	private void Start()
	{
		if (button != null)
		{
			button.onClick.AddListener(OnButtonItemClick);
		}
	}

	public void SetItem(GameItem item)
	{
		Item = item;
	}

	public void UpdateView(GameItemRarity rarity, Sprite itemIconSprite, BigInteger quantity)
	{
		rareImage.SetActive(rarity.Equals(GameItemRarity.Rare));
		legendaryImage.SetActive(rarity.Equals(GameItemRarity.Legendary));
		iconImage.sprite = itemIconSprite;
		quantityText.text = ((quantity < 99L) ? quantity.Format() : "99");
	}

	public void UpdateAsClothesView(GameItemRarity rarity, Sprite itemIconSprite, BigInteger quantity, BigInteger power, GameItemHeroClass heroClass, Sprite itemClassSprite, int itemLevel, int stars)
	{
		UpdateView(rarity, itemIconSprite, quantity);
		powerValueText.text = power.Format();
		classIconImage.sprite = itemClassSprite;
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
			starImages[i].gameObject.SetActive(i < stars);
		}
	}

	private void OnButtonItemClick()
	{
		OnItemButtonClick?.Invoke(this);
	}
}
