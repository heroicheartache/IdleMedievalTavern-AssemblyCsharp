using UnityEngine;
using Zenject;

public class EquipmentStoreButton : MonoBehaviour
{
	private UIService _uiService;

	[Inject]
	public void Construct(UIService uiService)
	{
		_uiService = uiService;
	}

	public void OnButtonEquipmentStoreClicked()
	{
		_uiService.OpenPanel<EquipmentStorePanel>();
	}
}
