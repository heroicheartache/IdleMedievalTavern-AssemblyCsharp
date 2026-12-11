using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TavernTasksButton : MonoBehaviour
{
	[SerializeField]
	private Button button;

	[SerializeField]
	private Image notificationDot;

	[SerializeField]
	private Image starProgressImage;

	private UIService _uiService;

	private TavernTaskService _tavernTaskService;

	private SignalBus _signalBus;

	private MetaGameHelper _metaGameHelper;

	private ITavernLogic _tavernLogic;

	[Inject]
	public void Construct(UIService uiService, TavernTaskService tavernTaskService, SignalBus signalBus, MetaGameHelper metaGameHelper, ITavernLogic tavernLogic)
	{
		_uiService = uiService;
		_tavernTaskService = tavernTaskService;
		_signalBus = signalBus;
		_metaGameHelper = metaGameHelper;
		_tavernLogic = tavernLogic;
	}

	private IEnumerator Start()
	{
		button.onClick.AddListener(OnButtonClick);
		yield return new WaitForSeconds(0.1f);
		UpdateNotificationDot();
		UpdateStarProgress(null);
	}

	private void OnEnable()
	{
		_signalBus.Subscribe<SignalTavernTaskCompleted>(UpdateNotificationDot);
		_signalBus.Subscribe<SignalTavernTaskClaimed>(UpdateNotificationDot);
		_signalBus.Subscribe<ISignalRatingChanged>(UpdateStarProgress);
		UpdateNotificationDot();
	}

	private void OnDisable()
	{
		_signalBus.Unsubscribe<SignalTavernTaskCompleted>(UpdateNotificationDot);
		_signalBus.Unsubscribe<SignalTavernTaskClaimed>(UpdateNotificationDot);
		_signalBus.Unsubscribe<ISignalRatingChanged>(UpdateStarProgress);
	}

	private void OnButtonClick()
	{
		_uiService.PushPanel<TasksPanel>();
	}

	private void UpdateNotificationDot()
	{
		notificationDot.gameObject.SetActive(_tavernTaskService.AreAnyTaskCompleted());
	}

	private void UpdateStarProgress(ISignalRatingChanged signalRatingChanged)
	{
		starProgressImage.fillAmount = (float)_metaGameHelper.GetRating() / (float)_tavernLogic.RatingToOpenNextTavern();
	}
}
