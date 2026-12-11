using UnityEngine;
using Zenject;

public class HeroTeamButton : MonoBehaviour
{
	private UIService _uiService;

	[Inject]
	public void Construct(UIService uiService)
	{
		_uiService = uiService;
	}

	public void OnButtonHeroTeamClicked()
	{
		_uiService.OpenPanel<HeroTeamPanel>();
	}
}
