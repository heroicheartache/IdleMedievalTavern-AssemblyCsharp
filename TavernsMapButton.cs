using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TavernsMapButton : MonoBehaviour
{
	[SerializeField]
	private Button button;

	[SerializeField]
	private GameObject notificationDot;

	private SignalBus _signalBus;

	private UIService _uiService;

	private GameSave _gameSave;

	private SteamAchievments _steamAchievments;

	[Inject]
	public void Construct(SignalBus signalBus, UIService uiService, GameSave gameSave, SteamAchievments steamAchievments)
	{
		_signalBus = signalBus;
		_uiService = uiService;
		_gameSave = gameSave;
		_steamAchievments = steamAchievments;
		_signalBus.Subscribe<SignalNewTavernAvailable>(OnNewTavernAvailable);
	}

	private void Start()
	{
		UpdateNotificationDot();
		button.onClick.AddListener(OnButtonClick);
	}

	private void OnButtonClick()
	{
		_uiService.PushPanel<TavernsMapPanel>();
		StartCoroutine(IEUpdateNotificationDot(0.1f));
	}

	private void UpdateNotificationDot()
	{
		bool active = false;
		int maxTavernNumber = _gameSave.SimpleValues.MaxTavernNumber;
		for (int i = 1; i <= maxTavernNumber; i++)
		{
			if (_gameSave.SimpleValues.GetIsNewTavern(i))
			{
				active = true;
				break;
			}
		}
		notificationDot.SetActive(active);
	}

	private IEnumerator IEUpdateNotificationDot(float delay)
	{
		yield return new WaitForSeconds(delay);
		UpdateNotificationDot();
	}

	private void OnNewTavernAvailable()
	{
		_steamAchievments.UpdateAchievment("award_tavern", _gameSave.SimpleValues.TavernNumber);
		UpdateNotificationDot();
	}
}
