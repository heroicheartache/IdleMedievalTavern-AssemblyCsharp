using System;
using UnityEngine;
using Zenject;

[DefaultExecutionOrder(1)]
public class CameraInput : MonoBehaviour
{
	[SerializeField]
	private Camera inputCamera;

	[SerializeField]
	private float cameraHeight;

	[SerializeField]
	[Range(0f, 1f)]
	private float moveThresholdPercent = 0.01f;

	[SerializeField]
	private float moveInertiaFading = 0.1f;

	[SerializeField]
	private float minZoom = 9f;

	[SerializeField]
	private float maxZoom = 16f;

	[SerializeField]
	private float defaultZoom = 12f;

	[SerializeField]
	private float zoomPower = 1f;

	[SerializeField]
	private LayerMask inputZoneUILayerMask;

	[SerializeField]
	private LayerMask inputZone3DLayerMask;

	[SerializeField]
	private float moveToTargetThreshold = 1f;

	[SerializeField]
	private Vector3 moveBoundsCenter;

	[SerializeField]
	private Vector3 moveBoundsSize;

	private bool _canControl;

	private Canvas[] _canvasList;

	private Vector3 _cameraInertia;

	private float _movementStartTime;

	private Vector3 _initialCameraPosition;

	private Vector3 _initialWorldPosition;

	private bool _movingStartedProperly;

	private bool _isMoving;

	private Vector2 _initialScreenPosition;

	private Vector2 _lastScreenPosition;

	private bool _isMoveToTarget;

	private float _moveToTargetSpeed;

	private ICameraFocusable _moveTarget;

	private Vector3 _moveTargetOffset;

	private UIService _uiService;

	public bool IsWorking => _isMoving;

	[Inject]
	public void Construct(UIService uiService)
	{
		_uiService = uiService;
	}

	private void Start()
	{
		_canvasList = UnityEngine.Object.FindObjectsOfType<Canvas>();
		inputCamera.orthographicSize = Mathf.Clamp(defaultZoom, minZoom, maxZoom);
		_canControl = true;
	}

	private void LateUpdate()
	{
		if (_isMoveToTarget)
		{
			HandleMoveToTarget();
			ResetUserInput();
			ResetInertia();
		}
		else if (!_canControl)
		{
			ResetUserInput();
			ResetInertia();
		}
		else if (!_uiService.IsAnyPanelOpened())
		{
			HandleMovement();
			HandleZoom();
			HandleMoveInertia();
			HandleBounds();
		}
	}

	private void ResetUserInput()
	{
		_movingStartedProperly = false;
		_isMoving = false;
	}

	private void ResetInertia()
	{
		_cameraInertia = Vector3.zero;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireCube(moveBoundsCenter, moveBoundsSize);
	}

	public void SetCanControl(bool value)
	{
		_canControl = value;
	}

	public void MoveToTarget(ICameraFocusable target, float speed, bool showFocusArrow)
	{
		InternalMoveToTarget(target, Vector3.up * transform.position.y, speed, showFocusArrow);
	}

	public void MoveToTarget(Vector3 position, float speed)
	{
		InternalMoveToTarget(null, position, speed, showFocusArrow: false);
	}

	private void InternalMoveToTarget(ICameraFocusable target, Vector3 offset, float speed, bool showFocusArrow)
	{
		if (speed <= 0.01f)
		{
			throw new Exception("Too small move to target speed");
		}
		_isMoveToTarget = true;
		_moveToTargetSpeed = speed;
		_moveTarget = target;
		_moveTargetOffset = offset;
		if (showFocusArrow)
		{
			target?.ShowFocusArrow(3f);
		}
	}

	private void InternalSetMoveInertia(Vector3 moveStep, float duration)
	{
		_cameraInertia = moveStep * 33f;
	}

