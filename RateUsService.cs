using UnityEngine;
using Zenject;

public class RateUsService : MonoBehaviour
{
	[Inject]
	private UIService _uiService;

	[Inject]
	private GameSave _gameSave;

	private void Start()
	{
	}
}
