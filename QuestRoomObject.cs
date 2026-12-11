using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class QuestRoomObject : BaseRoomObject
{
	[SerializeField]
	private BaseWaitingHallObject heroesWaitingHall;

	[SerializeField]
	private BaseWaitingHallObject questGiversWaitingHall;

	[SerializeField]
	private TableObject[] tableObjects;

	[SerializeField]
	private GameObject[] tableObjectCanvases;

	[SerializeField]
	private ParticleSystem[] tableUpgradeParticles;

	[SerializeField]
	private ParticleSystem[] chairUpgradeParticles;

	private ConfigManager _configManager;

	private GameSave _gameSave;

	private ITavernLogic _tavernLogic;

	private SignalBus _signalBus;

	private GameTimeService _gameTimeService;

	private readonly int[] _speedUpgrades = new int[3] { 1, 1, 1 };

	private int _queuePlaceUpgrade = 1;

	private GameObject[] _allQuestGiversChairs;

	private CustomerObject[] _occupiedQuestGiversChairs;

	private GameObject[] _allHeroesChairs;

	private CustomerObject[] _occupiedHeroesChairs;

	private bool[] _questGiversChairFlags;

	private bool[] _heroesChairFlags;

	private bool[] _questGiverWorkFlags;

	private bool[] _readyTableFlags;

	private int[] currentSpeedUpgrades;

	private int currentChairs;

	public override int MaxCustomerPlaces => _speedUpgrades.Count((int x) => x > 0) * 2;

	public override int MaxCustomerQueuePlaces => _queuePlaceUpgrade;

	[Inject]
	private void Construct(ConfigManager configManager, GameSave gameSave, MetaGameHelper metaGameHelper, ITavernLogic tavernLogic, SignalBus signalBus, GameTimeService gameTimeService)
	{
		_configManager = configManager;
		_gameSave = gameSave;
		_tavernLogic = tavernLogic;
		_signalBus = signalBus;
		_gameTimeService = gameTimeService;
	}

	private void Start()
	{
		heroesWaitingHall.SetRoomObject(this);
		questGiversWaitingHall.SetRoomObject(this);
		_allQuestGiversChairs = new GameObject[tableObjects.Length];
		_allHeroesChairs = new GameObject[tableObjects.Length];
		_occupiedQuestGiversChairs = new CustomerObject[tableObjects.Length];
		_occupiedHeroesChairs = new CustomerObject[tableObjects.Length];
		_questGiversChairFlags = new bool[tableObjects.Length];
		_heroesChairFlags = new bool[tableObjects.Length];
		_questGiverWorkFlags = new bool[tableObjects.Length];
		_readyTableFlags = new bool[tableObjects.Length];
		for (int i = 0; i < tableObjects.Length; i++)
		{
			_allQuestGiversChairs[i] = tableObjects[i].GetChair(0);
			_allHeroesChairs[i] = tableObjects[i].GetChair(1);
			tableObjects[i].SetDefaultInputCallback(HandleInput);
		}
		GameObject[] array = tableObjectCanvases;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].SetActive(value: false);
		}
		SetRoomBlocked(IsRoomBlocked, save: false);
		SetBuyingBlocked(IsBuyingBlocked, save: false);
		SetSpeedUpgrade(0, 1, isNeedToSave: false);
		SetQueuePlaceUpgrade(GetDefaultQueuePlaceUpgrade(), isNeedToSave: false);
		Load();
	}

	public override void ShowBoughtUpgradesAnimation()
	{
		Load();
		int[] speedUpgrades = _speedUpgrades;
		int queuePlaceUpgrade = _queuePlaceUpgrade;
		for (int i = 0; i < speedUpgrades.Length; i++)
		{
			if (currentSpeedUpgrades[i] < speedUpgrades[i])
			{
				tableUpgradeParticles[i].Play();
			}
		}
		for (int j = currentChairs; j < queuePlaceUpgrade; j++)
		{
			chairUpgradeParticles[j].Play();
		}
		_signalBus.Fire(new SignalRoomUpgradesBuyingAnimationFinished(this));
	}

	public TableObject GetTableByIndex(int index)
	{
		return tableObjects[index];
	}

	public List<int> GetReadyTableIndexes()
	{
		List<int> list = new List<int>();
		if (_readyTableFlags != null)
		{
			for (int i = 0; i < _readyTableFlags.Length; i++)
			{
				if (_readyTableFlags[i])
				{
					list.Add(i);
				}
			}
		}
		return list;
	}

	private int GetDefaultQueuePlaceUpgrade()
	{
		int num = 1;
		QuestRoomConfig questRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).QuestRoom;
		for (int i = 0; i < questRoom.QueuePlaces.Count; i++)
		{
			if (i + 1 > num && questRoom.QueuePlaces[i].CoinsNeed <= 0L)
			{
				num = i + 1;
			}
		}
		return num;
	}

	public TableObject GetTableObject(int index)
	{
		return tableObjects[index];
	}

	public int[] GetSpeedUpgrades()
	{
		return _speedUpgrades;
	}

	public int GetQueuePlaceUpgrade()
	{
		return _queuePlaceUpgrade;
	}

	public void SetSpeedUpgrade(int index, int level, bool isNeedToSave = true)
	{
		QuestRoomConfig questRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).QuestRoom;
		RoomUpgradeLevel += level - _speedUpgrades[index];
		_speedUpgrades[index] = level;
		_tavernLogic.CalculateParamsPerMinute();
		for (int i = 0; i < questRoom.Places.Count; i++)
		{
			tableObjects[i].gameObject.SetActive(_speedUpgrades[i] > 0);
		}
		if (isNeedToSave)
		{
			Save();
		}
	}

	public void SetQueuePlaceUpgrade(int queuePlaceUpgrade, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += queuePlaceUpgrade - _queuePlaceUpgrade;
		_queuePlaceUpgrade = queuePlaceUpgrade;
		_tavernLogic.CalculateParamsPerMinute();
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < queuePlaceUpgrade; i++)
		{
			if (i % 2 == 0)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		questGiversWaitingHall.SetMaxPlacesLimitation(num);
		heroesWaitingHall.SetMaxPlacesLimitation(num2);
		if (isNeedToSave)
		{
			Save();
		}
	}

	public override bool TryServeCustomer(CustomerObject customerObject)
	{
		bool flag2;
		switch (customerObject.CustomerType)
		{
		case CustomerType.QuestGiver:
		{
			bool flag3 = IsThereFreeTableForQuestGiver();
			if (flag3 && GetWaitingHall(customerObject).CountOccupiedPoints() > 0)
			{
				flag3 = GetWaitingHall(customerObject).IsCustomerInsideWaitingHall(customerObject);
			}
			flag2 = flag3;
			break;
		}
		case CustomerType.Hero:
		{
			bool flag = IsThereFreeTableForHero(customerObject);
			if (flag && GetWaitingHall(customerObject).CountOccupiedPoints() > 0)
			{
				flag = GetWaitingHall(customerObject).IsCustomerInsideWaitingHall(customerObject);
			}
			flag2 = flag;
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (flag2)
		{
			flag2 = BookAndGetCustomerPlace(customerObject) != null;
		}
		return flag2;
	}

	private bool IsThereFreeTableForQuestGiver()
	{
		for (int i = 0; i < MaxCustomerPlaces / 2; i++)
		{
			if (!_occupiedQuestGiversChairs[i])
			{
				return true;
			}
		}
		return false;
	}

	private bool IsThereFreeTableForHero(CustomerObject customerObject)
	{
		for (int i = 0; i < MaxCustomerPlaces / 2; i++)
		{
			if (_questGiversChairFlags[i] && (_occupiedHeroesChairs[i] == null || _occupiedHeroesChairs[i] == customerObject))
			{
				return true;
			}
		}
		return false;
	}

	private void ReleaseChair(CustomerObject customerObject)
	{
		switch (customerObject.CustomerType)
		{
		case CustomerType.QuestGiver:
			_occupiedQuestGiversChairs[Array.IndexOf(_occupiedQuestGiversChairs, customerObject)] = null;
			break;
		case CustomerType.Hero:
			_occupiedHeroesChairs[Array.IndexOf(_occupiedHeroesChairs, customerObject)] = null;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private int GetTableIndex(CustomerObject customerObject)
	{
		return customerObject.CustomerType switch
		{
			CustomerType.QuestGiver => Array.IndexOf(_occupiedQuestGiversChairs, customerObject), 
			CustomerType.Hero => Array.IndexOf(_occupiedHeroesChairs, customerObject), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	protected override BaseWaitingHallObject GetWaitingHall(CustomerObject customerObject)
	{
		return customerObject.CustomerType switch
		{
			CustomerType.QuestGiver => questGiversWaitingHall, 
			CustomerType.Hero => heroesWaitingHall, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public override BaseWaitingHallObject GetWaitingHallById(int id)
	{
		if (id != 0)
		{
			return heroesWaitingHall;
		}
		return questGiversWaitingHall;
	}

	public override int FreeCustomerPlaceNum()
	{
		return 0;
	}

	protected override bool IsThereFreeCustomerPlace(CustomerObject customerObject)
	{
		throw new NotImplementedException();
	}

	public override GameObject BookAndGetCustomerPlace(CustomerObject customerObject)
	{
		switch (customerObject.CustomerType)
		{
		case CustomerType.QuestGiver:
		{
			if (customerObject.RoomState.PlaceId >= 0)
			{
				if (_occupiedQuestGiversChairs[customerObject.RoomState.PlaceId] != null && _occupiedQuestGiversChairs[customerObject.RoomState.PlaceId] != customerObject)
				{
					throw new Exception("Unexpected behaviour, place for customer already occupied by another customer, customer_uuid: " + customerObject.UniqueId + "\n\rroomObjectId: " + RoomID + "\n\r" + $"waitingHallId: {((!(GetWaitingHall(customerObject) == questGiversWaitingHall)) ? 1 : 0)}\n\r" + $"placeId: {customerObject.RoomState.WaitingHallPlaceId}\n\r");
				}
				_occupiedQuestGiversChairs[customerObject.RoomState.PlaceId] = customerObject;
				return _allQuestGiversChairs[customerObject.RoomState.PlaceId];
			}
			for (int k = 0; k < MaxCustomerPlaces / 2; k++)
			{
				if (_occupiedQuestGiversChairs[k] == customerObject)
				{
					return _allQuestGiversChairs[k];
				}
			}
			for (int l = 0; l < MaxCustomerPlaces / 2; l++)
			{
				if (_occupiedQuestGiversChairs[l] == null)
				{
					_occupiedQuestGiversChairs[l] = customerObject;
					return _allQuestGiversChairs[l];
				}
			}
			break;
		}
		case CustomerType.Hero:
		{
			if (customerObject.RoomState.PlaceId >= 0)
			{
				if (_occupiedHeroesChairs[customerObject.RoomState.PlaceId] != null && _occupiedHeroesChairs[customerObject.RoomState.PlaceId] != customerObject)
				{
					throw new Exception("Unexpected behaviour, place for customer already occupied by another customer, customer_uuid: " + customerObject.UniqueId + "\n\rroomObjectId: " + RoomID + "\n\r" + $"waitingHallId: {((!(GetWaitingHall(customerObject) == questGiversWaitingHall)) ? 1 : 0)}\n\r" + $"placeId: {customerObject.RoomState.WaitingHallPlaceId}\n\r");
				}
				_occupiedHeroesChairs[customerObject.RoomState.PlaceId] = customerObject;
				return _allHeroesChairs[customerObject.RoomState.PlaceId];
			}
			for (int i = 0; i < MaxCustomerPlaces / 2; i++)
			{
				if (_questGiversChairFlags[i] && _occupiedHeroesChairs[i] == customerObject)
				{
					return _allHeroesChairs[i];
				}
			}
			for (int j = 0; j < MaxCustomerPlaces / 2; j++)
			{
				if (_questGiversChairFlags[j] && _occupiedHeroesChairs[j] == null)
				{
					_occupiedHeroesChairs[j] = customerObject;
					return _allHeroesChairs[j];
				}
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		return null;
	}

	protected override IEnumerator ProcessServeCustomer(CustomerObject customerObject)
	{
		switch (customerObject.CustomerType)
		{
		case CustomerType.QuestGiver:
			yield return ProcessServeQuestGiver(customerObject);
			if (((QuestGiverObject)customerObject).LeaveIfQuestRejected)
			{
				yield return _uiService.GetPanel<QuestGiverPanel>().IsQuestTook;
			}
			else
			{
				yield return true;
			}
			break;
		case CustomerType.Hero:
			yield return ProcessServeHero(customerObject);
			yield return _uiService.GetPanel<QuestGiverPanel>().IsQuestTook;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private IEnumerator ProcessServeQuestGiver(CustomerObject questGiver)
	{
		if (questGiver.RoomState.ActionId == 0)
		{
			GameObject gameObject = BookAndGetCustomerPlace(questGiver);
			questGiver.SetCurrentRoomStatePlaceId(Array.IndexOf(_allQuestGiversChairs, gameObject));
			yield return questGiver.NavMeshAgent.MoveToAndWait(gameObject.transform.position);
			questGiver.SetCurrentRoomStateActionId(1);
		}
		if (questGiver.RoomState.ActionId == 1)
		{
			GameObject chair = BookAndGetCustomerPlace(questGiver);
			questGiver.SetCurrentRoomStatePlaceId(Array.IndexOf(_allQuestGiversChairs, chair));
			questGiver.NavMeshAgent.WarpTo(chair.transform.position);
			yield return questGiver.PutOnChair(chair);
			questGiver.AnimSit_Idle(value: true);
			yield return ProcessServeQuestGiverMainPart(questGiver, chair);
		}
	}

	private IEnumerator ProcessServeQuestGiverMainPart(CustomerObject questGiver, GameObject chair)
	{
		_questGiversChairFlags[Array.IndexOf(_allQuestGiversChairs, chair)] = true;
		_questGiverWorkFlags[Array.IndexOf(_allQuestGiversChairs, chair)] = true;
		while (!_heroesChairFlags[Array.IndexOf(_allQuestGiversChairs, chair)])
		{
			yield return null;
		}
		HeroObject hero = (HeroObject)_occupiedHeroesChairs[Array.IndexOf(_allQuestGiversChairs, chair)];
		questGiver.AnimSit_TalkAuto(value: true, null);
		int tableIndex = GetTableIndex(questGiver);
		tableObjects[tableIndex].Employee.AnimSit_TalkAuto(value: true, null);
		tableObjects[tableIndex].Employee.ProgressBar.ShowAndSetValue(0f);
		int num = _speedUpgrades[tableIndex];
		questGiver.ProgressBar.SetValue(0f);
		hero.ProgressBar.SetValue(0f);
		float duration = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).QuestRoom.Speeds[num - 1].Sec;
		if (_gameSave.SimpleValues.TavernNumber == 1 && _gameSave.Tutorial.TutorialStage <= 3)
		{
			duration = 1f;
		}
		float passedTime = questGiver.RoomState.PassedTime;
		float saveAfter = 1f;
		while (passedTime < duration)
		{
			yield return null;
			if (_gameSave.SimpleValues.TavernNumber > 1 || (_gameSave.SimpleValues.TavernNumber == 1 && _gameSave.Tutorial.TutorialStage >= 3))
			{
				saveAfter -= _gameTimeService.RoomUseDeltaTime;
				passedTime += _gameTimeService.RoomUseDeltaTime;
			}
			questGiver.ProgressBar.SetValue(passedTime / duration);
			hero.ProgressBar.SetValue(passedTime / duration);
			tableObjects[tableIndex].Employee.ProgressBar.SetValue(passedTime / duration);
			if (saveAfter <= 0f)
			{
				saveAfter = 1f;
				questGiver.SetCurrentRoomStatePassedTime(questGiver.RoomState.PassedTime + 1f);
			}
		}
		questGiver.ProgressBar.Hide();
		hero.ProgressBar.Hide();
		tableObjects[tableIndex].Employee.ProgressBar.Hide();
		_readyTableFlags[Array.IndexOf(_allQuestGiversChairs, chair)] = true;
		_signalBus.Fire(new SignalQuestReadyStatusUpdate(Array.IndexOf(_allQuestGiversChairs, chair), ready: true));
		tableObjectCanvases[Array.IndexOf(_allQuestGiversChairs, chair)].SetActive(value: true);
		_signalBus.Fire(new SignalQuestReadyToDecision(tableObjects[tableIndex]));
		bool inputHandled = false;
		tableObjects[Array.IndexOf(_allQuestGiversChairs, chair)].SetCustomInputCallback(() =>
		{
			inputHandled = true;
		});
		while (!inputHandled)
		{
			yield return null;
		}
		_readyTableFlags[Array.IndexOf(_allQuestGiversChairs, chair)] = false;
		_signalBus.Fire(new SignalQuestReadyStatusUpdate(Array.IndexOf(_allQuestGiversChairs, chair), ready: false));
		tableObjectCanvases[Array.IndexOf(_allQuestGiversChairs, chair)].SetActive(value: false);
		_uiService.GetPanel<QuestGiverPanel>().Init((QuestGiverObject)questGiver, (HeroObject)_occupiedHeroesChairs[Array.IndexOf(_allQuestGiversChairs, chair)]);
		_uiService.OpenPanel<QuestGiverPanel>();
		yield return new WaitForSeconds(0.5f);
		while (_uiService.IsPanelOpen<QuestGiverPanel>())
		{
			yield return null;
		}
		tableObjects[tableIndex].Employee.AnimSit_TalkAuto(value: false, null);
		if (!_uiService.GetPanel<QuestGiverPanel>().IsQuestTook && !((QuestGiverObject)questGiver).LeaveIfQuestRejected)
		{
			questGiver.AnimSit_TalkAuto(value: false, null);
			questGiver.AnimSit_Idle(value: true);
			questGiver.SetCurrentRoomStatePassedTime(0f);
			_questGiverWorkFlags[Array.IndexOf(_allQuestGiversChairs, chair)] = false;
			yield return new WaitForSeconds(0.2f);
			yield return ProcessServeQuestGiverMainPart(questGiver, chair);
		}
		else
		{
			ReleaseChair(questGiver);
			questGiver.StandUpFromChair(chair);
			questGiver.AnimSit_TalkAuto(value: false, null);
			_questGiversChairFlags[Array.IndexOf(_allQuestGiversChairs, chair)] = false;
			_questGiverWorkFlags[Array.IndexOf(_allQuestGiversChairs, chair)] = false;
		}
	}

	private IEnumerator ProcessServeHero(CustomerObject hero)
	{
		if (hero.RoomState.ActionId == 0)
		{
			GameObject gameObject = BookAndGetCustomerPlace(hero);
			hero.SetCurrentRoomStatePlaceId(Array.IndexOf(_allHeroesChairs, gameObject));
			yield return hero.NavMeshAgent.MoveToAndWait(gameObject.transform.position);
			hero.SetCurrentRoomStateActionId(1);
		}
		if (hero.RoomState.ActionId == 1)
		{
			GameObject chair = BookAndGetCustomerPlace(hero);
			hero.SetCurrentRoomStatePlaceId(Array.IndexOf(_allHeroesChairs, chair));
			hero.NavMeshAgent.WarpTo(chair.transform.position);
			yield return hero.PutOnChair(chair);
			_heroesChairFlags[Array.IndexOf(_allHeroesChairs, chair)] = true;
			hero.AnimSit_TalkAuto(value: true, null);
			while (_questGiverWorkFlags[Array.IndexOf(_allHeroesChairs, chair)])
			{
				yield return null;
			}
			ReleaseChair(hero);
			hero.StandUpFromChair(chair);
			hero.AnimSit_TalkAuto(value: false, null);
			_heroesChairFlags[Array.IndexOf(_allHeroesChairs, chair)] = false;
		}
	}

	public override void HandleInput()
	{
		OpenRoomPanel();
	}

	public override void OpenRoomPanel()
	{
		currentSpeedUpgrades = (int[])_speedUpgrades.Clone();
		currentChairs = _queuePlaceUpgrade;
		_uiService.GetPanel<QuestRoomPanel>().Init(this);
		_uiService.OpenPanel<QuestRoomPanel>();
	}

	public override void Save()
	{
		Save(_speedUpgrades, _queuePlaceUpgrade, IsRoomBlocked, IsBuyingBlocked);
	}

	public void Save(int[] speedUpgrades, int queuePlaceUpgrade, bool isRoomBlocked, bool isBuyingBlocked)
	{
		RoomSaveQuest roomSaveQuest = new RoomSaveQuest
		{
			SpeedUpgrades = speedUpgrades,
			QueuePlaceUpgrade = queuePlaceUpgrade,
			IsRoomBlocked = isRoomBlocked,
			IsBuyingBlocked = isBuyingBlocked
		};
		_gameSave.Tavern.SetRoom(RoomID, roomSaveQuest);
		Load();
	}

	public override void Load()
	{
		IRoomSave room = _gameSave.Tavern.GetRoom(RoomID);
		if (room != null)
		{
			RoomSaveQuest roomSaveQuest = (RoomSaveQuest)(object)room;
			SetRoomBlocked(roomSaveQuest.IsRoomBlocked, save: false);
			SetBuyingBlocked(roomSaveQuest.IsBuyingBlocked, save: false);
			for (int i = 0; i < roomSaveQuest.SpeedUpgrades.Length; i++)
			{
				SetSpeedUpgrade(i, roomSaveQuest.SpeedUpgrades[i], isNeedToSave: false);
			}
			SetQueuePlaceUpgrade(roomSaveQuest.QueuePlaceUpgrade, isNeedToSave: false);
		}
	}
}
