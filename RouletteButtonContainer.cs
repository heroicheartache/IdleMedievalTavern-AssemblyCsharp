using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RouletteButtonContainer : MonoBehaviour
{
	[SerializeField]
	private List<RouletteButtonItem> _rouletteButtonItems;

	public RouletteButtonItem GetButtonItem(RouletteButtonType buttonType)
	{
		return _rouletteButtonItems.FirstOrDefault((RouletteButtonItem x) => x.ButtonType == buttonType);
	}

	public void ActiveButton(RouletteButtonType buttonType, string buttonLocaleText = "")
	{
		foreach (RouletteButtonItem rouletteButtonItem in _rouletteButtonItems)
		{
			if (rouletteButtonItem.ButtonType == buttonType)
			{
				rouletteButtonItem.gameObject.SetActive(value: true);
				rouletteButtonItem.Init(buttonLocaleText);
			}
			else
			{
				rouletteButtonItem.gameObject.SetActive(value: false);
			}
		}
	}

	public void UnsubscribeAllButtons()
	{
		_rouletteButtonItems.ForEach((RouletteButtonItem x) =>
		{
			x.Button.onClick.RemoveAllListeners();
		});
	}
}
