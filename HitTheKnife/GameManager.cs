using System.Collections;
using System.Numerics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

namespace HitTheKnife;

public class GameManager : MonoBehaviour
{
	private enum GameLayers
	{
		Target = 11,
		Knife
	}

	[SerializeField]
	private Level[] levels;

	[SerializeField]
	private Knife knifeTemplate;

	[SerializeField]
	private GameObject targetPoint;

	[SerializeField]
	private GameObject knifePoint;

	[SerializeField]
	private GameObject returnToMapButton;

	[SerializeField]
	private GameObject loadingScreen;

	[SerializeField]
	private Image loadingProgress;

	private KnifeMinigameService knifeMinigameService;

	private GameSave gameSave;

	private UIService uiService;

	private Target targetTemplate;

	private Level currentLevel;

	private AudioWrapper audioWrapper;

	private SignalBus signalBus;

	private AnalyticsService analytics;

	private DailyTaskService _dailyTaskService;

	private int currentLevelIndex;

	private int currentMinilevelIndex;

	private int usedExtraLives;

	private bool uploadMiniLevel;

	private Target currentTarget;

	private Knife currentKnife;

	[Inject]
	public void Construct(UIService _uIService, AudioWrapper _audioWrapper, SignalBus _signalBus, GameSave _gameSave, KnifeMinigameService _knifeMinigameService, AnalyticsService _analytics, DailyTaskService dailyTaskService)
	{
		uiService = _uIService;
		audioWrapper = _audioWrapper;
		signalBus = _signalBus;
		gameSave = _gameSave;
		knifeMinigameService = _knifeMinigameService;
		analytics = _analytics;
		_dailyTaskService = dailyTaskService;
	}

	private IEnumerator Start()
	{
		loadingProgress.fillAmount = 0f;
		loadingScreen.SetActive(value: true);
		while (loadingProgress.fillAmount < 1f)
		{
			loadingProgress.fillAmount = Mathf.Clamp01(loadingProgress.fillAmount + 0.2f);
			yield return new WaitForSecondsRealtime(0.1f);
		}
		int tavernNumber = gameSave.SimpleValues.TavernNumber;
		int eventNumber = knifeMinigameService.GetEventNumber();
		BigInteger otherTavernRating = gameSave.Currencies.GetOtherTavernRating(tavernNumber);
		analytics.SendMinigameEnteringEvent(eventNumber, tavernNumber, otherTavernRating);
		audioWrapper.PlaySimpleMusic("knife_hit_music");
		signalBus.Subscribe<OnKnifeMinigameReloaded>(ResetAndSaveMinigame);
		ResetMinigame();
		loadingScreen.SetActive(value: false);
	}

	private void AddTarget()
	{
		if (currentTarget != null)
		{
			currentTarget.NextMiniLevel -= LoadMiniLevel;
		}
		currentTarget = Object.Instantiate(targetTemplate, targetPoint.transform.position, UnityEngine.Quaternion.identity, null);
		currentTarget.NextMiniLevel += LoadMiniLevel;
		currentTarget.Construct(audioWrapper, signalBus);
	}

	public void AddKnife()
	{
		if (currentKnife != null)
		{
			Object.Destroy(currentKnife);
		}
		currentKnife = Object.Instantiate(knifeTemplate, knifePoint.transform.position, UnityEngine.Quaternion.identity);
		currentKnife.OnTriggerEnter += OnKnifeTriggerEnter;
	}

	public void OnScreenTap()
	{
		if (currentKnife != null && Target.currentState == TargetState.Redy)
		{
			currentKnife.StartMoving();
			audioWrapper.PlaySfx("knife_shoot", is3D: false);
		}
	}

	public void OnReloadClick()
	{
		SceneManager.LoadScene("HitKnife");
	}

	public void StartMinigame()
	{
		SelectLevel(currentLevelIndex);
	}

	public void ResetAndSaveMinigame()
	{
		ResetMinigame();
		SaveMinigame();
	}

	public void LosePanelQuit()
	{
		ResetMinigame();
		uiService.GetPanel<KnifeIndicatorGroup>().Hide();
		uiService.GetPanel<GameplayTopPanel>().Hide();
		StartCoroutine(currentTarget.LoseAnimation());
	}

	public void ShowCurrentLevelPanel()
	{
		uiService.PushPanel<GameplayTopPanel>();
	}

	public void ExitMinigame()
	{
		int tavernNumber = gameSave.SimpleValues.TavernNumber;
		int eventNumber = knifeMinigameService.GetEventNumber();
		BigInteger otherTavernRating = gameSave.Currencies.GetOtherTavernRating(tavernNumber);
		analytics.SendMinigameGameWinrate(eventNumber, currentLevelIndex - 1, usedExtraLives, tavernNumber, otherTavernRating);
		audioWrapper.PlaySimpleMusic("game_music_01");
		SceneManager.LoadScene("Splash");
	}

