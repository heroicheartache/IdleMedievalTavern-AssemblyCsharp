using System;
using System.Collections;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class AxeThrowingRoomObject : BaseRoomObject
{
	[SerializeField]
	private BaseWaitingHallObject waitingHall;

	[SerializeField]
	private AxeThrowingPlaceObject[] placeObjects;

	[SerializeField]
	private ParticleSystem[] placeUpgradeParticles;

	[SerializeField]
	private ParticleSystem[] chairUpgradeParticles;

	[SerializeField]
	public Sprite iconUpgTarget;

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

	private readonly int[] _speedUpgrades = new int[4] { 1, 0, 0, 0 };

	private int _priceUpgrade = 1;

	private int _queuePlaceUpgrade = 1;

	private CustomerObject[] _occupiedPlaces;

	private int[] currentSpeedUpgrades;

	private int currentQueuePlaceUpgrade;

	public AxeThrowingRoomConfig RoomConfig;

	public override int MaxCustomerPlaces => _speedUpgrades.Count((int x) => x > 0);

	public override int MaxCustomerQueuePlaces => _queuePlaceUpgrade;

	private int UseAnimationNumber => ServedNeeds switch
	{
		CustomerNeeds.AxeThrowing => 1, 
		CustomerNeeds.AxeThrowing2 => 2, 
		CustomerNeeds.AxeThrowing3 => 3, 
		CustomerNeeds.AxeThrowing4 => 4, 
		_ => throw new ArgumentOutOfRangeException(), 
	};

	[Inject]
	private void Construct(ConfigManager configManager, LocalizationManager localizationManager, GameSave gameSave, MetaGameHelper metaGameHelper, GameBonusService gameBonusService, SteamAchievments steamAchievments, ITavernLogic tavernLogic, SignalBus signalBus, GameTimeService gameTimeService)
	{
		_configManager = configManager;
		_localizationManager = localizationManager;
		_gameSave = gameSave;
		_metaGameHelper = metaGameHelper;
		_steamAchievments = steamAchievments;
		_gameBonusService = gameBonusService;
		_tavernLogic = tavernLogic;
		_signalBus = signalBus;
		_gameTimeService = gameTimeService;
		RoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).AxeThrowingRoom;
		if (RoomID.Contains("2"))
		{
			RoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).AxeThrowingRoom_2;
		}
		else if (RoomID.Contains("3"))
		{
			RoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).AxeThrowingRoom_3;
		}
		else if (RoomID.Contains("4"))
		{
			RoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).AxeThrowingRoom_4;
		}
	}

	private void Start()
	{
		waitingHall.SetRoomObject(this);
		_occupiedPlaces = new CustomerObject[placeObjects.Length];
		string titleKey = "axe_throwing_room_title";
		if (RoomID.Contains("2"))
		{
			titleKey = "axe_throwing_room_title_2";
		}
		else if (RoomID.Contains("3"))
		{
			titleKey = "axe_throwing_room_title_3";
		}
		else if (RoomID.Contains("4"))
		{
			titleKey = "axe_throwing_room_title_4";
		}
		roomSellSticker.Init(RoomConfig.CoinsNeed, RoomConfig.RatingNeed, RoomConfig.RatingAdd, titleKey);
		SetRoomBlocked(IsRoomBlocked, save: false);
		SetBuyingBlocked(IsBuyingBlocked, save: false);
		RoomInit();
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
				placeUpgradeParticles[i].Play();
			}
		}
		for (int j = currentQueuePlaceUpgrade; j < queuePlaceUpgrade; j++)
		{
			chairUpgradeParticles[j].Play();
		}
		_signalBus.Fire(new SignalRoomUpgradesBuyingAnimationFinished(this));
	}

	private void RoomInit()
	{
		SetSpeedUpgrade(0, 1, isNeedToSave: false);
		SetPriceUpgrade(1, isNeedToSave: false);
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

	public int[] GetSpeedUpgrades()
	{
		return _speedUpgrades;
	}

	public int GetPriceUpgrade()
	{
		return _priceUpgrade;
	}

	public int GetQueuePlaceUpgrade()
	{
		return _queuePlaceUpgrade;
	}

	public void SetSpeedUpgrade(int index, int level, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += level - _speedUpgrades[index];
		_speedUpgrades[index] = level;
		_tavernLogic.CalculateParamsPerMinute();
		for (int i = 0; i < RoomConfig.Places.Count; i++)
		{
			placeObjects[i].gameObject.SetActive(_speedUpgrades[i] > 0);
		}
		if (isNeedToSave)
		{
			Save();
		}
	}

	public void SetPriceUpgrade(int priceUpgrade, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += priceUpgrade - _priceUpgrade;
		_priceUpgrade = priceUpgrade;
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
		return GetProfitSum(_priceUpgrade);
	}

	public BigInteger GetProfitSum(int upgrade)
	{
		if (upgrade > 0)
		{
			return RoomConfig.Prices[upgrade - 1].Profit;
		}
		return 0;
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
			if (_occupiedPlaces[i] == null)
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
			if (_occupiedPlaces[i] == null || _occupiedPlaces[i] == customerObject)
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
			if (_occupiedPlaces[customerObject.RoomState.PlaceId] != null && _occupiedPlaces[customerObject.RoomState.PlaceId] != customerObject)
			{
				throw new Exception("Unexpected behaviour, place for customer already occupied by another customer, customer_uuid: " + customerObject.UniqueId + "\n\rroomObjectId: " + RoomID + "\n\rwaitingHallId: 0\n\r" + $"placeId: {customerObject.RoomState.WaitingHallPlaceId}\n\r");
			}
			_occupiedPlaces[customerObject.RoomState.PlaceId] = customerObject;
			return placeObjects[customerObject.RoomState.PlaceId].gameObject;
		}
		for (int i = 0; i < MaxCustomerPlaces; i++)
		{
			if (_occupiedPlaces[i] == customerObject)
			{
				return placeObjects[i].gameObject;
			}
		}
		for (int j = 0; j < MaxCustomerPlaces; j++)
		{
			if (_occupiedPlaces[j] == null)
			{
				_occupiedPlaces[j] = customerObject;
				return placeObjects[j].gameObject;
			}
		}
		return null;
	}

	private void ReleasePlace(CustomerObject customerObject)
	{
		int num = Array.IndexOf(_occupiedPlaces, customerObject);
		_occupiedPlaces[num] = null;
	}

	protected override IEnumerator ProcessServeCustomer(CustomerObject customerObject)
	{
		customerObject.AnimatorEventReceiver.OnPlayingStart += CustomerOnPlayingStart;
		customerObject.AnimatorEventReceiver.OnPlayingFinish += CustomerOnPlayingFinish;
		AxeThrowingPlaceObject placeObject = BookAndGetCustomerPlace(customerObject).GetComponent<AxeThrowingPlaceObject>();
		int num = Array.IndexOf(placeObjects, placeObject);
		int speedUpgrade = _speedUpgrades[num];
		customerObject.SetCurrentRoomStatePlaceId(num);
		if (customerObject.RoomState.ActionId == 0)
		{
			yield return customerObject.NavMeshAgent.MoveToAndWait(placeObject.CharacterPlace.transform.position);
			customerObject.SetCurrentRoomStateActionId(1);
		}
		if (customerObject.RoomState.ActionId == 1)
		{
			customerObject.NavMeshAgent.WarpTo(placeObject.CharacterPlace.transform.position);
			yield return customerObject.RotateToObject(placeObject.CharacterPlace, 0.3f);
			customerObject.AnimStand_Playing(UseAnimationNumber, value: true);
			customerObject.ProgressBar.ShowAndSetValue(0f);
			float duration = RoomConfig.Speeds[speedUpgrade - 1].Sec;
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
			ReleasePlace(customerObject);
			customerObject.AnimStand_Playing(UseAnimationNumber, value: false);
			_steamAchievments.UpdateAchievment("award_entertainment", 1);
			placeObject.ResetState();
			_metaGameHelper.AddCoinsFromCustomer(customerObject.transform.position, GetProfitSum() * ((!_gameBonusService.IsActive(GameBonusType.GoldBonus)) ? 1 : 2));
		}
		customerObject.AnimatorEventReceiver.OnPlayingStart -= CustomerOnPlayingStart;
		customerObject.AnimatorEventReceiver.OnPlayingFinish -= CustomerOnPlayingFinish;
		yield return true;
	}

	private void CustomerOnPlayingStart(CustomerObject customerObject)
	{
		int num = Array.IndexOf(_occupiedPlaces, customerObject);
		if (num >= 0)
		{
			placeObjects[num].OnCustomerPlayingAnimationStart();
		}
	}

	private void CustomerOnPlayingFinish(CustomerObject customerObject)
	{
		int num = Array.IndexOf(_occupiedPlaces, customerObject);
		if (num >= 0)
		{
			placeObjects[num].OnCustomerPlayingAnimationFinish();
		}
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
			currentSpeedUpgrades = (int[])_speedUpgrades.Clone();
			currentQueuePlaceUpgrade = _queuePlaceUpgrade;
			_uiService.GetPanel<AxeThrowingRoomPanel>().Init(this);
			_uiService.OpenPanel<AxeThrowingRoomPanel>();
		}
	}

	public override void Save()
	{
		Save(_priceUpgrade, _speedUpgrades, _queuePlaceUpgrade, IsRoomBlocked, IsBuyingBlocked);
	}

	public void Save(int priceUpgrade, int[] speedUpgrades, int queuePlaceUpgrade, bool isRoomBlocked, bool isBuyingBlocked)
	{
		RoomSaveAxeThrowing roomSaveAxeThrowing = new RoomSaveAxeThrowing
		{
			SpeedUpgrades = speedUpgrades,
			PriceUpgrade = priceUpgrade,
			QueuePlaceUpgrade = queuePlaceUpgrade,
			IsRoomBlocked = isRoomBlocked,
			IsBuyingBlocked = isBuyingBlocked
		};
		_gameSave.Tavern.SetRoom(RoomID, roomSaveAxeThrowing);
		Load();
	}

	public override void Load()
	{
		IRoomSave room = _gameSave.Tavern.GetRoom(RoomID);
		if (room != null)
		{
			RoomSaveAxeThrowing roomSaveAxeThrowing = (RoomSaveAxeThrowing)(object)room;
			SetRoomBlocked(roomSaveAxeThrowing.IsRoomBlocked, save: false);
			SetBuyingBlocked(roomSaveAxeThrowing.IsBuyingBlocked, save: false);
			for (int i = 0; i < roomSaveAxeThrowing.SpeedUpgrades.Length; i++)
			{
				SetSpeedUpgrade(i, roomSaveAxeThrowing.SpeedUpgrades[i], isNeedToSave: false);
			}
			SetPriceUpgrade(roomSaveAxeThrowing.PriceUpgrade, isNeedToSave: false);
			SetQueuePlaceUpgrade(roomSaveAxeThrowing.QueuePlaceUpgrade, isNeedToSave: false);
		}
	}
}
