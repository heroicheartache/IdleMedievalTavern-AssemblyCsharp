using UnityEngine;
using UnityEngine.UI;

public class TraderPanelSlot : MonoBehaviour
{
	public delegate void SlotButtonClickDelegate(TraderPanelSlot slot);

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image iconImage;

	public event SlotButtonClickDelegate OnSlotButtonClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonSlotClick);
	}

	public void UpdateView(Sprite itemIconSprite)
	{
		iconImage.sprite = itemIconSprite;
		iconImage.color = ((iconImage.sprite == null) ? Color.clear : Color.white);
	}

	private void OnButtonSlotClick()
	{
		OnSlotButtonClick?.Invoke(this);
	}
}
