using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TavernRouletteButton : MonoBehaviour
{
	[SerializeField]
	private Image _notificationDot;

	private UIService _uiService;

	private GameSave _gameSave;

	[Inject]
	public void Construct(UIService uiService, SignalBus signalBus, GameSave gameSave)
	{
		_uiService = uiService;
		_gameSave = gameSave;
		signalBus.Subscribe<SignalEnableNotificationDot>(EnableNotificationDot);
	}

	private void OnEnable()
	{
		_notificationDot.gameObject.SetActive(_gameSave.Roulette.TryCount > 0);
	}

	public void OnButtonRouletteClicked()
	{
		_uiService.OpenPanel<RoulettePanel>();
	}

	private void EnableNotificationDot(SignalEnableNotificationDot signalEnableNotificationDot)
	{
		if (signalEnableNotificationDot.DotType == NotificationDotType.RouletteButton)
		{
			_notificationDot.gameObject.SetActive(signalEnableNotificationDot.State);
		}
	}
}
