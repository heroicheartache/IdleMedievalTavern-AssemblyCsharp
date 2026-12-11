using System;
using TMPro;
using UnityEngine;
using Zenject;

public class MetaQuestsButton : MonoBehaviour
{
	[SerializeField]
	private GameObject notDot;

	[SerializeField]
	private TextMeshProUGUI amountText;

	private SignalBus _signalBus;

	private UIService _uiService;

	private MetaQuestsService _metaQuestsService;

	[Inject]
	public void Construct(SignalBus signalBus, UIService uiService, MetaQuestsService metaQuestsService)
	{
		_signalBus = signalBus;
		_uiService = uiService;
		_metaQuestsService = metaQuestsService;
	}

	private void Start()
	{
		_signalBus.Subscribe<SignalMetaQuestsInProgressChanged>(UpdateView);
		_signalBus.Subscribe<SignalAnyInProgressQuestTimeUpdate>(UpdateView);
		UpdateNotificationDot();
		UpdateQuestsInProgressCounter();
	}

	private void UpdateView()
	{
		UpdateNotificationDot();
		UpdateQuestsInProgressCounter();
	}

	private void UpdateNotificationDot()
	{
		bool active = false;
		foreach (MetaQuestInProgress currentInProgressQuest in _metaQuestsService.GetCurrentInProgressQuests())
		{
			DateTime startTime = currentInProgressQuest.startTime;
			if ((startTime.AddSeconds(currentInProgressQuest.quest.completeDuration) - DateTime.UtcNow).TotalSeconds <= 0.0)
			{
				active = true;
				break;
			}
		}
		notDot.SetActive(active);
	}

	private void UpdateQuestsInProgressCounter()
	{
		int count = _metaQuestsService.GetCurrentInProgressQuests().Count;
		amountText.text = count.ToString();
		amountText.gameObject.SetActive(count > 0);
	}

	public void OnButtonMetaQuestsClicked()
	{
		_uiService.OpenPanel<MetaQuestsPanel>();
	}
}
