using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeEquipmentStorePanelItem : MonoBehaviour
{
	public delegate void ItemButtonClickDelegate(ChangeEquipmentStorePanelItem item);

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
	private Color defaultParamsTextColor;

	[SerializeField]
	private Color goodParamsTextColor;

	[SerializeField]
	private Color badParamsTextColor;

	[SerializeField]
	private Image bottomPanel;

	[SerializeField]
	private Color colorWarrior;

	[SerializeField]
	private Color colorRanger;

	[SerializeField]
	private Color colorSaboteur;

	[SerializeField]
	private GameObject arrowUp;

	[SerializeField]
	private GameObject arrowDown;

	public GameItem Item { get; private set; }

	public event ItemButtonClickDelegate OnItemButtonClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonItemClick);
	}

	public void SetItem(GameItem item)
	{
		Item = item;
	}

	public void UpdateView(GameItemRarity rarity, Sprite itemIconSprite, BigInteger quantity, BigInteger power, BigInteger prevPower, Sprite itemClassSprite, GameItemHeroClass heroClass, int itemLevel, int stars)
	{
		iconImage.sprite = itemIconSprite;
		quantityText.text = ((quantity < 99L) ? quantity.Format() : "99");
		powerValueText.text = power.Format();
		powerValueText.color = defaultParamsTextColor;
		arrowUp.SetActive(value: false);
		arrowDown.SetActive(value: false);
		rareImage.SetActive(rarity.Equals(GameItemRarity.Rare));
		legendaryImage.SetActive(rarity.Equals(GameItemRarity.Legendary));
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
		if (prevPower > 0L && power > prevPower)
		{
			powerValueText.color = goodParamsTextColor;
			arrowUp.SetActive(value: true);
		}
		else if (prevPower > 0L && power < prevPower)
		{
			powerValueText.color = badParamsTextColor;
			arrowDown.SetActive(value: true);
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
