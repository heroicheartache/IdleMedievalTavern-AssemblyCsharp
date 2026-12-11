using UnityEngine;

public class ExitRoutePoint : MonoBehaviour, IRoutePoint
{
	public Vector3 RoutePosition => transform.position;
}
