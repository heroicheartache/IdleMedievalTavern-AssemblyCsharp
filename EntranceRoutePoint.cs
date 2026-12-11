using UnityEngine;

public class EntranceRoutePoint : MonoBehaviour, IRoutePoint
{
	public Vector3 RoutePosition => transform.position;
}
