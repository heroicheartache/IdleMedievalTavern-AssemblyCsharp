using UnityEngine;

[ExecuteInEditMode]
public class CameraFocusDebug : MonoBehaviour
{
	[SerializeField]
	[ReadOnly]
	private Vector3 cameraFocusPosition;

	private void Update()
	{
		cameraFocusPosition = Camera.main.transform.position - transform.position;
		cameraFocusPosition.y = 0f;
	}
}
