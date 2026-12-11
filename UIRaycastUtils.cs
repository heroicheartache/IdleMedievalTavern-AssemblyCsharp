using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class UIRaycastUtils
{
	public static bool Raycast(Vector2 pos, LayerMask layerMask, Canvas[] canvases, bool castThrough)
	{
		List<GraphicRaycaster> list = new List<GraphicRaycaster>();
		foreach (Canvas item in canvases.OrderByDescending((Canvas x) => x.sortingOrder))
		{
			if ((bool)item.GetComponent<GraphicRaycaster>())
			{
				list.Add(item.GetComponent<GraphicRaycaster>());
			}
		}
		PointerEventData pointerEventData = new PointerEventData(null);
		pointerEventData.position = pos;
		List<RaycastResult> list2 = new List<RaycastResult>();
		foreach (GraphicRaycaster item2 in list)
		{
			item2.Raycast(pointerEventData, list2);
		}
		bool result = false;
		foreach (RaycastResult item3 in list2)
		{
			if (castThrough)
			{
				if (layerMask.IsInLayerMask(item3.gameObject.layer))
				{
					return true;
				}
				continue;
			}
			if (layerMask.IsInLayerMask(item3.gameObject.layer))
			{
				result = true;
				continue;
			}
			return false;
		}
		return result;
	}

	private static bool IsInLayerMask(this LayerMask layerMask, int layer)
	{
		return (int)layerMask == ((int)layerMask | (1 << layer));
	}
}
