using UnityEngine;

public class CrafterIKHands : MonoBehaviour
{
	public Transform leftHandObj;

	public Transform rightHandObj;

	public Transform attachLeft;

	public Transform attachRight;

	[Range(0f, 1f)]
	public float leftHandPositionWeight;

	[Range(0f, 1f)]
	public float leftHandRotationWeight;

	[Range(0f, 1f)]
	public float rightHandPositionWeight;

	[Range(0f, 1f)]
	public float rightHandRotationWeight;

	public bool canBeUsed;

	private Animator animator;

	private void Start()
	{
		animator = gameObject.GetComponent<Animator>();
	}

	private void OnAnimatorIK(int layerIndex)
	{
		if (leftHandObj != null)
		{
			animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, leftHandPositionWeight);
			animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, leftHandRotationWeight);
			if ((bool)attachLeft)
			{
				animator.SetIKPosition(AvatarIKGoal.LeftHand, attachLeft.position);
				animator.SetIKRotation(AvatarIKGoal.LeftHand, attachLeft.rotation);
			}
		}
		if (rightHandObj != null)
		{
			animator.SetIKPositionWeight(AvatarIKGoal.RightHand, rightHandPositionWeight);
			animator.SetIKRotationWeight(AvatarIKGoal.RightHand, rightHandRotationWeight);
			if ((bool)attachRight)
			{
				animator.SetIKPosition(AvatarIKGoal.RightHand, attachRight.position);
				animator.SetIKRotation(AvatarIKGoal.RightHand, attachRight.rotation);
			}
		}
	}
}
