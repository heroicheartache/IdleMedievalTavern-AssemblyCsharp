using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ModestTree;
using UnityEngine;

public class RoomsHolder : MonoBehaviour
{
	[SerializeField]
	private BaseRoomObject[] rooms;

	private static RoomsHolder _instance;

	public static RoomsHolder I => _instance;

	private void Start()
	{
		_instance = this;
	}

	public List<BaseRoomObject> GetAllRooms()
	{
		return rooms.ToList();
	}

	public T GetFirstOrDefaultRoom<T>() where T : BaseRoomObject
	{
		return (T)rooms.FirstOrDefault((BaseRoomObject x) => x.GetType() == typeof(T));
	}

	public BaseRoomObject GetRoomByServedNeeds(CustomerNeeds needs, bool includeUnavailable = false)
	{
		List<BaseRoomObject> list = rooms.Where((BaseRoomObject x) => x.ServedNeeds == needs && (includeUnavailable || (!x.IsBuyingBlocked && !x.IsRoomBlocked))).ToList();
		int index = Random.Range(0, list.Count);
		return list[index];
	}

	public BaseRoomObject GetRoom(string roomID)
	{
		return rooms.FirstOrDefault((BaseRoomObject x) => x.RoomID.Equals(roomID));
	}

	public BigInteger GetProfitFromAllRooms()
	{
		return rooms.Aggregate(0, (BigInteger current, BaseRoomObject room) => current + room.GetProfitSum());
	}

	public BaseRoomObject GetNextOpenRoom(BaseRoomObject current)
	{
		int num = MiscExtensions.IndexOf(rooms, current);
		num++;
		if (num == rooms.Length)
		{
			num = 0;
		}
		int num2 = num;
		while (rooms[num2].IsRoomBlocked)
		{
			num2 = ((num2 != rooms.Length - 1) ? (num2 + 1) : 0);
		}
		return rooms[num2];
	}

	public BaseRoomObject GetPrevOpenRoom(BaseRoomObject current)
	{
		int num = MiscExtensions.IndexOf(rooms, current);
		num--;
		if (num == -1)
		{
			num = rooms.Length - 1;
		}
		int num2 = num;
		while (rooms[num2].IsRoomBlocked)
		{
			num2 = ((num2 != 0) ? (num2 - 1) : (rooms.Length - 1));
		}
		return rooms[num2];
	}
}
