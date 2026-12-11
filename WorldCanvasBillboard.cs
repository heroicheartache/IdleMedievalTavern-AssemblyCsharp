using UnityEngine;

[ExecuteInEditMode]
public class WorldCanvasBillboard : MonoBehaviour
{
	private Camera _camera;

	private Canvas _canvas;

	private void Start()
	{
		_camera = Camera.main;
		_canvas = GetComponent<Canvas>();
		_canvas.worldCamera = _camera;
	}

	private void Update()
	{
		Quaternion rotation = Quaternion.LookRotation(_camera.transform.forward);
		transform.rotation = rotation;
	}
}
