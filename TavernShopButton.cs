using UnityEngine;
using Zenject;

public class TavernShopButton : MonoBehaviour
{
	[SerializeField]
	private GameObject notificationDot;

	private UIService _uiService;

	private GameSave _gameSave;

	[Inject]
	public void Construct(UIService uiService, SignalBus signalBus, GameSave gameSave)
	{
		_uiService = uiService;
		_gameSave = gameSave;
		signalBus.Subscribe<SignalEnableNotificationDot>(ShowNotificationDot);
	}

	private void OnEnable()
	{
		notificationDot.SetActive(_gameSave.ShopContext.TimePanelIsOpened);
	}

	private void ShowNotificationDot(SignalEnableNotificationDot signalEnableNotificationDot)
	{
		if (signalEnableNotificationDot.DotType == NotificationDotType.ShopButton)
		{
			notificationDot.SetActive(signalEnableNotificationDot.State);
		}
	}

	public void OnButtonShopClicked()
	{
		_uiService.OpenPanel<ShopPanel>();
	}
}