	public void FullResetMinigame()
	{
		gameSave.Minigame.LastCurrentLevel = 0;
		gameSave.Minigame.LastLevelCompleted = false;
		knifeMinigameService.ResetMinigame();
	}

	private void ResetMinigame()
	{
		GetShield();
		for (int i = 0; i < levels.Length; i++)
		{
			levels[i].ResetLevel();
		}
		currentLevelIndex = 0;
		currentMinilevelIndex = 0;
		if (gameSave.Minigame.CompletedLevels <= levels.Length && gameSave.Minigame.LastCurrentLevel != -1)
		{
			currentLevelIndex = gameSave.Minigame.CompletedLevels;
			if (uploadMiniLevel)
			{
				currentMinilevelIndex = gameSave.Minigame.LastCurrentLevel;
			}
			currentLevel = levels[currentLevelIndex];
			for (int j = 0; j < currentLevelIndex; j++)
			{
				levels[j].End();
			}
			for (int k = 0; k < currentMinilevelIndex; k++)
			{
				targetTemplate = SelectRandomTargetTemplate();
				levels[currentLevelIndex].SaveTarget(targetTemplate);
			}
			currentLevelIndex++;
			uiService.GetPanel<LobbyPanel>().ResetLobbyPanel();
		}
	}

	private Target SelectRandomTargetTemplate()
	{
		int index = Random.Range(0, currentLevel.Targets.Count);
		return currentLevel.Targets[index];
	}

	private void OnKnifeTriggerEnter(int layer)
	{
		currentKnife.OnTriggerEnter -= OnKnifeTriggerEnter;
		switch (layer)
		{
		case 11:
			currentKnife.transform.SetParent(currentTarget.transform);
			audioWrapper.PlaySfx("knife_target", is3D: false);
			currentTarget.TakeDamage(ref currentKnife);
			break;
		case 12:
			Lose();
			return;
		}
		if (!currentLevel.levelСompleted)
		{
			AddKnife();
		}
	}

	private async void Lose()
	{
		currentKnife.KnifeHit(500f);
		audioWrapper.PlaySfx("knofe_obstacle", is3D: false);
		await Task.Delay(500);
		uiService.PushPanel<ContinuePanel>();
		uiService.HidePanelBypassStack<GameplayTopPanel>();
	}

	private void SaveMinigame()
	{
		gameSave.Minigame.CompletedLevels = currentLevelIndex;
		uiService.GetPanel<LobbyPanel>().ShowPanel();
	}

	private async void SelectLevel(int level)
	{
		level = Mathf.Clamp(level, 1, levels.Length + 1);
		currentLevelIndex = level - 1;
		if (currentLevelIndex == levels.Length)
		{
			await Task.Delay(500);
			gameSave.Minigame.LastLevelCompleted = true;
			uiService.PushPanel<WinPanel>();
			uiService.HidePanelBypassStack<GameplayTopPanel>();
		}
		else
		{
			currentLevel = levels[currentLevelIndex];
			LoadLevel();
		}
	}

	private void LoadLevel()
	{
		ShowCurrentLevelPanel();
		AddKnife();
		LoadMiniLevel();
	}

	private void LoadMiniLevel()
	{
		currentMinilevelIndex++;
		if (currentLevel.Targets.Count == 0)
		{
			currentLevel.End();
			currentMinilevelIndex = 0;
			SelectLevel(currentLevelIndex + 2);
			_dailyTaskService.AddTaskValue(DailyTaskType.KnifeHitStage);
			int completedLevels = gameSave.Minigame.CompletedLevels;
			if (levels.Length - currentLevelIndex == 0 && 4 - currentMinilevelIndex == 4)
			{
				ResetMinigame();
			}
			else if (completedLevels >= currentLevelIndex)
			{
				GetShield();
				gameSave.Minigame.CompletedLevels = completedLevels;
			}
			else
			{
				GetShield();
				gameSave.Minigame.CompletedLevels = currentLevelIndex;
			}
		}
		else
		{
			uiService.GetPanel<GameplayTopPanel>().UpdateStage(levels.Length - currentLevelIndex, 4 - currentMinilevelIndex);
			targetTemplate = SelectRandomTargetTemplate();
			AddTarget();
			uiService.GetPanel<KnifeIndicatorGroup>().ShowKnifePanel(targetTemplate);
			StartCoroutine(uiService.GetPanel<KnifeIndicatorGroup>().KnifeIndicationGroupAnimation());
			currentLevel.SaveTarget(targetTemplate);
		}
	}

	private void GetShield()
	{
		int lastCurrentLevel = gameSave.Minigame.LastCurrentLevel;
		int completedLevels = gameSave.Minigame.CompletedLevels;
		if ((lastCurrentLevel < currentMinilevelIndex && completedLevels <= currentLevelIndex) || completedLevels < currentLevelIndex)
		{
			gameSave.Minigame.LastCurrentLevel = currentMinilevelIndex - 1;
		}
	}

	public void AddUsedExtraLive()
	{
		usedExtraLives++;
	}
}
