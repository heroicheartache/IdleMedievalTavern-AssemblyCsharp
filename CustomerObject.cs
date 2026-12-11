using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public abstract class CustomerObject : MonoBehaviour
{
	public delegate void SaveNeedsRequestDelegate(CustomerObject customerObject);

	public delegate void SaveRoomStateRequestDelegate(CustomerObject customerObject);

	public delegate void SaveTransformRequestDelegate(CustomerObject customerObject);

	public class Factory : PlaceholderFactory<CustomerType, HeroClassType, CustomerObject>
	{
	}

	[SerializeField]
	private float saveTransformRepeatTime = 5f;

	[SerializeField]
	private CustomerType customerType;

	[SerializeField]
	private NavMeshAgentCustom agent;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private CustomerProgressBar progressBar;

	[SerializeField]
	private CustomerEmote emote;

	[SerializeField]
	private CustomerAnimatorEventReceiver animatorEventReceiver;

	private static readonly int IsWalk = Animator.StringToHash("isWalk");

	private static readonly int IsStandObserve = Animator.StringToHash("isStand_Observe");

	private static readonly int IsStandPlaying = Animator.StringToHash("isStand_Playing");

	private static readonly int IsStandPlaying2 = Animator.StringToHash("isStand_Playing2");

	private static readonly int IsStandPlaying3 = Animator.StringToHash("isStand_Playing3");

	private static readonly int IsStandPlaying4 = Animator.StringToHash("isStand_Playing4");

	private static readonly int IsLieSleep = Animator.StringToHash("isLie_Sleep");

	private static readonly int IsSitIdle = Animator.StringToHash("isSit_Idle");

	private static readonly int IsSitDrink = Animator.StringToHash("isSit_Drink");

	private static readonly int IsSitEat = Animator.StringToHash("isSit_Eat");

	private static readonly int IsSitHeal = Animator.StringToHash("isSit_Heal");

	private static readonly int IsSitTalk = Animator.StringToHash("isSit_Talk");

	private static readonly int IsSitPoison = Animator.StringToHash("isSit_Poison");

	private static readonly int IsStandTakingScroll = Animator.StringToHash("isStand_TakingScroll");

	private string _uniqueId;

	private Vector3 _moveDelta;

	private Vector3 _lastPosition;

	private List<CustomerNeeds> _needs;

	private List<bool> _servedNeeds;

	private int _currentNeedsIndex;

	private CustomerRoomState _roomState;

	private IEnumerator _autoTalkCoroutine;

	private float _saveTransformTimeDown;

	public string UniqueId => _uniqueId;

	public CustomerType CustomerType => customerType;

	public abstract CustomerCharacteristics Characteristics { get; }

	public int Level => Characteristics.level;

	public NavMeshAgentCustom NavMeshAgent => agent;

	public List<CustomerNeeds> Needs => _needs;

	public List<bool> ServedNeeds => _servedNeeds;

	public int CurrentNeedsIndex => _currentNeedsIndex;

	public CustomerRoomState RoomState => _roomState;

	public CustomerProgressBar ProgressBar => progressBar;

	public CustomerEmote Emote => emote;

	public CustomerAnimatorEventReceiver AnimatorEventReceiver => animatorEventReceiver;

	public event SaveNeedsRequestDelegate OnSaveNeedsRequest;

	public event SaveRoomStateRequestDelegate OnSaveRoomStateRequest;

	public event SaveTransformRequestDelegate OnSaveTransformRequest;

	public event Action<CustomerObject> OnDestroyed;

	private void Start()
	{
		_lastPosition = transform.position;
		_saveTransformTimeDown = saveTransformRepeatTime + UnityEngine.Random.Range(0f, saveTransformRepeatTime);
	}

	private void Update()
	{
		_moveDelta = transform.position - _lastPosition;
		_moveDelta.y = 0f;
		AnimWalk(_moveDelta.magnitude >= 0.001f);
		_lastPosition = transform.position;
		if (_saveTransformTimeDown <= 0f)
		{
			OnSaveTransformRequest?.Invoke(this);
			_saveTransformTimeDown = saveTransformRepeatTime;
		}
		else
		{
			_saveTransformTimeDown -= Time.deltaTime;
		}
	}

	public void DestroyCustomer()
	{
		OnDestroyed?.Invoke(this);
		UnityEngine.Object.Destroy(gameObject);
	}

	public void SetUniqueId(string uniqueId)
	{
		_uniqueId = uniqueId;
	}

	public abstract void SetCharacteristics(CustomerCharacteristics newCharacteristics);

	public abstract void SetCustomerLevel(int level);

	public void SetCurrentRoomId(string roomId, bool save = true)
	{
		_roomState = new CustomerRoomState
		{
			RoomId = roomId,
			WaitingHallId = -1,
			WaitingHallPlaceId = -1,
			PlaceId = -1
		};
		if (save)
		{
			OnSaveRoomStateRequest?.Invoke(this);
		}
	}

	public void SetCurrentRoomStateWaitingHallId(int waitingHallId, bool save = true)
	{
		_roomState.WaitingHallId = waitingHallId;
		if (save)
		{
			OnSaveRoomStateRequest?.Invoke(this);
		}
	}

	public void SetCurrentRoomStateWaitingHallPlaceId(int waitingHallPlaceId, bool save = true)
	{
		_roomState.WaitingHallPlaceId = waitingHallPlaceId;
		if (save)
		{
			OnSaveRoomStateRequest?.Invoke(this);
		}
	}

	public void SetCurrentRoomStatePlaceId(int placeId, bool save = true)
	{
		_roomState.PlaceId = placeId;
		if (save)
		{
			OnSaveRoomStateRequest?.Invoke(this);
		}
	}

	public void SetCurrentRoomStateActionId(int actionId, bool save = true)
	{
		_roomState.ActionId = actionId;
		if (save)
		{
			OnSaveRoomStateRequest?.Invoke(this);
		}
	}

	public void SetCurrentRoomStatePassedTime(float passedTime, bool save = true)
	{
		_roomState.PassedTime = passedTime;
		if (save)
		{
			OnSaveRoomStateRequest?.Invoke(this);
		}
	}

	public void SetNeeds(List<CustomerNeeds> needs)
	{
		_needs = needs;
		_servedNeeds = new List<bool>(new bool[needs.Count]);
		_currentNeedsIndex = 0;
	}

	public void SetNeeds(List<CustomerNeeds> needs, List<bool> servedNeeds, int currentNeedsIndex)
	{
		_needs = needs;
		_servedNeeds = servedNeeds;
		_currentNeedsIndex = currentNeedsIndex;
	}

	public void ServeNeeds(CustomerNeeds needs)
	{
		int num = -1;
		for (int i = 0; i < _needs.Count; i++)
		{
			if (_needs[i] == needs && !_servedNeeds[i])
			{
				_servedNeeds[i] = true;
				num = i;
				break;
			}
		}
		if (_currentNeedsIndex == num)
		{
			MoveToNextNeeds();
		}
		OnSaveNeedsRequest?.Invoke(this);
	}

	public void MoveToNextNeeds()
	{
		if (CountRemainingNeeds() == 0)
		{
			_currentNeedsIndex = 0;
			return;
		}
		do
		{
			_currentNeedsIndex++;
			if (_currentNeedsIndex >= _needs.Count)
			{
				_currentNeedsIndex = 0;
			}
		}
		while (_servedNeeds[_currentNeedsIndex] || (_needs[_currentNeedsIndex] == CustomerNeeds.Quest && CountRemainingNeeds() > 1));
	}

	public int CountRemainingNeeds()
	{
		return Enumerable.Count(_servedNeeds, (bool x) => !x);
	}

	public IEnumerator PutOnChair(GameObject chair)
	{
		NavMeshAgent.enabled = false;
		yield return new WaitForSeconds(0.01f);
		transform.rotation = chair.transform.rotation;
		Vector3 vector = new Vector3(chair.transform.forward.x * 0.15f, 0.1f, chair.transform.forward.z * 0.15f);
		transform.position = chair.transform.position + vector;
	}

	public void StandUpFromChair(GameObject chair)
	{
		NavMeshAgent.enabled = true;
	}

	public void RotateByDirectionForce(Vector3 direction)
	{
		direction.y = 0f;
		transform.rotation = Quaternion.LookRotation(direction);
	}

	public IEnumerator RotateToObject(GameObject target, float duration)
	{
		Vector3 forward = target.transform.position + target.transform.forward * 0.01f - transform.position;
		forward.y = 0f;
		Quaternion rotation = Quaternion.LookRotation(forward);
		for (float remaining = duration; remaining > 0f; remaining -= Time.deltaTime)
		{
			transform.rotation = Quaternion.Lerp(transform.rotation, rotation, 1f - remaining / duration);
			yield return null;
		}
	}

	public void AnimWalk(bool value)
	{
		animator.SetBool(IsWalk, value);
	}

	public void AnimStand_Observe(bool value)
	{
		animator.SetBool(IsStandObserve, value);
	}

	public void AnimStand_Playing(int number, bool value)
	{
		if (value)
		{
			int id = number switch
			{
				1 => IsStandPlaying, 
				2 => IsStandPlaying2, 
				3 => IsStandPlaying3, 
				4 => IsStandPlaying4, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			animator.SetBool(id, value: true);
		}
		else
		{
			animator.SetBool(IsStandPlaying, value: false);
			animator.SetBool(IsStandPlaying2, value: false);
			animator.SetBool(IsStandPlaying3, value: false);
			animator.SetBool(IsStandPlaying4, value: false);
		}
	}

	public void AnimLie_Sleep(bool value)
	{
		animator.SetBool(IsLieSleep, value);
	}

	public void AnimSit_Idle(bool value)
	{
		animator.SetBool(IsSitIdle, value);
	}

	public void AnimSit_Drink(bool value)
	{
		animator.SetBool(IsSitDrink, value);
	}

	public void AnimSit_Eat(bool value)
	{
		animator.SetBool(IsSitEat, value);
	}

	public void AnimSit_Heal(bool value)
	{
		animator.SetBool(IsSitHeal, value);
	}

	public void AnimSit_Poison(bool value)
	{
		animator.SetBool(IsSitPoison, value);
	}

	public void AnimStand_TakeScroll(bool value)
	{
		animator.SetBool(IsStandTakingScroll, value);
	}

	public void AnimSit_Talk(bool value)
	{
		if (_autoTalkCoroutine != null)
		{
			StopCoroutine(_autoTalkCoroutine);
			_autoTalkCoroutine = null;
		}
		animator.SetBool(IsSitTalk, value);
	}

	public void AnimSit_TalkAuto(bool value, Func<bool> talkCondition)
	{
		if (_autoTalkCoroutine != null)
		{
			StopCoroutine(_autoTalkCoroutine);
			_autoTalkCoroutine = null;
		}
		if (value)
		{
			_autoTalkCoroutine = AnimSit_TalkAutoCoroutine(talkCondition);
			StartCoroutine(_autoTalkCoroutine);
		}
		else
		{
			animator.SetBool(IsSitTalk, value: false);
			animator.SetBool(IsSitIdle, value: false);
		}
	}

	private IEnumerator AnimSit_TalkAutoCoroutine(Func<bool> talkCondition)
	{
		float minDelay = 2f;
		float maxDelay = 4f;
		float minTalk = 2f;
		float maxTalk = 4f;
		while (gameObject.activeSelf)
		{
			animator.SetBool(IsSitTalk, value: false);
			animator.SetBool(IsSitIdle, value: true);
			yield return new WaitForSeconds(UnityEngine.Random.Range(minDelay, maxDelay));
			if (talkCondition == null || talkCondition())
			{
				animator.SetBool(IsSitTalk, value: true);
				animator.SetBool(IsSitIdle, value: false);
			}
			yield return new WaitForSeconds(UnityEngine.Random.Range(minTalk, maxTalk));
		}
	}
}
