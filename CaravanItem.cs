using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CaravanItem : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _textPrice;

	[SerializeField]
	private TextMeshProUGUI _textName;

	[SerializeField]
	private Image _image;

	public void Init(string contentValue, string name, Sprite icon)
	{
		_textPrice.text = contentValue;
		_textName.text = name;
		_image.sprite = icon;
	}
}
