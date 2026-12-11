using System;
using System.Collections;
using System.Numerics;
using UnityEngine;
using Zenject;

public class BarRoomObject : BaseRoomObject, ICaravanObject
{
	[SerializeField]
	private EmployeeObject employee;

	[SerializeField]
	private BaseWaitingHallObject waitingHall;

	[SerializeField]
	private Transform servingPoint;

	[SerializeField]
	private GameObject[] drinkGameObjects;

	[SerializeField]
	private TableObject[] tableObjects;

	[SerializeField]
	private ParticleSystem[] drinkUpgradeParticles;

	[SerializeField]
	private ParticleSystem[] tableUpgradeParticles;

	[SerializeField]
	private ParticleSystem[] chairUpgradeParticles;

	[SerializeField]
	public Sprite[] drinkSprites;

	private ConfigManager _configManager;

	private MetaGameHelper _metaGameHelper;

	private GameBonusService _gameBonusService;

	private SteamAchievments _steamAchievments;

	private GameSave _gameSave;

	private ITavernLogic _tavernLogic;

	private SignalBus _signalBus;

	private GameTimeService _gameTimeService;

	private readonly int[] _drinkUpgrades = new int[10] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private int _placeUpgrade = 1;

	private int _speedUpgrade = 1;

	private int _queuePlaceUpgrade = 1;

	private GameObject[] _allChairs;

	private CustomerObject[] _occupiedChairs;

	private const int NumberOfChairs = 4;

	private int[] currentDrinkUpgrades;

	private int currentChairs;

	private int currentTables;

	public override int MaxCustomerPlaces => _placeUpgrade;

	public override int MaxCustomerQueuePlaces => _queuePlaceUpgrade;

	[Inject]
	private void Construct(ConfigManager configManager, GameSave gameSave, MetaGameHelper metaGameHelper, GameBonusService gameBonusService, ITavernLogic tavernLogic, SignalBus signalBus, SteamAchievments steamAchievments, GameTimeService gameTimeService)
	{
		_configManager = configManager;
		_gameSave = gameSave;
		_steamAchievments = steamAchievments;
		_metaGameHelper = metaGameHelper;
		_gameBonusService = gameBonusService;
		_tavernLogic = tavernLogic;
		_signalBus = signalBus;
		_gameTimeService = gameTimeService;
	}

