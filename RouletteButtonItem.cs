using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RouletteButtonItem : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _buttonText;

	[field: SerializeField]
	public RouletteButtonType ButtonType { get; private set; }

	[field: SerializeField]
	public Button Button { get; private set; }

	public void Init(string text)
	{
		_buttonText.text = text;
	}
}
