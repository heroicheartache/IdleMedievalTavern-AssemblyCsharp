using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class QuestNotificationContainer : MonoBehaviour
{
	[SerializeField]
	private Button[] questTableButtons;

	private SignalBus _signalBus;

	private RoomsHolder _roomHolder;

	[Inject]
	private void Construct(SignalBus signalBus, RoomsHolder roomsHolder)
	{
		_signalBus = signalBus;
		_roomHolder = roomsHolder;
	}

	private IEnumerator Start()
	{
		Button[] array = questTableButtons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < questTableButtons.Length; j++)
		{
			int index = j;
			questTableButtons[j].onClick.AddListener(() =>
			{
				OnQuestTableButtonClick(index);
			});
		}
		_signalBus.Subscribe<SignalQuestReadyStatusUpdate>(OnQuestReadyStatusUpdate);
		yield return new WaitForSeconds(1f);
		UpdateButtons();
	}

	private void OnQuestReadyStatusUpdate(SignalQuestReadyStatusUpdate signal)
	{
		UpdateButtons();
	}

	private void UpdateButtons()
	{
		List<int> readyTableIndexes = _roomHolder.GetFirstOrDefaultRoom<QuestRoomObject>().GetReadyTableIndexes();
		for (int i = 0; i < questTableButtons.Length; i++)
		{
			questTableButtons[i].gameObject.SetActive(readyTableIndexes.Contains(i));
		}
	}

	private void OnQuestTableButtonClick(int tableIndex)
	{
		_roomHolder.GetFirstOrDefaultRoom<QuestRoomObject>().GetTableObject(tableIndex).HandleInput();
	}
}
