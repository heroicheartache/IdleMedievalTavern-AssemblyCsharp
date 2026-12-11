using UnityEngine;

public interface ICameraFocusable
{
	Vector3 CameraPosition { get; }

	void ShowFocusArrow(float duration);
}
