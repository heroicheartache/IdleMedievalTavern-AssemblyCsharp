using UnityEngine;
using UnityEngine.UI;

public class CustomerProgressBar : MonoBehaviour
{
	[SerializeField]
	private Image filler;

	public void ShowAndSetValue(float value)
	{
		Show();
		SetValue(value);
	}

	public void SetValue(float value)
	{
		filler.fillAmount = value;
	}

	public void Show()
	{
		gameObject.SetActive(value: true);
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}
}
