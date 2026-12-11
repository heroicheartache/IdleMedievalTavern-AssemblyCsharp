using UnityEngine;

public class AxeThrowingPlaceObjectDummy : AxeThrowingPlaceObject
{
	[SerializeField]
	private GameObject axe;

	public override void ResetState()
	{
		SetAxeEnabled(value: false);
	}

	public override void OnCustomerPlayingAnimationStart()
	{
		SetAxeEnabled(value: false);
	}

	public override void OnCustomerPlayingAnimationFinish()
	{
		SetAxeEnabled(value: true);
	}

	private void SetAxeEnabled(bool value)
	{
		axe.SetActive(value);
	}
}
