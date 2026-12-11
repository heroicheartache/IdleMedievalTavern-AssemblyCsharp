using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace HitTheKnife;

public class WinPanel : UIPanel
{
	[SerializeField]
	private Button closePanel;

	[SerializeField]
	private Button returnToMap;

	[SerializeField]
	private GameObject lobbyPanel;

	private UIService uIService;

	[Inject]
	public void Construct(UIService _uIService)
	{
		uIService = _uIService;
	}

	private void Start()
	{
		closePanel.onClick.AddListener(Hide);
		returnToMap.onClick.AddListener(Hide);
	}

	public override void Show()
	{
		base.Show();
	}

	public override void Hide()
	{
		base.Hide();
		uIService.GetPanel<LobbyPanel>().Show();
		uIService.GetPanel<KnifeIndicatorGroup>().Hide();
	}
}
