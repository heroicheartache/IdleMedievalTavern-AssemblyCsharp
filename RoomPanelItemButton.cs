using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class RoomPanelItemButton : MonoBehaviour
{
	public delegate void OnItemButtonClickDelegate(RoomPanelItemButton itemButton);

	[SerializeField]
	private Toggle itemToggle;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private GameObject itemEnabled;

	[SerializeField]
	private GameObject itemDisabled;

	[SerializeField]
	private GameObject regularButton;

	[SerializeField]
	private GameObject buttonNew;

	[SerializeField]
	private GameObject upgradesEndsGO;

	[SerializeField]
	private TextMeshProUGUI upgradeNumberText;

	private AudioWrapper _audio;

	public Sprite IconSprite
	{
		get
		{
			return iconImage.sprite;
		}
		set
		{
			iconImage.sprite = value;
		}
	}

	public event OnItemButtonClickDelegate OnItemButtonClick;

	[Inject]
	public void Construct(AudioWrapper audio)
	{
		_audio = audio;
	}

	private void Start()
	{
		itemToggle.onValueChanged.AddListener(HandleItemButtonClick);
	}

	public void Init(bool isEnabled, bool isUpgradesEnds, bool isNew, int upgradeNumber)
	{
		if (itemToggle != null)
		{
			itemToggle.targetGraphic = (isNew ? buttonNew.GetComponent<Image>() : regularButton.GetComponent<Image>());
		}
		itemEnabled.SetActive(isEnabled);
		itemDisabled.SetActive(!isEnabled);
		buttonNew.SetActive(isNew);
		upgradesEndsGO.SetActive(isUpgradesEnds);
		upgradeNumberText.text = upgradeNumber.ToString();
		upgradeNumberText.gameObject.SetActive(!isUpgradesEnds);
	}

	private void HandleItemButtonClick(bool isOn)
	{
		if (!itemToggle.isOn & isOn)
		{
			_audio.PlaySfx("hint_click", is3D: false);
		}
		OnItemButtonClick?.Invoke(this);
	}
}
