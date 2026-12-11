using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class RateUsPanel : UIPanel
{
	[SerializeField]
	private Button submitButton;

	[SerializeField]
	private GameObject[] filledStars;

	[Inject]
	private AnalyticsService _analyticsService;

	[Inject]
	private GameSave _gameSave;

	private int stars;

	public override void Show()
	{
		base.Show();
		submitButton.interactable = false;
		GameObject[] array = filledStars;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
	}

	public void OnButtonStar_Click(int number)
	{
		stars = number;
		submitButton.interactable = true;
		for (int i = 0; i < filledStars.Length; i++)
		{
			filledStars[i].SetActive(i < number);
		}
	}

	public void OnButtonSubmit_Click()
	{
		_ = stars;
		_ = 3;
		_analyticsService.SendRateUsEvent(stars);
		_gameSave.SimpleValues.SetCustomValue("app_rated", 1);
		OnButtonClose_Click();
	}

	public void OnButtonClose_Click()
	{
		_uiService.PopPanel();
	}
}
