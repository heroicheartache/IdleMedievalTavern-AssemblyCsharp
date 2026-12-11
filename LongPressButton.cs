using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LongPressButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
{
	[SerializeField]
	private Button button;

	[SerializeField]
	private float longPressDuration = 1f;

	[SerializeField]
	private bool singlePress;

	[SerializeField]
	private float pressRepeatTime = 0.1f;

	private bool _isPointerDown;

	private bool _longPressTriggered;

	private float _lastTimePressStarted;

	public UnityEvent onClick = new UnityEvent();

	private void Start()
	{
		button.onClick.AddListener(OnClickSimpleButton);
	}

	private void OnDisable()
	{
		_isPointerDown = false;
		_longPressTriggered = false;
		_lastTimePressStarted = 0f;
	}

	private void Update()
	{
		if (!_isPointerDown)
		{
			return;
		}
		if (_longPressTriggered)
		{
			if (!singlePress && Time.time - _lastTimePressStarted > pressRepeatTime)
			{
				_lastTimePressStarted = Time.time;
				onClick.Invoke();
			}
		}
		else if (Time.time - _lastTimePressStarted > longPressDuration)
		{
			_lastTimePressStarted = Time.time;
			_longPressTriggered = true;
			onClick.Invoke();
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		_lastTimePressStarted = Time.time;
		_isPointerDown = true;
		_longPressTriggered = false;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		_isPointerDown = false;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_isPointerDown = false;
	}

	private void OnClickSimpleButton()
	{
		if (!_longPressTriggered)
		{
			onClick.Invoke();
		}
	}
}
