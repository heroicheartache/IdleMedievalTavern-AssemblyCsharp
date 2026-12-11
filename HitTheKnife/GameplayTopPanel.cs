using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace HitTheKnife;

public class GameplayTopPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI currentLevelText;

	[SerializeField]
	private Button closeButton;

	private LocalizationManager localizationManager;

	private UIService uiService;

	private GameManager gameManager;

	[Inject]
	public void Construct(LocalizationManager _localizationManager, UIService _uiService, GameManager _gameManager)
	{
		localizationManager = _localizationManager;
		uiService = _uiService;
		gameManager = _gameManager;
	}

	private void Start()
	{
		closeButton.onClick.AddListener(GoToLobbyPanel);
	}

	private void GoToLobbyPanel()
	{
		gameManager.LosePanelQuit();
		uiService.GetPanel<LobbyPanel>().Show();
		Hide();
	}

	public void UpdateStage(int level, int sublevel)
	{
		string text = localizationManager.GetText("minigame_knife_stage");
		currentLevelText.text = localizationManager.GetText($"{text} {level} - {sublevel}");
	}
}
