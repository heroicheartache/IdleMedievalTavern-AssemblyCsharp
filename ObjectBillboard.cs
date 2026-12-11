using UnityEngine;

[ExecuteInEditMode]
public class ObjectBillboard : MonoBehaviour
{
	[SerializeField]
	private Vector3 rotationOffset;

	private Camera _camera;

	private void Start()
	{
		_camera = Camera.main;
	}

	private void Update()
	{
		Quaternion rotation = Quaternion.Euler(Quaternion.LookRotation(_camera.transform.forward).eulerAngles + rotationOffset);
		transform.rotation = rotation;
	}
}
