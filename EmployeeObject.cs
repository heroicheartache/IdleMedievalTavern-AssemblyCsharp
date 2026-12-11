using System;
using System.Collections;
using UnityEngine;

public class EmployeeObject : MonoBehaviour
{
	[SerializeField]
	protected Animator animator;

	[SerializeField]
	private string workAnimation;

	[SerializeField]
	private CustomerProgressBar progressBar;

	private CustomerObject _customerObject;

	private IEnumerator _autoTalkCoroutine;

	private static readonly int IsSit_ClerkAction = Animator.StringToHash("isSit_ClerkAction");

	private static readonly int IsSit_Idle = Animator.StringToHash("isSit_Idle");

	private static readonly int IsSit_Talk = Animator.StringToHash("isSit_Talk");

	public bool IsWorking => _customerObject != null;

	public CustomerProgressBar ProgressBar => progressBar;

	private void Start()
	{
		AnimWork(value: false);
	}

	private void OnEnable()
	{
		AnimWork(value: false);
	}

	public void BindCharacter(CustomerObject customerObject)
	{
		_customerObject = customerObject;
	}

	public IEnumerator ServeCustomer(float time)
	{
		AnimWork(value: true);
		yield return new WaitForSeconds(time);
		AnimWork(value: false);
		_customerObject = null;
	}

	public void AnimWork(bool value)
	{
		animator.SetBool(IsSit_ClerkAction, !value);
		animator.SetBool(workAnimation, value);
	}

	public void AnimSit_TalkAuto(bool value, Func<bool> talkCondition)
	{
		if (_autoTalkCoroutine != null)
		{
			StopCoroutine(_autoTalkCoroutine);
			_autoTalkCoroutine = null;
		}
		if (value)
		{
			_autoTalkCoroutine = AnimSit_TalkAutoCoroutine(talkCondition);
			StartCoroutine(_autoTalkCoroutine);
		}
		else
		{
			animator.SetBool(IsSit_Talk, value: false);
			animator.SetBool(IsSit_Idle, value: false);
			animator.SetBool(IsSit_ClerkAction, value: true);
		}
	}

	private IEnumerator AnimSit_TalkAutoCoroutine(Func<bool> talkCondition)
	{
		float minDelay = 2f;
		float maxDelay = 4f;
		float minTalk = 2f;
		float maxTalk = 4f;
		while (gameObject.activeSelf)
		{
			animator.SetBool(IsSit_ClerkAction, value: false);
			animator.SetBool(IsSit_Talk, value: false);
			animator.SetBool(IsSit_Idle, value: true);
			yield return new WaitForSeconds(UnityEngine.Random.Range(minDelay, maxDelay));
			if (talkCondition == null || talkCondition())
			{
				animator.SetBool(IsSit_ClerkAction, value: false);
				animator.SetBool(IsSit_Talk, value: true);
				animator.SetBool(IsSit_Idle, value: false);
			}
			yield return new WaitForSeconds(UnityEngine.Random.Range(minTalk, maxTalk));
		}
	}
}
