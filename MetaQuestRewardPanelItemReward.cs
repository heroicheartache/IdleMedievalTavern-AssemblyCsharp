using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MetaQuestRewardPanelItemReward : MonoBehaviour
{
	public delegate void ItemButtonClickDelegate(MetaQuestRewardPanelItemReward item);

	[SerializeField]
	private Button button;

	[SerializeField]
	private Sprite commonBackSprite;

	[SerializeField]
	private Sprite commonBorderSprite;

	[SerializeField]
	private Sprite rareBackSprite;

	[SerializeField]
	private Sprite rareBorderSprite;

	[SerializeField]
	private Sprite legendaryBackSprite;

	[SerializeField]
	private Sprite legendaryBorderSprite;

	[SerializeField]
	private Image backImage;

	[SerializeField]
	private Image borderImage;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private GameObject clothesItems;

	[SerializeField]
	private Image classIconImage;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private Image[] starImages;

	[SerializeField]
	private TextMeshProUGUI quantityText;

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

	public void UpdateView(string itemName, GameItemRarity rarity, Sprite itemIconSprite, BigInteger quantity)
	{
		clothesItems.SetActive(value: false);
		backImage.sprite = commonBackSprite;
		borderImage.sprite = commonBorderSprite;
		iconImage.sprite = itemIconSprite;
		quantityText.text = quantity.Format();
	}

	public void UpdateAsClothesView(string itemName, GameItemRarity rarity, Sprite itemIconSprite, BigInteger quantity, Sprite itemClassSprite, int itemLevel, int stars)
	{
		UpdateView(itemName, rarity, itemIconSprite, quantity);
		clothesItems.SetActive(value: true);
		classIconImage.sprite = itemClassSprite;
		levelText.text = itemLevel.ToString();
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
