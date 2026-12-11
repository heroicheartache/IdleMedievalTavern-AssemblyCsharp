using System;
using System.Collections;
using UnityEngine;

public class TableObject : MonoBehaviour, IWorldInputObject, ICameraFocusable
{
	[SerializeField]
	private EmployeeObject employee;

	[SerializeField]
	private GameObject[] chairs;

	[SerializeField]
	private Vector3 cameraPositionOffset;

	[SerializeField]
	private GameObject focusArrow;

	private Action _onClickDefault;

	private Action _onClickCustom;

	private IEnumerator _focusArrowCoroutine;

	public EmployeeObject Employee => employee;

	public int InputPriority => 1;

	public Vector3 CameraPosition => new Vector3(transform.position.x + cameraPositionOffset.x, 0f, transform.position.z + cameraPositionOffset.z);

	private void Start()
	{
		if (focusArrow != null)
		{
			focusArrow.SetActive(value: false);
		}
	}

	public void ShowFocusArrow(float duration)
	{
		if (_focusArrowCoroutine != null)
		{
			StopCoroutine(_focusArrowCoroutine);
			_focusArrowCoroutine = null;
		}
		_focusArrowCoroutine = IEShowFocusArrow(duration);
		StartCoroutine(_focusArrowCoroutine);
	}

	private IEnumerator IEShowFocusArrow(float duration)
	{
		focusArrow.SetActive(value: true);
		yield return new WaitForSeconds(duration);
		focusArrow.SetActive(value: false);
	}

	public void SetDefaultInputCallback(Action onClick)
	{
		_onClickDefault = onClick;
	}

	public void SetCustomInputCallback(Action onClick)
	{
		_onClickCustom = onClick;
	}

	public void SetChairsNumber(int number)
	{
		for (int i = 0; i < chairs.Length; i++)
		{
			chairs[i].SetActive(i < number);
		}
	}

	public GameObject GetChair(int index)
	{
		return chairs[index];
	}

	public void HandleInput()
	{
		if (_onClickCustom != null)
		{
			_onClickCustom();
			_onClickCustom = null;
		}
		else
		{
			_onClickDefault?.Invoke();
		}
	}
}
