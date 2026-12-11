using UnityEngine;

public class SmoothFollow : MonoBehaviour
{
	private const float SMOOTH_TIME = 0.3f;

	public bool LockX;

	public float offSetX;

	public float offsetY;

	public bool LockY;

	public bool LockZ;

	public bool useSmoothing;

	public Transform target;

	public GameObject hudElements;

	private Transform thisTransform;

	private Vector3 velocity;

	private bool hudActive = true;

	private void Awake()
	{
		thisTransform = transform;
		velocity = new Vector3(0.5f, 0.5f, 0.5f);
		target = GameObject.Find("Crafter").transform;
	}

	private void Update()
	{
		if (hudActive)
		{
			if (Input.GetKeyDown(KeyCode.H))
			{
				hudElements.SetActive(value: false);
				hudActive = false;
			}
		}
		else if (Input.GetKeyDown(KeyCode.H))
		{
			hudElements.SetActive(value: true);
			hudActive = true;
		}
	}

	private void FixedUpdate()
	{
		Vector3 zero = Vector3.zero;
		if (useSmoothing)
		{
			zero.x = Mathf.SmoothDamp(thisTransform.position.x, target.position.x + offSetX, ref velocity.x, 0.3f);
			zero.y = Mathf.SmoothDamp(thisTransform.position.y, target.position.y + offsetY, ref velocity.y, 0.3f);
			zero.z = Mathf.SmoothDamp(thisTransform.position.z, target.position.z, ref velocity.z, 0.3f);
		}
		else
		{
			zero.x = target.position.x;
			zero.y = target.position.y;
			zero.z = target.position.z;
		}
		if (LockX)
		{
			zero.x = thisTransform.position.x;
		}
		if (LockY)
		{
			zero.y = thisTransform.position.y;
		}
		if (LockZ)
		{
			zero.z = thisTransform.position.z;
		}
		transform.position = Vector3.Slerp(transform.position, zero, Time.time);
	}
}
