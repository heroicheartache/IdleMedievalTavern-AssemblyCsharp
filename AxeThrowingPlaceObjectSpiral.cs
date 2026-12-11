using UnityEngine;

public class AxeThrowingPlaceObjectSpiral : AxeThrowingPlaceObject
{
	[SerializeField]
	private Animator spiralAnimator;

	[SerializeField]
	private ParticleSystem explosionParticles;

	private static readonly int Bounce = Animator.StringToHash("Bounce");

	public override void ResetState()
	{
		explosionParticles.Stop(withChildren: true);
	}

	public override void OnCustomerPlayingAnimationStart()
	{
		spiralAnimator.SetTrigger(Bounce);
	}

	public override void OnCustomerPlayingAnimationFinish()
	{
		explosionParticles.Play(withChildren: true);
	}
}
