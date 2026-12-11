using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public abstract class BaseWaitingHallObject : MonoBehaviour
{
	[SerializeField]
	private int id;

	[SerializeField]
	private bool shouldBeVisited;

	[SerializeField]
	protected bool shouldSit;

	[SerializeField]
	protected GameObject[] points;

	[SerializeField]
	private GameObject[] views;

	protected BaseRoomObject _roomObject;

	protected CustomerObject[] _occupiedPoints;

	protected int _maxPlacesLimitation;

	public int MaxNumberOfChairs => points.Length;

	public bool ShouldBeVisited => shouldBeVisited;

	protected int Id => id;

	private void Start()
	{
		_occupiedPoints = new CustomerObject[points.Length];
	}

	private void OnDestroy()
	{
	}

	public void SetRoomObject(BaseRoomObject roomObject)
	{
		_roomObject = roomObject;
	}

	public void SetMaxPlacesLimitation(int maxPlacesLimitation)
	{
		_maxPlacesLimitation = maxPlacesLimitation;
		for (int i = 0; i < views.Length; i++)
		{
			views[i].SetActive(i < _maxPlacesLimitation);
		}
	}

	public abstract IEnumerator PutCustomer(CustomerObject customerObject);

	public void ForcePutCustomer(CustomerObject customerObject, int placeId)
	{
		customerObject.SetCurrentRoomStateWaitingHallId(Id);
		if (_occupiedPoints[placeId] != null && _occupiedPoints[placeId] != customerObject)
		{
			throw new Exception("Unexpected behaviour, place for customer already occupied by another customer, " + $"customerId: {customerObject.GetInstanceID()}\n\r" + "roomObjectId: " + _roomObject.RoomID + "\n\r" + $"waitingHallId: {Id}\n\r" + $"placeId: {placeId}\n\r");
		}
		_occupiedPoints[placeId] = customerObject;
		customerObject.SetCurrentRoomStateWaitingHallPlaceId(placeId);
		customerObject.NavMeshAgent.WarpTo(points[placeId].transform.position);
	}

	public int CountOccupiedPoints()
	{
		return _occupiedPoints.Count((CustomerObject x) => x != null);
	}

	public abstract int FreePointNum();

	public abstract bool IsThereFreePoint(CustomerObject customerObject);

	public bool IsCustomerInsideWaitingHall(CustomerObject customerObject)
	{
		return _occupiedPoints.Count((CustomerObject x) => x == customerObject) > 0;
	}

	protected void ReleasePoint(GameObject point)
	{
		int num = Array.IndexOf(points, point);
		if (num == -1)
		{
			throw new ArgumentException("Invalid point to release, it doesn't included in points array");
		}
		_occupiedPoints[num] = null;
	}
}
