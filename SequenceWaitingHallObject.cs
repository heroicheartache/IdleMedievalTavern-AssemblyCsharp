using System;
using System.Collections;
using UnityEngine;

public class SequenceWaitingHallObject : BaseWaitingHallObject
{
	public override IEnumerator PutCustomer(CustomerObject customerObject)
	{
		customerObject.SetCurrentRoomStateWaitingHallId(Id);
		GameObject freePoint = GetFreePoint(customerObject);
		int currentPointIndex = Array.IndexOf(points, freePoint);
		customerObject.SetCurrentRoomStateWaitingHallPlaceId(currentPointIndex);
		yield return customerObject.NavMeshAgent.MoveToAndWait(freePoint.transform.position);
		customerObject.RotateByDirectionForce(points[0].transform.position - points[^1].transform.position);
		while (currentPointIndex > 0)
		{
			if (IsThereMoreClosestFreePoint(customerObject, currentPointIndex))
			{
				ReleasePoint(freePoint);
				freePoint = GetMoreClosestFreePoint(customerObject, currentPointIndex);
				currentPointIndex = Array.IndexOf(points, freePoint);
				customerObject.SetCurrentRoomStateWaitingHallPlaceId(currentPointIndex);
				yield return customerObject.NavMeshAgent.MoveToAndWait(freePoint.transform.position);
				customerObject.RotateByDirectionForce(points[0].transform.position - points[^1].transform.position);
			}
			yield return null;
		}
		while (!_roomObject.TryServeCustomer(customerObject))
		{
			yield return null;
		}
		ReleasePoint(freePoint);
		customerObject.SetCurrentRoomStateWaitingHallId(-1);
		customerObject.SetCurrentRoomStateWaitingHallPlaceId(-1);
	}

	private bool IsThereMoreClosestFreePoint(CustomerObject customerObject, int currentPointIndex)
	{
		return GetMoreClosestFreePointIndex(customerObject, currentPointIndex) != currentPointIndex;
	}

	private GameObject GetMoreClosestFreePoint(CustomerObject customerObject, int currentPointIndex)
	{
		int moreClosestFreePointIndex = GetMoreClosestFreePointIndex(customerObject, currentPointIndex);
		_occupiedPoints[moreClosestFreePointIndex] = customerObject;
		return points[moreClosestFreePointIndex];
	}

	private int GetMoreClosestFreePointIndex(CustomerObject customerObject, int currentPointIndex)
	{
		int result = currentPointIndex;
		int num = currentPointIndex - 1;
		while (num >= 0 && (!(_occupiedPoints[num] != null) || !(_occupiedPoints[num] != customerObject)))
		{
			result = num;
			num--;
		}
		return result;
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
		return GetFreePointIndex(customerObject) != -1;
	}

	private GameObject GetFreePoint(CustomerObject customerObject)
	{
		if (customerObject.RoomState.WaitingHallPlaceId >= 0)
		{
			if (_occupiedPoints[customerObject.RoomState.WaitingHallPlaceId] != null && _occupiedPoints[customerObject.RoomState.WaitingHallPlaceId] != customerObject)
			{
				throw new Exception("Unexpected behaviour, place for customer already occupied by another customer, customer_uuid: " + customerObject.UniqueId + "\n\rroomObjectId: " + _roomObject.RoomID + "\n\r" + $"waitingHallId: {Id}\n\r" + $"placeId: {customerObject.RoomState.WaitingHallPlaceId}\n\r");
			}
			return points[customerObject.RoomState.WaitingHallPlaceId];
		}
		int freePointIndex = GetFreePointIndex(customerObject);
		_occupiedPoints[freePointIndex] = customerObject;
		return points[freePointIndex];
	}

	private int GetFreePointIndex(CustomerObject customerObject)
	{
		int result = -1;
		int num = Mathf.Min(_occupiedPoints.Length, _maxPlacesLimitation) - 1;
		while (num >= 0 && (!(_occupiedPoints[num] != null) || !(_occupiedPoints[num] != customerObject)))
		{
			result = num;
			num--;
		}
		return result;
	}
}
