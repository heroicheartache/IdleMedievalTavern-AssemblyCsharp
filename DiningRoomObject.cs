using System;
using System.Collections;
using System.Numerics;
using ModestTree;
using UnityEngine;
using Zenject;

public class DiningRoomObject : BaseRoomObject, ICaravanObject
{
	[SerializeField]
	private EmployeeObject employee;

	[SerializeField]
	private BaseWaitingHallObject waitingHall;

	[SerializeField]
	private Transform servingPoint;

	[SerializeField]
	private GameObject[] foodGameObjects;

	[SerializeField]
	private TableDiningObject[] tableObjects;

	[SerializeField]
	private ParticleSystem[] foodUpgradeParticles;

	[SerializeField]
	private ParticleSystem[] tableUpgradeParticles;

	[SerializeField]
	private ParticleSystem[] chairUpgradeParticles;

	[SerializeField]
	public Sprite[] foodSprites;

	private ConfigManager _configManager;

	private MetaGameHelper _metaGameHelper;

	private GameBonusService _gameBonusService;

	private LocalizationManager _localizationManager;

	private SteamAchievments _steamAchievments;

	private GameSave _gameSave;

	private ITavernLogic _tavernLogic;

	private SignalBus _signalBus;

	private GameTimeService _gameTimeService;

	private readonly int[] _foodUpgrades = new int[10] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private int _placeUpgrade = 1;

	private int _speedUpgrade = 1;

	private int _queuePlaceUpgrade = 1;

	private GameObject[] _allChairs;

	private CustomerObject[] _occupiedChairs;

	private const int NumberOfChairs = 4;

	private int[] currentFoodUpgrades;

	private int currentChairs;

	private int currentTables;

	public override int MaxCustomerPlaces => _placeUpgrade;

	public override int MaxCustomerQueuePlaces => _queuePlaceUpgrade;

	[Inject]
	private void Construct(ConfigManager configManager, LocalizationManager localizationManager, GameSave gameSave, MetaGameHelper metaGameHelper, GameBonusService gameBonusService, SteamAchievments steamAchievments, ITavernLogic tavernLogic, SignalBus signalBus, GameTimeService gameTimeService)
	{
		_configManager = configManager;
		_steamAchievments = steamAchievments;
		_localizationManager = localizationManager;
		_gameSave = gameSave;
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
		roomSellSticker.Init(_configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom.CoinsNeed, _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom.RatingNeed, _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom.RatingAdd, "dining_room_title");
		SetRoomBlocked(IsRoomBlocked, save: false);
		SetBuyingBlocked(IsBuyingBlocked, save: false);
		RoomInit();
		Load();
	}

