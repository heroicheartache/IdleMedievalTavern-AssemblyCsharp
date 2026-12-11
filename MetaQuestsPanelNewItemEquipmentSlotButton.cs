using System;
using UnityEngine;
using UnityEngine.UI;

public class MetaQuestsPanelNewItemEquipmentSlotButton : MonoBehaviour
{
	public delegate void EquipmentSlotClickDelegate(MetaQuestsPanelNewItemEquipmentSlotButton slot);

	[SerializeField]
	private GameItemPartId partId;

	[SerializeField]
	private Sprite defaultFrameSprite;

	[SerializeField]
	private Sprite commonFrameRaritySprite;

	[SerializeField]
	private Sprite rareFrameRaritySprite;

	[SerializeField]
	private Sprite legendaryFrameRaritySprite;

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image frameImage;

	[SerializeField]
	private GameObject label;

	[SerializeField]
	private Image iconImage;

	public GameItemPartId PartID => partId;

	public event EquipmentSlotClickDelegate OnEquipmentSlotClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonEquipmentSlotClick);
	}

	public void UpdateView(Sprite iconSprite, GameItemRarity rarity)
	{
		Image image = frameImage;
		if (rarity == GameItemRarity.Common)
		{
			Sprite sprite = commonFrameRaritySprite;
			image.sprite = sprite;
			if (iconSprite == null)
			{
				frameImage.sprite = defaultFrameSprite;
			}
			label.SetActive(iconSprite == null);
			iconImage.gameObject.SetActive(iconSprite != null);
			iconImage.sprite = iconSprite;
			return;
		}
		throw new NotImplementedException();
	}

	private void OnButtonEquipmentSlotClick()
	{
		OnEquipmentSlotClick?.Invoke(this);
	}
}
