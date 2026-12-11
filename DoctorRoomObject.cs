using System;
using System.Collections;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class DoctorRoomObject : BaseRoomObject
{
	[SerializeField]
	private BaseWaitingHallObject waitingHall;

	[SerializeField]
	private GameObject[] mixtureGameObjects;

	[SerializeField]
	private TableObject[] tableObjects;

	[SerializeField]
	private ParticleSystem[] mixtureUpgradeParticles;

	[SerializeField]
	private ParticleSystem[] tableUpgradeParticles;

	[SerializeField]
	private ParticleSystem[] chairUpgradeParticles;

	[SerializeField]
	public Sprite[] mixtureSprites;

	[SerializeField]
	public Sprite iconUpgDoctor;

	[SerializeField]
	public Sprite iconUpgTime;

	private ConfigManager _configManager;

	private MetaGameHelper _metaGameHelper;

	private GameBonusService _gameBonusService;

	private LocalizationManager _localizationManager;

	private SteamAchievments _steamAchievments;

	private GameSave _gameSave;

	private ITavernLogic _tavernLogic;

	private SignalBus _signalBus;

	private GameTimeService _gameTimeService;

	private readonly int[] _mixtureUpgrades = new int[10] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private readonly int[] _speedUpgrades = new int[3] { 1, 0, 0 };

	private int _queuePlaceUpgrade = 1;

	private GameObject[] _allChairs;

	private CustomerObject[] _occupiedChairs;

	private int[] currentMixtureUpgrades;

	private int[] currentSpeedUpgrades;

	private int currentQueuePlaceUpgrade;

	public DoctorRoomConfig RoomConfig;

	public override int MaxCustomerPlaces => _speedUpgrades.Count((int x) => x > 0);

	public override int MaxCustomerQueuePlaces => _queuePlaceUpgrade;

	[Inject]
	private void Construct(ConfigManager configManager, LocalizationManager localizationManager, GameSave gameSave, MetaGameHelper metaGameHelper, GameBonusService gameBonusService, ITavernLogic tavernLogic, SteamAchievments steamAchievments, SignalBus signalBus, GameTimeService gameTimeService)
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
		RoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DoctorRoom;
		if (RoomID.Contains("wizard"))
		{
			RoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).WizardRoom;
		}
	}

	private void Start()
	{
		waitingHall.SetRoomObject(this);
		_allChairs = new GameObject[tableObjects.Length];
		_occupiedChairs = new CustomerObject[_allChairs.Length];
		for (int i = 0; i < tableObjects.Length; i++)
		{
			_allChairs[i] = tableObjects[i].GetChair(0);
		}
		string titleKey = "doctor_room_title";
		if (RoomID.Contains("wizard"))
		{
			titleKey = "wizard_room_title";
		}
		roomBlocker.SetActive(value: true);
		roomSellSticker.Init(RoomConfig.CoinsNeed, RoomConfig.RatingNeed, RoomConfig.RatingAdd, titleKey);
		SetRoomBlocked(IsRoomBlocked, save: false);
		SetBuyingBlocked(IsBuyingBlocked, save: false);
		RoomInit();
		Load();
	}

	public override void ShowBoughtUpgradesAnimation()
	{
		Load();
		int[] mixtureUpgrades = _mixtureUpgrades;
		int[] speedUpgrades = _speedUpgrades;
		int queuePlaceUpgrade = _queuePlaceUpgrade;
		for (int i = 0; i < mixtureUpgrades.Length; i++)
		{
			if (currentMixtureUpgrades[i] < mixtureUpgrades[i])
			{
				mixtureUpgradeParticles[i].Play();
			}
		}
		for (int j = 0; j < speedUpgrades.Length; j++)
		{
			if (currentSpeedUpgrades[j] == 0 && currentSpeedUpgrades[j] < speedUpgrades[j])
			{
				tableUpgradeParticles[j].Play();
			}
		}
		for (int k = currentQueuePlaceUpgrade; k < queuePlaceUpgrade; k++)
		{
			chairUpgradeParticles[k].Play();
		}
		_signalBus.Fire(new SignalRoomUpgradesBuyingAnimationFinished(this));
	}

	private void RoomInit()
	{
		SetMixtureUpgrade(0, 1, isNeedToSave: false);
		SetSpeedUpgrade(0, 1, isNeedToSave: false);
		SetQueuePlaceUpgrade(GetDefaultQueuePlaceUpgrade(), isNeedToSave: false);
	}

	private int GetDefaultQueuePlaceUpgrade()
	{
		int num = 1;
		for (int i = 0; i < RoomConfig.QueuePlaces.Count; i++)
		{
			if (i + 1 > num && RoomConfig.QueuePlaces[i].CoinsNeed <= 0L)
			{
				num = i + 1;
			}
		}
		return num;
	}

	public int[] GetMixtureUpgrades()
	{
		return _mixtureUpgrades;
	}

	public int[] GetSpeedUpgrades()
	{
		return _speedUpgrades;
	}

	public int GetQueuePlaceUpgrade()
	{
		return _queuePlaceUpgrade;
	}

	public void SetMixtureUpgrade(int index, int level, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += level - _mixtureUpgrades[index];
		_mixtureUpgrades[index] = level;
		_tavernLogic.CalculateParamsPerMinute();
		for (int i = 0; i < mixtureGameObjects.Length; i++)
		{
			mixtureGameObjects[i].gameObject.SetActive(_mixtureUpgrades[i] > 0);
		}
		if (isNeedToSave)
		{
			Save();
		}
	}

	public void SetSpeedUpgrade(int index, int level, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += level - _speedUpgrades[index];
		_speedUpgrades[index] = level;
		_tavernLogic.CalculateParamsPerMinute();
		for (int i = 0; i < RoomConfig.Places.Count; i++)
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
		waitingHall.SetMaxPlacesLimitation(queuePlaceUpgrade);
		if (isNeedToSave)
		{
			Save();
		}
	}

	public override BigInteger GetProfitSum()
	{
		return GetProfitSum(_mixtureUpgrades);
	}

	public BigInteger GetProfitSum(int[] upgrades)
	{
		BigInteger result = 0;
		for (int i = 0; i < upgrades.Length; i++)
		{
			int num = upgrades[i];
			for (int j = 0; j < num; j++)
			{
				result += RoomConfig.Mixtures[i].Profit[j];
			}
		}
		return result;
	}

	public override float GetActionTimeForAllPlaces()
	{
		float result = 0f;
		for (int i = 0; i < _speedUpgrades.Length; i++)
		{
			if (_speedUpgrades[i] > 0)
			{
				result = RoomConfig.Speeds[_speedUpgrades[i] - 1].Sec;
			}
		}
		return result;
	}

	private int GetTableIndex(CustomerObject customerObject)
	{
		return Array.IndexOf(_occupiedChairs, customerObject);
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
			GameObject gameObject = BookAndGetCustomerPlace(customerObject);
			customerObject.SetCurrentRoomStatePlaceId(Array.IndexOf(_allChairs, gameObject));
			yield return customerObject.NavMeshAgent.MoveToAndWait(gameObject.transform.position);
			customerObject.SetCurrentRoomStateActionId(1);
		}
		if (customerObject.RoomState.ActionId == 1)
		{
			GameObject chairForCustomer = BookAndGetCustomerPlace(customerObject);
			customerObject.NavMeshAgent.WarpTo(chairForCustomer.transform.position);
			yield return customerObject.PutOnChair(chairForCustomer);
			customerObject.AnimSit_Idle(value: false);
			customerObject.AnimSit_Talk(value: true);
			int tableIndex = GetTableIndex(customerObject);
			int num = _speedUpgrades[tableIndex];
			tableObjects[tableIndex].Employee.AnimWork(value: true);
			customerObject.ProgressBar.ShowAndSetValue(0f);
			float duration = RoomConfig.Speeds[num - 1].Sec;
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
			tableObjects[tableIndex].Employee.AnimWork(value: false);
			customerObject.AnimSit_Talk(value: false);
			if (RoomID.Contains("wizard"))
			{
				customerObject.AnimStand_TakeScroll(value: true);
			}
			else
			{
				customerObject.AnimSit_Poison(value: true);
			}
			yield return new WaitForSeconds(2f);
			if (RoomID.Contains("wizard"))
			{
				customerObject.AnimStand_TakeScroll(value: false);
				_steamAchievments.UpdateAchievment("award_amulet", 1);
			}
			else
			{
				customerObject.AnimSit_Poison(value: false);
				_steamAchievments.UpdateAchievment("award_doctor", 1);
			}
			customerObject.AnimSit_Idle(value: true);
			ReleaseChair(customerObject);
			customerObject.AnimSit_Idle(value: false);
			customerObject.StandUpFromChair(chairForCustomer);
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
				BigInteger ratingNeed = RoomConfig.RatingNeed;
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
			currentMixtureUpgrades = (int[])_mixtureUpgrades.Clone();
			currentSpeedUpgrades = (int[])_speedUpgrades.Clone();
			currentQueuePlaceUpgrade = _queuePlaceUpgrade;
			_uiService.GetPanel<DoctorRoomPanel>().Init(this);
			_uiService.OpenPanel<DoctorRoomPanel>();
		}
	}

	public override void Save()
	{
		Save(_mixtureUpgrades, _speedUpgrades, _queuePlaceUpgrade, IsRoomBlocked, IsBuyingBlocked);
	}

	public void Save(int[] mixtureUpgrades, int[] speedUpgrades, int queuePlaceUpgrade, bool isRoomBlocked, bool isBuyingBlocked)
	{
		RoomSaveDoctor roomSaveDoctor = new RoomSaveDoctor
		{
			MixtureUpgrades = mixtureUpgrades,
			SpeedUpgrades = speedUpgrades,
			QueuePlaceUpgrade = queuePlaceUpgrade,
			IsRoomBlocked = isRoomBlocked,
			IsBuyingBlocked = isBuyingBlocked
		};
		_gameSave.Tavern.SetRoom(RoomID, roomSaveDoctor);
		Load();
	}

	public override void Load()
	{
		IRoomSave room = _gameSave.Tavern.GetRoom(RoomID);
		if (room != null)
		{
			RoomSaveDoctor roomSaveDoctor = (RoomSaveDoctor)(object)room;
			SetRoomBlocked(roomSaveDoctor.IsRoomBlocked, save: false);
			SetBuyingBlocked(roomSaveDoctor.IsBuyingBlocked, save: false);
			for (int i = 0; i < roomSaveDoctor.MixtureUpgrades.Length; i++)
			{
				SetMixtureUpgrade(i, roomSaveDoctor.MixtureUpgrades[i], isNeedToSave: false);
			}
			for (int j = 0; j < roomSaveDoctor.SpeedUpgrades.Length; j++)
			{
				SetSpeedUpgrade(j, roomSaveDoctor.SpeedUpgrades[j], isNeedToSave: false);
			}
			SetQueuePlaceUpgrade(roomSaveDoctor.QueuePlaceUpgrade, isNeedToSave: false);
		}
	}
}