	public override void ShowBoughtUpgradesAnimation()
	{
		Load();
		int[] foodUpgrades = _foodUpgrades;
		int placeUpgrade = _placeUpgrade;
		int num = Mathf.CeilToInt((float)placeUpgrade / 4f);
		for (int i = 0; i < foodUpgrades.Length; i++)
		{
			if (currentFoodUpgrades[i] < foodUpgrades[i])
			{
				foodUpgradeParticles[i].Play();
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

	private void RoomInit()
	{
		SetFoodUpgrade(0, 1, isNeedToSave: false);
		SetPlaceUpgrade(1, isNeedToSave: false);
		SetSpeedUpgrade(1, isNeedToSave: false);
		SetQueuePlaceUpgrade(GetDefaultQueuePlaceUpgrade(), isNeedToSave: false);
	}

	private int GetDefaultQueuePlaceUpgrade()
	{
		int num = 1;
		DiningRoomConfig diningRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom;
		for (int i = 0; i < diningRoom.QueuePlaces.Count; i++)
		{
			if (i + 1 > num && diningRoom.QueuePlaces[i].CoinsNeed <= 0L)
			{
				num = i + 1;
			}
		}
		return num;
	}

	public Sprite[] GetSprites()
	{
		return foodSprites;
	}

	public int[] GetUpgrades()
	{
		return GetFoodUpgrades();
	}

	public int[] GetFoodUpgrades()
	{
		return _foodUpgrades;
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

	public void SetFoodUpgrade(int index, int level, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += level - _foodUpgrades[index];
		_foodUpgrades[index] = level;
		_tavernLogic.CalculateParamsPerMinute();
		for (int i = 0; i < foodGameObjects.Length; i++)
		{
			foodGameObjects[i].gameObject.SetActive(_foodUpgrades[i] > 0);
		}
		if (isNeedToSave)
		{
			Save();
		}
	}

	public void SetPlaceUpgrade(int placeUpgrade, bool isNeedToSave = true)
	{
		DiningRoomConfig diningRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom;
		RoomUpgradeLevel += placeUpgrade - _placeUpgrade;
		_placeUpgrade = placeUpgrade;
		_tavernLogic.CalculateParamsPerMinute();
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < tableObjects.Length; i++)
		{
			tableObjects[i].gameObject.SetActive(_placeUpgrade > i * 4);
		}
		for (int j = 0; j < diningRoom.Places.Count; j++)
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

	private TableDiningObject GetTableByChair(GameObject chair)
	{
		int num = Array.IndexOf(_allChairs, chair);
		return tableObjects[num / 4];
	}

	public void SetSpeedUpgrade(int speedUpgrade, bool isNeedToSave = true)
	{
		_speedUpgrade = speedUpgrade;
		_tavernLogic.CalculateParamsPerMinute();
		if (isNeedToSave)
		{
			Save();
		}
	}

	public override BigInteger GetProfitSum()
	{
		return GetProfitSum(_foodUpgrades);
	}

	public BigInteger GetProfitSum(int[] upgrades)
	{
		DiningRoomConfig diningRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom;
		BigInteger result = 0;
		for (int i = 0; i < upgrades.Length; i++)
		{
			int num = upgrades[i];
			for (int j = 0; j < num; j++)
			{
				result += diningRoom.Foods[i].Profit[j];
			}
		}
		return result;
	}

	public override float GetActionTimeForAllPlaces()
	{
		DiningRoomConfig diningRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom;
		if (_speedUpgrade > 0)
		{
			return diningRoom.Speeds[_speedUpgrade - 1].Sec * (float)MaxCustomerPlaces;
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
			customerObject.AnimSit_Eat(value: true);
			TableDiningObject tableDiningObject = GetTableByChair(chairForCustomer);
			tableDiningObject.ShowFoodPlate(Array.IndexOf(_allChairs, chairForCustomer) - MiscExtensions.IndexOf(tableObjects, tableDiningObject) * 4);
			customerObject.ProgressBar.ShowAndSetValue(0f);
			float duration = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom.Speeds[_speedUpgrade - 1].Sec;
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
			tableDiningObject.HideFoodPlate(Array.IndexOf(_allChairs, chairForCustomer) - MiscExtensions.IndexOf(tableObjects, tableDiningObject) * 4);
			ReleaseChair(customerObject);
			customerObject.StandUpFromChair(chairForCustomer);
			customerObject.AnimSit_Eat(value: false);
			_steamAchievments.UpdateAchievment("award_dinner", 1);
			_metaGameHelper.AddCoinsFromCustomer(customerObject.transform.position, GetProfitSum() * ((!_gameBonusService.IsActive(GameBonusType.GoldBonus)) ? 1 : 2));
		}
		yield return true;
	}

	public override void HandleInput()
	{
		if (IsRoomBlocked && !IsBuyingBlocked)
		{
			if (roomSellSticker.Buy())
			{
				roomOpenedVFX.Play();
				_audioWrapper.PlaySfx("room_opened", is3D: true, 1f, 1f, transform.position);
				SetRoomBlocked(value: false);
				RoomInit();
				_signalBus.Fire(new SignalRoomBought(this));
			}
			else
			{
				BigInteger ratingNeed = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom.RatingNeed;
				string id = ((_metaGameHelper.GetRating() < ratingNeed) ? "msg_error_no_rating" : "msg_error_no_coins");
				_uiService.GetPanel<MessagePanel>().SetMessageText(_localizationManager.GetText(id));
				_uiService.PushPanel<MessagePanel>();
			}
		}
		else if (!IsRoomBlocked)
		{
			OpenRoomPanel();
		}
	}

	public override void OpenRoomPanel()
	{
		if (!IsRoomBlocked)
		{
			currentFoodUpgrades = (int[])_foodUpgrades.Clone();
			currentChairs = _placeUpgrade;
			currentTables = Mathf.CeilToInt((float)currentChairs / 4f);
			_uiService.GetPanel<DiningRoomPanel>().Init(this);
			_uiService.OpenPanel<DiningRoomPanel>();
		}
	}

	public override void Save()
	{
		Save(_foodUpgrades, _placeUpgrade, _speedUpgrade, _queuePlaceUpgrade, IsRoomBlocked, IsBuyingBlocked);
	}

	public void Save(int[] foodUpgrades, int placeUpgrade, int speedUpgrade, int queuePlaceUpgrade, bool isRoomBlocked, bool isBuyingBlocked)
	{
		RoomSaveDinning roomSaveDinning = new RoomSaveDinning
		{
			FoodUpgrades = foodUpgrades,
			PlaceUpgrade = placeUpgrade,
			SpeedUpgrade = speedUpgrade,
			QueuePlaceUpgrade = queuePlaceUpgrade,
			IsRoomBlocked = isRoomBlocked,
			IsBuyingBlocked = isBuyingBlocked
		};
		_gameSave.Tavern.SetRoom(RoomID, roomSaveDinning);
		Load();
	}

	public override void Load()
	{
		IRoomSave room = _gameSave.Tavern.GetRoom(RoomID);
		if (room != null)
		{
			RoomSaveDinning roomSaveDinning = (RoomSaveDinning)(object)room;
			SetRoomBlocked(roomSaveDinning.IsRoomBlocked, save: false);
			SetBuyingBlocked(roomSaveDinning.IsBuyingBlocked, save: false);
			for (int i = 0; i < roomSaveDinning.FoodUpgrades.Length; i++)
			{
				SetFoodUpgrade(i, roomSaveDinning.FoodUpgrades[i], isNeedToSave: false);
			}
			SetPlaceUpgrade(roomSaveDinning.PlaceUpgrade, isNeedToSave: false);
			SetSpeedUpgrade(roomSaveDinning.SpeedUpgrade, isNeedToSave: false);
			SetQueuePlaceUpgrade(roomSaveDinning.QueuePlaceUpgrade, isNeedToSave: false);
		}
	}
}
