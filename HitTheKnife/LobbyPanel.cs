using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace HitTheKnife;

public class LobbyPanel : UIPanel
{
	[SerializeField]
	private Button playButton;

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private TextMeshProUGUI reloadTimer;

	[SerializeField]
	private GameObject reloadDayCheatBtn;

	[SerializeField]
	private GameObject itemsContent;

	[SerializeField]
	private List<LobbyLevelItem> items = new List<LobbyLevelItem>();

	private List<int> saveLevelPanels;

	private GameManager gameManager;

	private GameSave gameSave;

	private KnifeMinigameService knifeMinigameService;

	private DateTime gameSaveTime;

	private int activePanel;

	private int countClaimedPanels;

	private int lastComplitedMinilevel;

	private bool firstDontActivePanel;

	private bool uploadShield;

	[Inject]
	public void Construct(GameManager _gameManager, GameSave _gameSave, KnifeMinigameService _knifeMinigameService)
	{
		gameManager = _gameManager;
		knifeMinigameService = _knifeMinigameService;
		gameSave = _gameSave;
	}

	public void ShowPanel()
	{
		reloadDayCheatBtn.SetActive(value: false);
		firstDontActivePanel = true;
		gameSaveTime = gameSave.Minigame.LastTimeReloadGame;
		activePanel = gameSave.Minigame.CompletedLevels;
		if (gameSave.Minigame.LastLevelCompleted)
		{
			activePanel++;
		}
		if (uploadShield)
		{
			lastComplitedMinilevel = gameSave.Minigame.LastCurrentLevel;
		}
		else
		{
			lastComplitedMinilevel = 0;
		}
		List<int> list = gameSave.Minigame.ClaimedLevels;
		if (saveLevelPanels == null)
		{
			saveLevelPanels = new List<int>();
		}
		if (list == null)
		{
			list = new List<int>();
		}
		countClaimedPanels = list.Count;
		for (int i = 0; i < items.Count; i++)
		{
			if (saveLevelPanels.Contains(items[i].level))
			{
				continue;
			}
			if (activePanel > i)
			{
				if (countClaimedPanels != saveLevelPanels.Count && countClaimedPanels > i)
				{
					for (int j = 0; j < items.Count; j++)
					{
						if (list.Contains(items[j].level) && !saveLevelPanels.Contains(items[j].level))
						{
							saveLevelPanels.Add(items[j].level);
							items[j].Init(isCompleted: true, isClaimed: true);
						}
					}
				}
				if (!list.Contains(items[i].level))
				{
					items[i].Init(isCompleted: true, isClaimed: false);
				}
			}
			else
			{
				if (firstDontActivePanel)
				{
					items[i].HideShild(lastComplitedMinilevel);
					firstDontActivePanel = false;
				}
				items[i].gameObject.SetActive(value: true);
				items[i].Init(isCompleted: false, isClaimed: false);
			}
		}
		UpdateItemsCanvas();
	}

	public void Play()
	{
		gameManager.StartMinigame();
		_uiService.GetPanel<GameplayTopPanel>().Show();
		_uiService.GetPanel<KnifeIndicatorGroup>().Show();
		Hide();
	}

	public void Close()
	{
		Hide();
		gameManager.ExitMinigame();
	}

	public void OpenClaimedPanel()
	{
		items[countClaimedPanels].gameObject.SetActive(value: true);
		countClaimedPanels++;
	}

	public void ResetLobbyPanel()
	{
		for (int i = 0; i < items.Count; i++)
		{
			items[i].ShowShild();
		}
		saveLevelPanels = new List<int>();
		ShowPanel();
	}

	private void Start()
	{
		playButton.onClick.AddListener(Play);
		closeButton.onClick.AddListener(Close);
	}

	private void OnEnable()
	{
		ShowPanel();
	}

	private void Update()
	{
		reloadTimer.text = knifeMinigameService.GetTimeToReload();
	}

	private void OnDestroy()
	{
		gameSave.Minigame.LastTimeReloadGame = gameSaveTime;
	}

	public void UpdateItemsCanvas()
	{
		int num = 0;
		for (int i = 0; i < items.Count; i++)
		{
			if (!items[i].gameObject.activeSelf)
			{
				num++;
			}
		}
		itemsContent.SetActive(num != items.Count);
	}
}
