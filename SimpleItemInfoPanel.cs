using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SimpleItemInfoPanel : UIPanel
{
	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI descText;

	private SignalBus _signalBus;

	[Inject]
	public void Construct(SignalBus signalBus)
	{
		_signalBus = signalBus;
	}

	private void Start()
	{
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalOpenSimpleItemInfoPanel>();
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire<SignalCloseSimpleItemInfoPanel>();
	}

	public void UpdateView(HeroAbilityRarityType rarity, Sprite iconSprite, string localizedName, string localizedDesc)
	{
		iconImage.sprite = iconSprite;
		nameText.text = localizedName;
		descText.text = localizedDesc;
	}

	public void UpdateView(GameItemRarity rarity, Sprite iconSprite, string localizedName, string localizedDesc)
	{
		iconImage.sprite = iconSprite;
		nameText.text = localizedName;
		descText.text = localizedDesc;
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}
}
