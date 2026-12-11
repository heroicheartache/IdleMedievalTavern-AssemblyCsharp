using System;
using System.Collections;
using UnityEngine;

public class NoSequenceWaitingHallObject : BaseWaitingHallObject
{
	private int _sitCustomers;

	public override IEnumerator PutCustomer(CustomerObject customerObject)
	{
		customerObject.SetCurrentRoomStateWaitingHallId(Id);
		GameObject freePoint = GetFreePoint(customerObject);
		customerObject.SetCurrentRoomStateWaitingHallPlaceId(Array.IndexOf(points, freePoint));
		yield return customerObject.NavMeshAgent.MoveToAndWait(freePoint.transform.position);
		if (shouldSit)
		{
			yield return customerObject.PutOnChair(freePoint);
			_sitCustomers++;
			customerObject.AnimSit_TalkAuto(value: true, () => _sitCustomers > 1);
		}
		while (!_roomObject.TryServeCustomer(customerObject))
		{
			yield return null;
		}
		if (shouldSit)
		{
			customerObject.AnimSit_TalkAuto(value: false, null);
			customerObject.StandUpFromChair(freePoint);
			_sitCustomers--;
		}
		ReleasePoint(freePoint);
		customerObject.SetCurrentRoomStateWaitingHallId(-1);
		customerObject.SetCurrentRoomStateWaitingHallPlaceId(-1);
	}

	public override int FreePointNum()
	{
		int num = 0;
		for (int i = 0; i < Mathf.Min(_occupiedPoints.Length, _maxPlacesLimitation); i++)
		{
			if (_occupiedPoints[i] == null)
			{
				num++;
			}
		}
		return num;
	}

	public override bool IsThereFreePoint(CustomerObject customerObject)
	{
		for (int i = 0; i < Mathf.Min(_occupiedPoints.Length, _maxPlacesLimitation); i++)
		{
			if (_occupiedPoints[i] == null || _occupiedPoints[i] == customerObject)
			{
				return true;
			}
		}
		return false;
	}

	private GameObject GetFreePoint(CustomerObject customerObject)
	{
		for (int i = 0; i < Mathf.Min(_occupiedPoints.Length, _maxPlacesLimitation); i++)
		{
			if (_occupiedPoints[i] == null || _occupiedPoints[i] == customerObject)
			{
				_occupiedPoints[i] = customerObject;
				return points[i];
			}
		}
		return null;
	}
}
