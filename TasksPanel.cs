using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TasksPanel : UIPanel
{
	[SerializeField]
	private TasksPanelItem itemTemplate;

	[SerializeField]
	private Transform itemContent;

	[SerializeField]
	private GameObject noTasksHint;

	[SerializeField]
	private Button closeButton;

	private List<TasksPanelItem> _items = new List<TasksPanelItem>();

	private TavernTaskService _tavernTaskService;

	private ResourceLoader _resourceLoader;

	private SignalBus _signalBus;

	private CameraInput _cameraInput;

	private GameSave _gameSave;

	private LocalizationManager _localizationManager;

	private SteamAchievments _steamAchievments;

	[Inject]
	public void Construct(UIService uiService, TavernTaskService tavernTaskService, SignalBus signalBus, CameraInput cameraInput, LocalizationManager localizationManager, SteamAchievments steamAchievments, GameSave gameSave, ResourceLoader resourceLoader)
	{
		_tavernTaskService = tavernTaskService;
		_signalBus = signalBus;
		_uiService = uiService;
		_cameraInput = cameraInput;
		_localizationManager = localizationManager;
		_resourceLoader = resourceLoader;
		_steamAchievments = steamAchievments;
		_gameSave = gameSave;
	}

	private void Start()
	{
		itemTemplate.gameObject.SetActive(value: false);
		closeButton.onClick.AddListener(OnButtonCloseClick);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalOpenTasksPanel>();
		_signalBus.Subscribe<SignalTavernTaskProgressChange>(Populate);
		_signalBus.Subscribe<SignalTavernTaskCompleted>(Populate);
		_signalBus.Subscribe<SignalTavernTaskClaimed>(Populate);
		Populate();
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Unsubscribe<SignalTavernTaskProgressChange>(Populate);
		_signalBus.Unsubscribe<SignalTavernTaskCompleted>(Populate);
		_signalBus.Unsubscribe<SignalTavernTaskClaimed>(Populate);
	}

	private void Populate()
	{
		foreach (TasksPanelItem item in _items)
		{
			Object.Destroy(item.gameObject);
		}
		_items.Clear();
		if (!_tavernTaskService.AreThereTasksCurrently())
		{
			_steamAchievments.UpdateAchievment("award_upgrade", _gameSave.SimpleValues.TavernNumber);
			noTasksHint.SetActive(value: true);
			return;
		}
		foreach (TaskConfig currentTask in _tavernTaskService.GetCurrentTasks())
		{
			TasksPanelItem tasksPanelItem = Object.Instantiate(itemTemplate, itemContent);
			tasksPanelItem.gameObject.SetActive(value: true);
			tasksPanelItem.SetTavernTaskService(_tavernTaskService);
			tasksPanelItem.SetLocalizationManager(_localizationManager);
			tasksPanelItem.SetAudioWrapper(_audioWrapper);
			tasksPanelItem.SetResourceLoader(_resourceLoader);
			tasksPanelItem.OnClaimRewardClick += OnClaimRewardClick;
			tasksPanelItem.OnGotoTaskClick += OnGotoTaskClick;
			tasksPanelItem.Init(currentTask);
			_items.Add(tasksPanelItem);
		}
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonCloseClick();
	}

	private void OnButtonCloseClick()
	{
		_uiService.PopPanel();
	}

	private void OnClaimRewardClick(TasksPanelItem item)
	{
		_tavernTaskService.ClaimTask(item.Task);
	}

	private void OnGotoTaskClick(TasksPanelItem item)
	{
		_uiService.PopPanel();
		ICameraFocusable taskCameraFocusObject = _tavernTaskService.GetTaskCameraFocusObject(item.Task);
		if (taskCameraFocusObject != null)
		{
			_cameraInput.MoveToTarget(taskCameraFocusObject, 30f, showFocusArrow: true);
		}
	}
}
