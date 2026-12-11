using UnityEngine;
using UnityEngine.UI;

public class PlayerHeroInfoPanel : BaseHeroInfoPanel
{
	public delegate void UpgradeButtonClickDelegate();

	public delegate void FireButtonClickDelegate();

	[SerializeField]
	private Button upgradeButton;

	public UpgradeButtonClickDelegate OnUpgradeButtonClick;

	public FireButtonClickDelegate OnFireButtonClick;

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalOpenHeroInfoPanelPlayer>();
		_signalBus.Fire<SignalScrollsCurrenciesShow>();
	}

	public override void Hide()
	{
		base.Hide();
	}

	protected override void SubscribeOptionalCallbacks()
	{
		upgradeButton.onClick.AddListener(OnButtonUpgradeClick);
	}

	public void UpdateHeroLevelUpgradeView(bool showUpgradeButton)
	{
		upgradeButton.gameObject.SetActive(showUpgradeButton);
	}

	private void OnButtonUpgradeClick()
	{
		OnUpgradeButtonClick?.Invoke();
	}
}
