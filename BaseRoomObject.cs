using System.Collections;
using System.Numerics;
using UnityEngine;
using Zenject;

public abstract class BaseRoomObject : MonoBehaviour, IRoutePoint, IWorldInputObject, ICameraFocusable
{
	[SerializeField]
	private string roomID;

	[SerializeField]
	private int roomNumber;

	[SerializeField]
	private GameObject waitingRoomFreePosition;

	[SerializeField]
	private bool isRoomBlocked;

	[SerializeField]
	private bool isBuyingBlocked;

	[SerializeField]
	protected GameObject roomBlocker;

	[SerializeField]
	protected RoomSellSticker roomSellSticker;

	[SerializeField]
	protected RoomOpenedVFX roomOpenedVFX;

	[SerializeField]
	private CustomerNeeds servedNeeds;

	[SerializeField]
	private UnityEngine.Vector3 cameraPositionOffset;

	[SerializeField]
	private GameObject focusArrow;

	private int roomUpgradeLevel;

	private IEnumerator _focusArrowCoroutine;

	protected UIService _uiService;

	protected AudioWrapper _audioWrapper;

	protected AnalyticsService _analytics;

	public UnityEngine.Vector3 RoutePosition => waitingRoomFreePosition.transform.position;

	public string RoomID => roomID;

	public int RoomNumber => roomNumber;

	public int RoomUpgradeLevel
	{
		get
		{
			return roomUpgradeLevel;
		}
		set
		{
			roomUpgradeLevel = value;
		}
	}

	public bool IsRoomBlocked => isRoomBlocked;

	public bool IsBuyingBlocked => isBuyingBlocked;

	public abstract int MaxCustomerPlaces { get; }

	public abstract int MaxCustomerQueuePlaces { get; }

	public CustomerNeeds ServedNeeds => servedNeeds;

	public int InputPriority => 0;

	public UnityEngine.Vector3 CameraPosition => new UnityEngine.Vector3(transform.position.x + cameraPositionOffset.x, 0f, transform.position.z + cameraPositionOffset.z);

	[Inject]
	private void Construct(UIService uiService, AudioWrapper audioWrapper, AnalyticsService analytics)
	{
		_uiService = uiService;
		_audioWrapper = audioWrapper;
		_analytics = analytics;
	}

	private void Start()
	{
		focusArrow.SetActive(value: false);
	}

	public abstract void ShowBoughtUpgradesAnimation();

	public void ShowFocusArrow(float duration)
	{
		if (_focusArrowCoroutine != null)
		{
			StopCoroutine(_focusArrowCoroutine);
			_focusArrowCoroutine = null;
		}
		_focusArrowCoroutine = IEShowFocusArrow(duration);
		StartCoroutine(_focusArrowCoroutine);
	}

	private IEnumerator IEShowFocusArrow(float duration)
	{
		focusArrow.SetActive(value: true);
		yield return new WaitForSeconds(duration);
		focusArrow.SetActive(value: false);
	}

	public virtual bool TryServeCustomer(CustomerObject customerObject)
	{
		bool flag = IsThereFreeCustomerPlace(customerObject);
		if (flag && GetWaitingHall(customerObject).CountOccupiedPoints() > 0)
		{
			flag = GetWaitingHall(customerObject).IsCustomerInsideWaitingHall(customerObject);
		}
		if (flag)
		{
			flag = BookAndGetCustomerPlace(customerObject) != null;
		}
		return flag;
	}

	private bool IsWaitingHallFree(CustomerObject customerObject)
	{
		return GetWaitingHall(customerObject).IsThereFreePoint(customerObject);
	}

	public abstract int FreeCustomerPlaceNum();

	protected abstract bool IsThereFreeCustomerPlace(CustomerObject customerObject);

	public abstract GameObject BookAndGetCustomerPlace(CustomerObject customerObject);

	public IEnumerator ServeCustomer(CustomerObject customerObject)
	{
		if (customerObject.RoomState.PlaceId < 0)
		{
			if (customerObject.RoomState.WaitingHallId < 0)
			{
				if (!TryServeCustomer(customerObject) || GetWaitingHall(customerObject).ShouldBeVisited)
				{
					if (!IsWaitingHallFree(customerObject))
					{
						customerObject.AnimStand_Observe(value: true);
						yield return new WaitForSecondsRealtime(1f);
						customerObject.AnimStand_Observe(value: false);
						yield return false;
						yield break;
					}
					yield return GetWaitingHall(customerObject).PutCustomer(customerObject);
				}
			}
			else
			{
				yield return GetWaitingHall(customerObject).PutCustomer(customerObject);
			}
		}
		DataCoroutine<bool> processServeCoroutine = new DataCoroutine<bool>(ProcessServeCustomer(customerObject));
		yield return processServeCoroutine.Run();
		customerObject.ServeNeeds(servedNeeds);
		yield return processServeCoroutine.Result;
	}

	public virtual BigInteger GetProfitSum()
	{
		return 0;
	}

	public virtual float GetActionTimeForAllPlaces()
	{
		return 0f;
	}

	protected abstract BaseWaitingHallObject GetWaitingHall(CustomerObject customerObject);

	public abstract BaseWaitingHallObject GetWaitingHallById(int id);

	protected abstract IEnumerator ProcessServeCustomer(CustomerObject customerObject);

	public abstract void HandleInput();

	public abstract void OpenRoomPanel();

	public void SetRoomBlocked(bool value, bool save = true)
	{
		isRoomBlocked = value;
		if (roomBlocker != null)
		{
			roomBlocker.SetActive(value);
		}
		if (save)
		{
			Save();
		}
	}

	public void SetBuyingBlocked(bool value, bool save = true)
	{
		isBuyingBlocked = value;
		if (roomSellSticker != null)
		{
			roomSellSticker.gameObject.SetActive(!value && isRoomBlocked);
		}
		if (save)
		{
			Save();
		}
	}

	public virtual void Save()
	{
	}

	public virtual void Load()
	{
	}
}
