using UnityEngine;

public class AxeThrowingPlaceObjectWatermelon : AxeThrowingPlaceObject
{
	[SerializeField]
	private GameObject watermelonHead;

	[SerializeField]
	private ParticleSystem explosionParticles;

	public override void ResetState()
	{
		SetWatermelonHeadActive(value: true);
	}

	public override void OnCustomerPlayingAnimationStart()
	{
		explosionParticles.Stop(withChildren: true);
		SetWatermelonHeadActive(value: true);
	}

	public override void OnCustomerPlayingAnimationFinish()
	{
		explosionParticles.Play(withChildren: true);
		SetWatermelonHeadActive(value: false);
	}

	private void SetWatermelonHeadActive(bool value)
	{
		watermelonHead.SetActive(value);
	}
}
