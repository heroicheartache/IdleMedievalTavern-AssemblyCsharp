using HitTheKnife;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class MinigameButton : MonoBehaviour
{
	[SerializeField]
	private GameObject buttonGO;

	[SerializeField]
	private TextMeshProUGUI reloadTime;

	private SignalBus _signalBus;

	private MetaGameHelper _metaGameHelper;

	private GameSave _gameSave;

	private KnifeMinigameService _minigameService;

	[Inject]
	public void Construct(SignalBus signalBus, MetaGameHelper metaGameHelper, GameSave gameSave, KnifeMinigameService knifeMinigameService)
	{
		_signalBus = signalBus;
		_metaGameHelper = metaGameHelper;
		_gameSave = gameSave;
		_minigameService = knifeMinigameService;
		_signalBus.Subscribe<SignalRatingChanged>(OnRatingChanged);
	}

	private void Start()
	{
		OnRatingChanged();
	}

	private void Update()
	{
		reloadTime.text = _minigameService.GetTimeToReload();
	}

	private void OnRatingChanged()
	{
		int tavernNumber = _gameSave.SimpleValues.TavernNumber;
		buttonGO.SetActive(tavernNumber > 1 || _metaGameHelper.GetRating() >= 1200L);
	}

	public void OnButtonMinigameClicked()
	{
		SceneManager.LoadScene("Minigames/HitKnife/Scenes/HitKnife");
	}
}
