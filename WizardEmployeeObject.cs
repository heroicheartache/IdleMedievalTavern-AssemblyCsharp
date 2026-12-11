using UnityEngine;

public class WizardEmployeeObject : EmployeeObject
{
	[SerializeField]
	private GameObject scrollEffectParticles;

	private static readonly int IsSitClerkWriting = Animator.StringToHash("isSit_ClerkWriting");

	private void Update()
	{
		bool active = animator.GetBool(IsSitClerkWriting);
		scrollEffectParticles.SetActive(active);
	}
}