	private void Start()
	{
		waitingHall.SetRoomObject(this);
		_allChairs = new GameObject[tableObjects.Length * 4];
		_occupiedChairs = new CustomerObject[_allChairs.Length];
		for (int i = 0; i < tableObjects.Length; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				_allChairs[i * 4 + j] = tableObjects[i].GetChair(j);
			}
		}
		SetRoomBlocked(IsRoomBlocked, save: false);
		SetBuyingBlocked(IsBuyingBlocked, save: false);
		SetDrinkUpgrade(0, 1, isNeedToSave: false);
		SetPlaceUpgrade(1, isNeedToSave: false);
		SetSpeedUpgrade(1, isNeedToSave: false);
		SetQueuePlaceUpgrade(GetDefaultQueuePlaceUpgrade(), isNeedToSave: false);
		Load();
	}

	public override void ShowBoughtUpgradesAnimation()
	{
		Load();
		int[] drinkUpgrades = _drinkUpgrades;
		int placeUpgrade = _placeUpgrade;
		int num = Mathf.CeilToInt((float)placeUpgrade / 4f);
		for (int i = 0; i < drinkUpgrades.Length; i++)
		{
			if (currentDrinkUpgrades[i] < drinkUpgrades[i])
			{
				drinkUpgradeParticles[i].Play();
			}
		}
		for (int j = currentTables; j < num; j++)
		{
			tableUpgradeParticles[j].Play();
		}
		for (int k = currentChairs; k < placeUpgrade; k++)
		{
			chairUpgradeParticles[k].Play();
		}
		_signalBus.Fire(new SignalRoomUpgradesBuyingAnimationFinished(this));
	}

	private int GetDefaultQueuePlaceUpgrade()
	{
		int num = 1;
		BarRoomConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		for (int i = 0; i < barRoom.QueuePlaces.Count; i++)
		{
			if (i + 1 > num && barRoom.QueuePlaces[i].CoinsNeed <= 0L)
			{
				num = i + 1;
			}
		}
		return num;
	}

	public Sprite[] GetSprites()
	{
		return drinkSprites;
	}

	public int[] GetUpgrades()
	{
		return GetDrinkUpgrades();
	}

	public int[] GetDrinkUpgrades()
	{
		return _drinkUpgrades;
	}

	public int GetPlaceUpgrade()
	{
		return _placeUpgrade;
	}

	public int GetSpeedUpgrade()
	{
		return _speedUpgrade;
	}

	public int GetQueuePlaceUpgrade()
	{
		return _queuePlaceUpgrade;
	}

	public void SetDrinkUpgrade(int index, int level, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += level - _drinkUpgrades[index];
		_drinkUpgrades[index] = level;
		_tavernLogic.CalculateParamsPerMinute();
		for (int i = 0; i < drinkGameObjects.Length; i++)
		{
			drinkGameObjects[i].gameObject.SetActive(_drinkUpgrades[i] > 0);
		}
		if (isNeedToSave)
		{
			Save();
		}
	}

	public void SetPlaceUpgrade(int placeUpgrade, bool isNeedToSave = true)
	{
		BarRoomConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		RoomUpgradeLevel += placeUpgrade - _placeUpgrade;
		_placeUpgrade = placeUpgrade;
		_tavernLogic.CalculateParamsPerMinute();
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < tableObjects.Length; i++)
		{
			tableObjects[i].gameObject.SetActive(_placeUpgrade > i * 4);
		}
		for (int j = 0; j < barRoom.Places.Count; j++)
		{
			if (_placeUpgrade - 1 >= j)
			{
				num2++;
			}
			tableObjects[num].SetChairsNumber(num2);
			if (j % 4 == 3)
			{
				num++;
				num2 = 0;
			}
		}
		if (isNeedToSave)
		{
			Save();
		}
	}

	public void SetSpeedUpgrade(int speedUpgrade, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += speedUpgrade - _speedUpgrade;
		_speedUpgrade = speedUpgrade;
		_tavernLogic.CalculateParamsPerMinute();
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
		waitingHall.SetMaxPlacesLimitation(queuePlaceUpgrade);
		if (isNeedToSave)
		{
			Save();
		}
	}

	public override BigInteger GetProfitSum()
	{
		return GetProfitSum(_drinkUpgrades);
	}

	public BigInteger GetProfitSum(int[] upgrades)
	{
		BarRoomConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		BigInteger result = 0;
		for (int i = 0; i < upgrades.Length; i++)
		{
			int num = upgrades[i];
			for (int j = 0; j < num; j++)
			{
				result += barRoom.Drinks[i].Profit[j];
			}
		}
		return result;
	}

	public override float GetActionTimeForAllPlaces()
	{
		BarRoomConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		if (_speedUpgrade > 0)
		{
			return barRoom.Speeds[_speedUpgrade - 1].Sec * (float)MaxCustomerPlaces;
		}
		return 0f;
	}

	protected override BaseWaitingHallObject GetWaitingHall(CustomerObject customerObject)
	{
		return waitingHall;
	}

	public override BaseWaitingHallObject GetWaitingHallById(int id)
	{
		return waitingHall;
	}

	public override int FreeCustomerPlaceNum()
	{
		int num = 0;
		for (int i = 0; i < MaxCustomerPlaces; i++)
		{
			if (_occupiedChairs[i] == null)
			{
				num++;
			}
		}
		return num + waitingHall.FreePointNum();
	}

	public override bool TryServeCustomer(CustomerObject customerObject)
	{
		if (employee.IsWorking)
		{
			return false;
		}
		return base.TryServeCustomer(customerObject);
	}

	protected override bool IsThereFreeCustomerPlace(CustomerObject customerObject)
	{
		for (int i = 0; i < MaxCustomerPlaces; i++)
		{
			if (_occupiedChairs[i] == null || _occupiedChairs[i] == customerObject)
			{
				return true;
			}
		}
		return false;
	}

	public override GameObject BookAndGetCustomerPlace(CustomerObject customerObject)
	{
		if (customerObject.RoomState.PlaceId >= 0)
		{
			if (_occupiedChairs[customerObject.RoomState.PlaceId] != null && _occupiedChairs[customerObject.RoomState.PlaceId] != customerObject)
			{
				throw new Exception("Unexpected behaviour, place for customer already occupied by another customer, customer_uuid: " + customerObject.UniqueId + "\n\rroomObjectId: " + RoomID + "\n\rwaitingHallId: 0\n\r" + $"placeId: {customerObject.RoomState.WaitingHallPlaceId}\n\r");
			}
			_occupiedChairs[customerObject.RoomState.PlaceId] = customerObject;
			return _allChairs[customerObject.RoomState.PlaceId];
		}
		for (int i = 0; i < MaxCustomerPlaces; i++)
		{
			if (_occupiedChairs[i] == customerObject)
			{
				return _allChairs[i];
			}
		}
		for (int j = 0; j < MaxCustomerPlaces; j++)
		{
			if (_occupiedChairs[j] == null)
			{
				_occupiedChairs[j] = customerObject;
				return _allChairs[j];
			}
		}
		return null;
	}

	private void ReleaseChair(CustomerObject customerObject)
	{
		int num = Array.IndexOf(_occupiedChairs, customerObject);
		_occupiedChairs[num] = null;
	}

	protected override IEnumerator ProcessServeCustomer(CustomerObject customerObject)
	{
		if (customerObject.RoomState.ActionId == 0)
		{
			employee.BindCharacter(customerObject);
			yield return customerObject.NavMeshAgent.MoveToAndWait(servingPoint.transform.position);
			yield return customerObject.RotateToObject(employee.gameObject, 0.3f);
			yield return employee.ServeCustomer(2f);
			customerObject.SetCurrentRoomStateActionId(1);
		}
		if (customerObject.RoomState.ActionId == 1)
		{
			GameObject gameObject = BookAndGetCustomerPlace(customerObject);
			customerObject.SetCurrentRoomStatePlaceId(Array.IndexOf(_allChairs, gameObject));
			yield return customerObject.NavMeshAgent.MoveToAndWait(gameObject.transform.position);
			customerObject.SetCurrentRoomStateActionId(2);
		}
		if (customerObject.RoomState.ActionId == 2)
		{
			GameObject chairForCustomer = BookAndGetCustomerPlace(customerObject);
			customerObject.NavMeshAgent.WarpTo(chairForCustomer.transform.position);
			yield return customerObject.PutOnChair(chairForCustomer);
			customerObject.AnimSit_Drink(value: true);
			customerObject.ProgressBar.ShowAndSetValue(0f);
			float duration = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom.Speeds[_speedUpgrade - 1].Sec;
			if (_gameSave.SimpleValues.TavernNumber == 1 && _gameSave.Tutorial.TutorialStage <= 3)
			{
				duration = 1f;
			}
			float passedTime = customerObject.RoomState.PassedTime;
			float saveAfter = 1f;
			while (passedTime < duration)
			{
				yield return null;
				saveAfter -= _gameTimeService.RoomUseDeltaTime;
				passedTime += _gameTimeService.RoomUseDeltaTime;
				customerObject.ProgressBar.SetValue(passedTime / duration);
				if (saveAfter <= 0f)
				{
					saveAfter = 1f;
					customerObject.SetCurrentRoomStatePassedTime(customerObject.RoomState.PassedTime + 1f);
				}
			}
			customerObject.ProgressBar.Hide();
			ReleaseChair(customerObject);
			customerObject.StandUpFromChair(chairForCustomer);
			customerObject.AnimSit_Drink(value: false);
			_steamAchievments.UpdateAchievment("award_bar", 1);
			_metaGameHelper.AddCoinsFromCustomer(customerObject.transform.position, GetProfitSum() * ((!_gameBonusService.IsActive(GameBonusType.GoldBonus)) ? 1 : 2));
		}
		yield return true;
	}

	public override void HandleInput()
	{
		OpenRoomPanel();
	}

	public override void OpenRoomPanel()
	{
		currentDrinkUpgrades = (int[])_drinkUpgrades.Clone();
		currentChairs = _placeUpgrade;
		currentTables = Mathf.CeilToInt((float)currentChairs / 4f);
		_uiService.GetPanel<BarRoomPanel>().Init(this);
		_uiService.OpenPanel<BarRoomPanel>();
	}

	public override void Save()
	{
		Save(_drinkUpgrades, _placeUpgrade, _speedUpgrade, _queuePlaceUpgrade, IsRoomBlocked, IsBuyingBlocked);
	}

	public void Save(int[] drinkUpgrades, int placeUpgrade, int speedUpgrade, int queuePlaceUpgrade, bool isRoomBlocked, bool isBuyingBlocked)
	{
		RoomSaveBar roomSaveBar = new RoomSaveBar
		{
			DrinkUpgrades = drinkUpgrades,
			PlaceUpgrade = placeUpgrade,
			SpeedUpgrade = speedUpgrade,
			QueuePlaceUpgrade = queuePlaceUpgrade,
			IsRoomBlocked = isRoomBlocked,
			IsBuyingBlocked = isBuyingBlocked
		};
		_gameSave.Tavern.SetRoom(RoomID, roomSaveBar);
		Load();
	}

	public override void Load()
	{
		IRoomSave room = _gameSave.Tavern.GetRoom(RoomID);
		if (room != null)
		{
			RoomSaveBar roomSaveBar = (RoomSaveBar)(object)room;
			SetRoomBlocked(roomSaveBar.IsRoomBlocked, save: false);
			SetBuyingBlocked(roomSaveBar.IsBuyingBlocked, save: false);
			for (int i = 0; i < roomSaveBar.DrinkUpgrades.Length; i++)
			{
				SetDrinkUpgrade(i, roomSaveBar.DrinkUpgrades[i], isNeedToSave: false);
			}
			SetPlaceUpgrade(roomSaveBar.PlaceUpgrade, isNeedToSave: false);
			SetSpeedUpgrade(roomSaveBar.SpeedUpgrade, isNeedToSave: false);
			SetQueuePlaceUpgrade(roomSaveBar.QueuePlaceUpgrade, isNeedToSave: false);
		}
	}
}
