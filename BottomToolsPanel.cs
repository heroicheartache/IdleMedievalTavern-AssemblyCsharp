using UnityEngine;
using Zenject;

public class BottomToolsPanel : MonoBehaviour
{
	private UIService _uiService;

	[Inject]
	public void Construct(UIService uiService)
	{
		_uiService = uiService;
	}

	public void OnButtonShopClicked()
	{
		_uiService.OpenPanel<ShopPanel>();
	}
}
