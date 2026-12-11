using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CustomerVisitService : MonoBehaviour
{
	[SerializeField]
	private EntranceRoutePoint entranceRoutePoint;

	[SerializeField]
	private ExitRoutePoint exitRoutePoint;

	private RoomsHolder _roomsHolder;

	[Inject]
	public void Construct(RoomsHolder roomsHolder)
	{
		_roomsHolder = roomsHolder;
	}

	public void PutCustomerOnRoute(CustomerObject customerObject, CustomerSave? customerSave, bool warpToStart)
	{
		CheckCustomerNeeds(customerObject);
		if (warpToStart)
		{
			customerObject.NavMeshAgent.WarpTo(entranceRoutePoint.RoutePosition);
		}
		IEnumerator routine = MoveCustomerAlongRoute(customerObject, customerSave);
		StartCoroutine(routine);
	}

	private void CheckCustomerNeeds(CustomerObject customerObject)
	{
		List<bool> list = new List<bool>();
		List<CustomerNeeds> needsToRemove = new List<CustomerNeeds>();
		for (int i = 0; i < customerObject.Needs.Count; i++)
		{
			if (_roomsHolder.GetRoomByServedNeeds(customerObject.Needs[i]) != null)
			{
				list.Add(customerObject.ServedNeeds[i]);
			}
			else
			{
				needsToRemove.Add(customerObject.Needs[i]);
			}
		}
		customerObject.Needs.RemoveAll((CustomerNeeds x) => needsToRemove.Contains(x));
		customerObject.SetNeeds(customerObject.Needs, list, customerObject.CurrentNeedsIndex);
	}

	private IEnumerator WaitSavedRoomStateEnd(CustomerObject customerObject, CustomerRoomState roomState)
	{
		BaseRoomObject room = _roomsHolder.GetRoom(roomState.RoomId);
		DataCoroutine<bool> serveCustomerCoroutine = new DataCoroutine<bool>(room.ServeCustomer(customerObject));
		yield return serveCustomerCoroutine.Run();
		HandleCustomerServeResult(customerObject, serveCustomerCoroutine.Result);
		customerObject.SetCurrentRoomId(string.Empty);
	}

	private IEnumerator MoveCustomerAlongRoute(CustomerObject customerObject, CustomerSave? customerSave)
	{
		yield return new WaitForSeconds(0.01f);
		customerObject.NavMeshAgent.enabled = true;
		if (customerSave.HasValue)
		{
			CustomerSave value = customerSave.Value;
			if (!string.IsNullOrEmpty(value.RoomState.RoomId))
			{
				yield return WaitSavedRoomStateEnd(customerObject, value.RoomState);
			}
		}
		Dictionary<BaseRoomObject, int> visitedRoomsHistory = new Dictionary<BaseRoomObject, int>();
		IRoutePoint currentPoint;
		do
		{
			currentPoint = GetNextRoutePoint(customerObject);
			if (currentPoint is BaseRoomObject)
			{
				BaseRoomObject roomObject = (BaseRoomObject)currentPoint;
				if (visitedRoomsHistory.ContainsKey(roomObject))
				{
					visitedRoomsHistory[roomObject]++;
				}
				else
				{
					visitedRoomsHistory.Add(roomObject, 1);
				}
				if (visitedRoomsHistory[roomObject] > 2)
				{
					customerObject.Needs.Clear();
					continue;
				}
				yield return customerObject.NavMeshAgent.MoveToAndWait(currentPoint.RoutePosition);
				customerObject.SetCurrentRoomId(roomObject.RoomID);
				DataCoroutine<bool> serveCustomerCoroutine = new DataCoroutine<bool>(roomObject.ServeCustomer(customerObject));
				yield return serveCustomerCoroutine.Run();
				customerObject.SetCurrentRoomId(string.Empty);
				HandleCustomerServeResult(customerObject, serveCustomerCoroutine.Result);
			}
			else
			{
				yield return customerObject.NavMeshAgent.MoveToAndWait(currentPoint.RoutePosition);
			}
		}
		while (currentPoint != exitRoutePoint);
		customerObject.DestroyCustomer();
	}

	private void HandleCustomerServeResult(CustomerObject customerObject, bool serveResult)
	{
		if (!serveResult)
		{
			customerObject.ServeNeeds(customerObject.Needs[customerObject.CurrentNeedsIndex]);
			customerObject.Emote.ShowAngry(3f);
		}
		else
		{
			customerObject.Emote.ShowHappy(3f);
		}
	}

	private IRoutePoint GetNextRoutePoint(CustomerObject customerObject)
	{
		if (customerObject.Needs.Count == 0 || customerObject.CountRemainingNeeds() == 0)
		{
			return exitRoutePoint;
		}
		CustomerNeeds needs = customerObject.Needs[customerObject.CurrentNeedsIndex];
		IRoutePoint roomByServedNeeds = _roomsHolder.GetRoomByServedNeeds(needs);
		return roomByServedNeeds ?? exitRoutePoint;
	}
}
