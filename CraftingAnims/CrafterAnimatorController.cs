using UnityEngine;
using UnityEngine.Events;

namespace CraftingAnims;

public class CrafterAnimatorController : MonoBehaviour
{
	public UnityEvent OnFootR = new UnityEvent();

	public UnityEvent OnFootL = new UnityEvent();

	public UnityEvent OnStrike = new UnityEvent();

	public CrafterController crafterController;

	private Animator animator;

	private void Awake()
	{
		crafterController = GetComponentInParent<CrafterController>();
		animator = GetComponent<Animator>();
	}

	public void FootR()
	{
		OnFootR.Invoke();
	}

	public void FootL()
	{
		OnFootL.Invoke();
	}

	public void Strike()
	{
		OnStrike.Invoke();
	}

	private void OnAnimatorMove()
	{
		if ((bool)animator && (bool)crafterController && crafterController.isLocked)
		{
			transform.parent.rotation = animator.rootRotation;
			transform.parent.position += animator.deltaPosition;
		}
	}
}
