using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MetaQuestsPanelInProgressItem : MonoBehaviour
{
	public delegate void ForceFinishButtonClickDelegate(MetaQuestsPanelInProgressItem item);

	public delegate void ResultsButtonClickDelegate(MetaQuestsPanelInProgressItem item);

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private Image thumbnailImage;

	[SerializeField]
	private Image timerIconImage;

	[SerializeField]
	private TextMeshProUGUI timerValueText;

	[SerializeField]
	private TextMeshProUGUI rewardCoinsText;

	[SerializeField]
	private Button forceFinishButton;

	[SerializeField]
	private Button resultsButton;

	[SerializeField]
	private LocalizationText[] textsToLocalize;

	private MetaQuestsService _metaQuestsService;

	public MetaQuestInProgress Quest { get; private set; }

	public event ForceFinishButtonClickDelegate OnForceFinishButtonClick;

	public event ResultsButtonClickDelegate OnResultsButtonClick;

	private void Start()
	{
		forceFinishButton.onClick.AddListener(OnButtonForceFinishClick);
		resultsButton.onClick.AddListener(OnButtonResultsClick);
	}

	public void SetMetaQuestService(MetaQuestsService metaQuestsService)
	{
		_metaQuestsService = metaQuestsService;
	}

	public void SetLocalizationManager(LocalizationManager localizationManager)
	{
		LocalizationText[] array = textsToLocalize;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Construct(localizationManager);
		}
	}

	public void SetQuest(MetaQuestInProgress quest)
	{
		Quest = quest;
	}

	public void UpdateView()
	{
		MetaQuest quest = Quest.quest;
		titleText.text = _metaQuestsService.GetLocalizedName(quest.id);
		thumbnailImage.sprite = _metaQuestsService.GetThumbnailSprite(quest.id);
		rewardCoinsText.text = (quest.costIncreased ? (quest.coinsReward * 2) : quest.coinsReward).Format();
		UpdateTimerView(Quest);
		UpdateForceFinishButton(Quest);
		UpdateResultsButton(Quest);
	}

	public void UpdateTimerView(MetaQuestInProgress metaQuestInProgress)
	{
		MetaQuest quest = metaQuestInProgress.quest;
		DateTime startTime = metaQuestInProgress.startTime;
		TimeSpan timeSpan = startTime.AddSeconds(quest.completeDuration) - DateTime.UtcNow;
		if (timeSpan.TotalSeconds > 0.0)
		{
			timerIconImage.gameObject.SetActive(value: true);
			timerValueText.gameObject.SetActive(value: true);
			string text = $"{(int)timeSpan.TotalHours:00}:{timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
			timerValueText.text = text;
		}
		else
		{
			timerIconImage.gameObject.SetActive(value: false);
			timerValueText.gameObject.SetActive(value: false);
		}
	}

	public void UpdateForceFinishButton(MetaQuestInProgress metaQuestInProgress)
	{
		MetaQuest quest = metaQuestInProgress.quest;
		DateTime startTime = metaQuestInProgress.startTime;
		DateTime dateTime = startTime.AddSeconds(quest.completeDuration);
		if (DateTime.UtcNow < dateTime)
		{
			forceFinishButton.gameObject.SetActive(value: true);
		}
		else
		{
			forceFinishButton.gameObject.SetActive(value: false);
		}
	}

	public void UpdateResultsButton(MetaQuestInProgress metaQuestInProgress)
	{
		MetaQuest quest = metaQuestInProgress.quest;
		DateTime startTime = metaQuestInProgress.startTime;
		DateTime dateTime = startTime.AddSeconds(quest.completeDuration);
		resultsButton.gameObject.SetActive(DateTime.UtcNow >= dateTime);
	}

	private void OnButtonForceFinishClick()
	{
		OnForceFinishButtonClick?.Invoke(this);
	}

	private void OnButtonResultsClick()
	{
		OnResultsButtonClick?.Invoke(this);
	}
}
