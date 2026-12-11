using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

[DefaultExecutionOrder(-1000)]
public class TutorialScenario2 : MonoBehaviour, ITutorialScenario
{
	[SerializeField]
	private GameObject hint1_1_welcome;

	[SerializeField]
	private GameObject hint_new_tavern;

	private const int EventFirstNewTavernTutorialStageNumber = -1;

	private readonly List<int> _subscribedEventTutorialStages = new List<int>();

	private GameSave _gameSave;

	private SignalBus _signalBus;

	private UIService _uiService;

	private CameraInput _cameraInput;

	private AnalyticsService _analytics;

	private AudioWrapper _audioWrapper;

	private WorldInputService _worldInputService;

	[Inject]
	public void Construct(GameSave gameSave, SignalBus signalBus, UIService uiService, CameraInput cameraInput, AnalyticsService analytics, AudioWrapper audioWrapper, WorldInputService worldInputService)
	{
		_gameSave = gameSave;
		_signalBus = signalBus;
		_uiService = uiService;
		_cameraInput = cameraInput;
		_analytics = analytics;
		_audioWrapper = audioWrapper;
		_worldInputService = worldInputService;
	}

	private IEnumerator Start()
	{
		CheckNecessaryMechanics();
		yield return new WaitForSeconds(0.5f);
		PlayCurrentTutorialStage();
	}

	private void PlayCurrentTutorialStage()
	{
		CheckNecessaryMechanics();
		if (_gameSave.Tutorial.TutorialStage == 0)
		{
			TutorialStage1();
		}
		EventTutorialStageNewTavern();
	}

	private void CheckNecessaryMechanics()
	{
	}

	private void TutorialStage1()
	{
		_cameraInput.SetCanControl(value: false);
		_worldInputService.SetBlockInputObjects(value: true);
		StartCoroutine(TutorialStage1_Delay());
	}

	private IEnumerator TutorialStage1_Delay()
	{
		_uiService.LockEsc = true;
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint1_1_welcome.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage1_OnTouchClick1);
	}

	private void TutorialStage1_OnTouchClick1()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage1_OnTouchClick1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage1_OnTouchClick1_Delay());
	}

	private IEnumerator TutorialStage1_OnTouchClick1_Delay()
	{
		yield return null;
		hint1_1_welcome.SetActive(value: false);
		_gameSave.Tutorial.TutorialStage++;
		_cameraInput.SetCanControl(value: true);
		_worldInputService.SetBlockInputObjects(value: false);
		PlayCurrentTutorialStage();
		_uiService.LockEsc = false;
	}

	private void EventTutorialStageNewTavern()
	{
		if (_gameSave.Tutorial.TutorialStage >= 1 && !_gameSave.Tutorial.StartedTutorialStages.Contains(-1) && !_subscribedEventTutorialStages.Contains(-1))
		{
			_subscribedEventTutorialStages.Add(-1);
			_signalBus.Subscribe<SignalNewTavernAvailable>(EventTutorialStageNewTavern_OnNewTavernAvailable);
		}
	}

	private void EventTutorialStageNewTavern_OnNewTavernAvailable()
	{
		_signalBus.Unsubscribe<SignalNewTavernAvailable>(EventTutorialStageNewTavern_OnNewTavernAvailable);
		_gameSave.Tutorial.StartedTutorialStages.Add(-1);
		_gameSave.Tutorial.StartedTutorialStages = _gameSave.Tutorial.StartedTutorialStages;
		StartCoroutine(EventTutorialStageNewTavern_OnNewTavernAvailable_Delay());
	}

	private IEnumerator EventTutorialStageNewTavern_OnNewTavernAvailable_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		while (_uiService.IsAnyPanelOpened())
		{
			yield return new WaitForSeconds(0.1f);
		}
		_uiService.LockEsc = true;
		hint_new_tavern.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageNewTavern_OnTouchClick);
	}

	private void EventTutorialStageNewTavern_OnTouchClick()
	{
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_new_tavern.SetActive(value: false);
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageNewTavern_OnTouchClick);
		_uiService.LockEsc = false;
	}
}
