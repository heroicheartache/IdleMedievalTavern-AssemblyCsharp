using System;
using UnityEngine;

public class CustomerAnimatorEventReceiver : MonoBehaviour
{
	[SerializeField]
	private CustomerObject customerObject;

	public event Action<CustomerObject> OnPlayingStart;

	public event Action<CustomerObject> OnPlayingFinish;

	public void CallPlayingStart()
	{
		OnPlayingStart?.Invoke(customerObject);
	}

	public void CallPlayingFinish()
	{
		OnPlayingFinish?.Invoke(customerObject);
	}
}
