using System.Numerics;
using UnityEngine;
using UnityEngine.UI;

public class HeroInfoPanelEquipmentSlot : MonoBehaviour
{
	public delegate void EquipmentSlotClickDelegate(HeroInfoPanelEquipmentSlot slot);

	[SerializeField]
	private GameItemPartId partId;

	[SerializeField]
	private Button button;

	[SerializeField]
	private EquipmentStorePanelItem item;

	public GameItemPartId PartID => partId;

	public event EquipmentSlotClickDelegate OnEquipmentSlotClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonEquipmentSlotClick);
	}

	public void UpdateView(GameItemRarity rarity, Sprite itemIconSprite, BigInteger quantity, BigInteger power, GameItemHeroClass heroClass, Sprite itemClassSprite, int itemLevel, int stars)
	{
		if (itemIconSprite != null)
		{
			item.UpdateAsClothesView(rarity, itemIconSprite, quantity, power, heroClass, itemClassSprite, itemLevel, stars);
		}
		item.gameObject.SetActive(itemIconSprite != null);
	}

	private void OnButtonEquipmentSlotClick()
	{
		OnEquipmentSlotClick?.Invoke(this);
	}
}
