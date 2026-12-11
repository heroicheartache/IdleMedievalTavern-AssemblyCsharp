using System.Collections;
using UnityEngine;
using Zenject;

public class TutorialScenario4 : MonoBehaviour, ITutorialScenario
{
	[SerializeField]
	private GameObject hint1_1_welcome;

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
}
