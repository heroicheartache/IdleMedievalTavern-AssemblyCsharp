using System;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TasksPanelItem : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI descText;

	[SerializeField]
	private Image progressBar;

	[SerializeField]
	private TextMeshProUGUI progressBarText;

	[SerializeField]
	private Transform rewardItemContent;

	[SerializeField]
	private GameObject rewardItemTemplate;

	[SerializeField]
	private Button claimRewardButton;

	[SerializeField]
	private Button gotoTaskButton;

	[SerializeField]
	private LocalizationText[] localizationTextArray;

	[SerializeField]
	private ButtonClickSfx[] buttonClickSfxArray;

	private TavernTaskService _tavernTaskService;

	private ResourceLoader _resourceLoader;

	public TaskConfig Task { get; private set; }

	public event Action<TasksPanelItem> OnClaimRewardClick;

	public event Action<TasksPanelItem> OnGotoTaskClick;

	private void Start()
	{
		rewardItemTemplate.SetActive(value: false);
		claimRewardButton.onClick.AddListener(OnButtonClaimRewardClick);
		gotoTaskButton.onClick.AddListener(OnButtonGotoTaskClick);
	}

	public void SetTavernTaskService(TavernTaskService tavernTaskService)
	{
		_tavernTaskService = tavernTaskService;
	}

	public void SetLocalizationManager(LocalizationManager localizationManager)
	{
		LocalizationText[] array = localizationTextArray;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Construct(localizationManager);
		}
	}

	public void SetAudioWrapper(AudioWrapper audioWrapper)
	{
		ButtonClickSfx[] array = buttonClickSfxArray;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Construct(audioWrapper);
		}
	}

	public void SetResourceLoader(ResourceLoader resourceLoader)
	{
		_resourceLoader = resourceLoader;
	}

	public void Init(TaskConfig task)
	{
		Task = task;
		descText.text = _tavernTaskService.GetFormattedTaskDesc(task);
		progressBar.fillAmount = _tavernTaskService.GetNormalizedTaskProgress(task);
		progressBarText.text = _tavernTaskService.GetFormattedTaskProgress(task);
		List<(CurrencyType, BigInteger)> list = new List<(CurrencyType, BigInteger)>();
		if (task.RewardCoins > 0L)
		{
			list.Add((CurrencyType.Coins, task.RewardCoins));
		}
		if (task.RewardGems > 0L)
		{
			list.Add((CurrencyType.Gems, task.RewardGems));
		}
		foreach (var item in list)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(rewardItemTemplate, rewardItemContent);
			gameObject.SetActive(value: true);
			CurrencyItem component = gameObject.GetComponent<CurrencyItem>();
			component.Construct(_resourceLoader);
			component.Init(item.Item1, item.Item2);
		}
		claimRewardButton.gameObject.SetActive(_tavernTaskService.IsTaskCompleted(task));
		gotoTaskButton.gameObject.SetActive(!_tavernTaskService.IsTaskCompleted(task));
	}

	private void OnButtonClaimRewardClick()
	{
		OnClaimRewardClick?.Invoke(this);
	}

	private void OnButtonGotoTaskClick()
	{
		OnGotoTaskClick?.Invoke(this);
	}
}
