using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class WorldInputService : MonoBehaviour
{
	[SerializeField]
	private Camera raycastCamera;

	[SerializeField]
	private LayerMask inputZoneLayerMask;

	private readonly RaycastHit[] _raycastBuffer = new RaycastHit[10];

	private Canvas[] _canvasList;

	private CameraInput _cameraInput;

	private SignalBus _signalBus;

	private bool _mouseDownCorrected;

	private float _lastTouchDownTime;

	private bool _isInputObjectsBlocked;

	[Inject]
	public void Construct(CameraInput cameraInput, SignalBus signalBus)
	{
		_cameraInput = cameraInput;
		_signalBus = signalBus;
	}

	public void SetBlockInputObjects(bool value)
	{
		_isInputObjectsBlocked = value;
	}

	private void Start()
	{
		_canvasList = Object.FindObjectsOfType<Canvas>();
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0) && UIRaycastUtils.Raycast(Input.mousePosition, inputZoneLayerMask, _canvasList, castThrough: false))
		{
			_mouseDownCorrected = true;
		}
		if (Input.GetMouseButtonUp(0) && EventSystem.current.currentSelectedGameObject == null && !_isInputObjectsBlocked && _mouseDownCorrected && UIRaycastUtils.Raycast(Input.mousePosition, inputZoneLayerMask, _canvasList, castThrough: false) && !_cameraInput.IsWorking)
		{
			int num = Physics.RaycastNonAlloc(raycastCamera.ScreenPointToRay(Input.mousePosition), _raycastBuffer);
			List<IWorldInputObject> list = new List<IWorldInputObject>();
			for (int i = 0; i < num; i++)
			{
				Transform transform = _raycastBuffer[i].transform;
				if (!(transform == null))
				{
					IWorldInputObject component = transform.GetComponent<IWorldInputObject>();
					if (component != null)
					{
						list.Add(component);
					}
				}
			}
			list.OrderByDescending((IWorldInputObject x) => x.InputPriority).FirstOrDefault()?.HandleInput();
		}
		if (Input.GetMouseButtonDown(0))
		{
			_lastTouchDownTime = Time.time;
		}
		if (Input.GetMouseButtonUp(0))
		{
			_mouseDownCorrected = false;
			if (Time.time - _lastTouchDownTime <= 0.2f)
			{
				_signalBus.Fire<SignalTouchClick>();
			}
		}
	}
}
