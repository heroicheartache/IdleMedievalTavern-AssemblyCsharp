using UnityEngine;
using Zenject;

public class TopToolsPanel : MonoBehaviour
{
	private UIService _uiService;

	[Inject]
	public void Construct(UIService uiService)
	{
		_uiService = uiService;
	}

	public void OnButtonSettingsClicked()
	{
		_uiService.OpenPanel<SettingPanel>();
	}
}
