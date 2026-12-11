using UnityEngine;

public class AxeThrowingPlaceObjectBalloon : AxeThrowingPlaceObject
{
	[SerializeField]
	private GameObject balloon;

	[SerializeField]
	private ParticleSystem explosionParticles;

	public override void ResetState()
	{
		SetBalloonActive(value: true);
	}

	public override void OnCustomerPlayingAnimationStart()
	{
		explosionParticles.Stop(withChildren: true);
		SetBalloonActive(value: true);
	}

	public override void OnCustomerPlayingAnimationFinish()
	{
		explosionParticles.Play(withChildren: true);
		SetBalloonActive(value: false);
	}

	private void SetBalloonActive(bool value)
	{
		balloon.SetActive(value);
	}
}
