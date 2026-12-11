using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class DailyGoalsItem : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI progressValueText;

	[SerializeField]
	private TextMeshProUGUI goalText;

	[SerializeField]
	private GameObject completedText;

	[SerializeField]
	private GameObject completedIcon;

	[SerializeField]
	private Button refreshGoalButton;

	[SerializeField]
	private GameObject refreshPanel;

	[SerializeField]
	private Image goalIcon;

	[SerializeField]
	private Image progressValue;

	private AdvertisementService _advertisementService;

	private LocalizationManager _localizationManager;

	private DailyTaskService _dailyTaskService;

	private PurchaseManager _purchaseManager;

	private ResourceLoader _resourceLoader;

	private GameSave _gameSave;

	private UIService _uiService;

	private bool _isComplited;

	private int _index;

	[Inject]
	public void Construct(LocalizationManager localizationManager, AdvertisementService advertisementService, DailyTaskService dailyTaskService, PurchaseManager purchaseManager, ResourceLoader resourceLoader, GameSave gameSave, UIService uiService)
	{
		_advertisementService = advertisementService;
		_localizationManager = localizationManager;
		_dailyTaskService = dailyTaskService;
		_purchaseManager = purchaseManager;
		_resourceLoader = resourceLoader;
		_gameSave = gameSave;
		_uiService = uiService;
		refreshGoalButton.onClick.AddListener(RefreshClick);
	}

	public void Init(int index)
	{
		_index = index;
		goalText.text = string.Format(ParseTaskDescriptionTags(_localizationManager.GetText(_gameSave.DailyTask.ActiveTasks[_index].TaskType)), _gameSave.DailyTask.TargetValue[_index]);
		progressValueText.text = $"{_gameSave.DailyTask.CurrentValues[_index]} / {_gameSave.DailyTask.TargetValue[_index]}";
		_isComplited = _gameSave.DailyTask.CurrentValues[_index] >= _gameSave.DailyTask.TargetValue[_index];
		progressValue.fillAmount = (float)_gameSave.DailyTask.CurrentValues[_index] / (float)_gameSave.DailyTask.TargetValue[_index];
		goalIcon.sprite = _resourceLoader.GetDailySprite(_gameSave.DailyTask.ActiveTasks[_index].TaskType);
		ContentActivate();
	}

	public bool GetComplitedPanel()
	{
		return _isComplited;
	}

	private void ContentActivate()
	{
		completedText.SetActive(_isComplited);
		completedIcon.SetActive(_isComplited);
		progressValueText.gameObject.SetActive(!_isComplited);
		refreshGoalButton.gameObject.SetActive(!_isComplited);
	}

	private void RefreshClick()
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnPurchasingAdsGoodsFinished;
		_advertisementService.ShowRewardedVideo(PurchaseManager.AdsGoods.RefreshDailyTask, _uiService);
	}

	private void OnPurchasingAdsGoodsFinished(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= OnPurchasingAdsGoodsFinished;
		if (isSuccess)
		{
			List<DailyTaskConfig> activeTasks = _gameSave.DailyTask.ActiveTasks;
			List<int> currentValues = _gameSave.DailyTask.CurrentValues;
			List<int> targetValue = _gameSave.DailyTask.TargetValue;
			_gameSave.DailyTask.ActiveTasks[_index] = _dailyTaskService.GetNewRandomTask();
			_gameSave.DailyTask.CurrentValues[_index] = 0;
			_gameSave.DailyTask.TargetValue[_index] = Random.Range(_gameSave.DailyTask.ActiveTasks[_index].MinValue, _gameSave.DailyTask.ActiveTasks[_index].MaxValue + 1);
			_gameSave.DailyTask.ActiveTasks = activeTasks;
			_gameSave.DailyTask.CurrentValues = currentValues;
			_gameSave.DailyTask.TargetValue = targetValue;
			Init(_index);
		}
	}

	private string ParseTaskDescriptionTags(string rawString)
	{
		return rawString.Replace("<cb>", "<color=#FF2400><b>").Replace("<ce>", "</color></b>");
	}
}