	private void HandleMoveToTarget()
	{
		inputCamera.orthographicSize = Mathf.Clamp(defaultZoom, minZoom, maxZoom);
		Vector3 vector = new Vector3(_moveTargetOffset.x, transform.position.y, _moveTargetOffset.z);
		if (_moveTarget != null)
		{
			vector += new Vector3(_moveTarget.CameraPosition.x, 0f, _moveTarget.CameraPosition.z);
		}
		transform.position = Vector3.MoveTowards(transform.position, vector, Time.deltaTime * _moveToTargetSpeed);
		transform.position = new Vector3(transform.position.x, cameraHeight, transform.position.z);
		if (Vector3.Distance(transform.position, vector) <= moveToTargetThreshold)
		{
			_isMoveToTarget = false;
			_moveToTargetSpeed = 0f;
			_moveTarget = null;
			_moveTargetOffset = Vector3.zero;
		}
	}

	private void HandleMoveInertia()
	{
		if (Input.GetMouseButton(0))
		{
			ResetInertia();
		}
		else if (_cameraInertia.magnitude < 0.01f)
		{
			ResetInertia();
		}
		else
		{
			_cameraInertia = Vector3.Lerp(_cameraInertia, Vector3.zero, moveInertiaFading * Time.deltaTime);
		}
		transform.position += _cameraInertia * Time.deltaTime;
	}

	private void HandleMovement()
	{
		bool flag = Physics.Raycast(inputCamera.ScreenPointToRay(Input.mousePosition), out var hitInfo, float.PositiveInfinity, inputZone3DLayerMask);
		if (Input.GetMouseButtonDown(0) & flag)
		{
			if (!UIRaycastUtils.Raycast(Input.mousePosition, inputZoneUILayerMask, _canvasList, castThrough: false))
			{
				return;
			}
			_movingStartedProperly = true;
			_movementStartTime = Time.time;
			_initialCameraPosition = transform.position;
			_initialWorldPosition = hitInfo.point;
			_initialScreenPosition = Input.mousePosition;
		}
		if (!_movingStartedProperly)
		{
			_isMoving = false;
			return;
		}
		float num = (float)Screen.height * moveThresholdPercent;
		if (Input.GetMouseButton(0) && !_isMoving && Vector2.Distance(_initialScreenPosition, Input.mousePosition) >= num)
		{
			_isMoving = true;
		}
		if (_isMoving)
		{
			Vector3 vector = inputCamera.ScreenToWorldPoint(Input.mousePosition) - inputCamera.ScreenToWorldPoint(_initialScreenPosition);
			vector *= -1f;
			vector.x += (0f - vector.y) * 0.85f;
			vector.z += (0f - vector.y) * 0.85f;
			vector.y = 0f;
			Vector3 vector2 = _initialCameraPosition + vector;
			transform.position = new Vector3(vector2.x, cameraHeight, vector2.z);
			if (Input.GetMouseButtonUp(0))
			{
				_movingStartedProperly = false;
				_isMoving = false;
				Vector3 moveStep = inputCamera.ScreenToWorldPoint(Input.mousePosition) - inputCamera.ScreenToWorldPoint(_lastScreenPosition);
				moveStep *= -1f;
				moveStep.x += (0f - moveStep.y) * 0.85f;
				moveStep.z += (0f - moveStep.y) * 0.85f;
				moveStep.y = 0f;
				InternalSetMoveInertia(moveStep, Time.time - _movementStartTime);
			}
		}
		else if (Input.GetMouseButtonUp(0))
		{
			_movingStartedProperly = false;
			_isMoving = false;
		}
		_lastScreenPosition = Input.mousePosition;
	}

	private void HandleZoom()
	{
		float num = 0f - Input.GetAxis("Mouse ScrollWheel");
		num *= 10f;
		num *= zoomPower;
		inputCamera.orthographicSize = Mathf.Clamp(inputCamera.orthographicSize + num, minZoom, maxZoom);
	}

	private void HandleBounds()
	{
		float min = moveBoundsCenter.x - moveBoundsSize.x / 2f;
		float max = moveBoundsCenter.x + moveBoundsSize.x / 2f;
		float min2 = moveBoundsCenter.z - moveBoundsSize.z / 2f;
		float max2 = moveBoundsCenter.z + moveBoundsSize.z / 2f;
		float x = Mathf.Clamp(transform.position.x, min, max);
		float z = Mathf.Clamp(transform.position.z, min2, max2);
		transform.position = new Vector3(x, cameraHeight, z);
	}
}
