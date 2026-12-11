using UnityEngine;
using Zenject;

public class TavernDailyGoalsButton : MonoBehaviour
{
	[SerializeField]
	private GameObject notificationDot;

	private UIService _uiService;

	private GameSave _gameSave;

	private DailyTaskService _dailyTaskService;

	[Inject]
	public void Construct(UIService uiService, SignalBus signalBus, GameSave gameSave, DailyTaskService dailyTaskService)
	{
		_uiService = uiService;
		_gameSave = gameSave;
		_dailyTaskService = dailyTaskService;
		signalBus.Subscribe<SignalEnableNotificationDotDailyTask>(EnableNotificationDot);
	}

	private void OnEnable()
	{
		if (_gameSave.DailyTask.IsTakeReward)
		{
			notificationDot.SetActive(value: false);
		}
		else
		{
			_dailyTaskService.CheckPanel();
		}
	}

	private void EnableNotificationDot(SignalEnableNotificationDotDailyTask signalEnableNotificationDotDailyTask)
	{
		notificationDot.gameObject.SetActive(signalEnableNotificationDotDailyTask.State);
	}

	public void OnButtonClicked()
	{
		_uiService.OpenPanel<DailyGoalsPanel>();
	}
}
