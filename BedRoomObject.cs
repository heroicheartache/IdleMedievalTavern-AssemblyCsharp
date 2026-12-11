using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class BedRoomObject : BaseRoomObject
{
	[SerializeField]
	private EmployeeObject employee;

	[SerializeField]
	private BaseWaitingHallObject waitingHall;

	[SerializeField]
	private Transform servingPoint;

	[SerializeField]
	private GameObject[] bedsGameObjects;

	[SerializeField]
	private GameObject[] bedsCharacterPoints;

	[SerializeField]
	private List<GameObjectArray> bedsUpgrades;

	[SerializeField]
	private List<GameObjectArray> chestUpgrades;

	[SerializeField]
	private GameObject[] flowersUpgrades;

	[SerializeField]
	private GameObject[] fireplaceUpgrades;

	[SerializeField]
	private GameObject[] animalsUpgrades;

	[SerializeField]
	private GameObject[] carpetUpgrades;

	[SerializeField]
	private GameObject[] wardrobesUpgrades;

	[SerializeField]
	private List<GameObjectArray> curtrainbedsUpgrades;

	[SerializeField]
	private GameObject[] picturesUpgrades;

	[SerializeField]
	private GameObject[] windowUpgrades;

	[SerializeField]
	private ParticleSystem[] bedsParticleSystems;

	[SerializeField]
	private ParticleSystem[] chestsParticleSystems;

	[SerializeField]
	private ParticleSystem[] flowersParticleSystems;

	[SerializeField]
	private ParticleSystem[] fireplaceParticleSystems;

	[SerializeField]
	private ParticleSystem[] animalsParticleSystems;

	[SerializeField]
	private ParticleSystem[] carpetsParticleSystems;

	[SerializeField]
	private ParticleSystem[] wardrobesParticleSystems;

	[SerializeField]
	private ParticleSystem[] curtrainbedsParticleSystems;

	[SerializeField]
	private ParticleSystem[] picturesParticleSystems;

	[SerializeField]
	private ParticleSystem[] windowParticleSystems;

	[SerializeField]
	public Sprite[] furnitureSprites;

	private ConfigManager _configManager;

	private MetaGameHelper _metaGameHelper;

	private GameBonusService _gameBonusService;

	private LocalizationManager _localizationManager;

	private GameSave _gameSave;

	private ITavernLogic _tavernLogic;

	private SignalBus _signalBus;

	private GameTimeService _gameTimeService;

	private readonly int[] _furnitureUpgrades = new int[10] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private int _placeUpgrade = 1;

	private int _speedUpgrade = 1;

	private int _queuePlaceUpgrade = 1;

	private CustomerObject[] _occupiedBeds;

	private int[] currentFurnitureUpgrades;

	private int currentPlaceUpgrade;

	public BedroomConfig RoomConfig;

	public override int MaxCustomerPlaces => _placeUpgrade;

	public override int MaxCustomerQueuePlaces => _queuePlaceUpgrade;

	[Inject]
	private void Construct(ConfigManager configManager, LocalizationManager localizationManager, GameSave gameSave, MetaGameHelper metaGameHelper, GameBonusService gameBonusService, ITavernLogic tavernLogic, SignalBus signalBus, GameTimeService gameTimeService)
	{
		_configManager = configManager;
		_localizationManager = localizationManager;
		_gameSave = gameSave;
		_gameBonusService = gameBonusService;
		_metaGameHelper = metaGameHelper;
		_tavernLogic = tavernLogic;
		_signalBus = signalBus;
		_gameTimeService = gameTimeService;
		RoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).Bedroom;
		if (RoomID.Contains("2"))
		{
			RoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).Bedroom_2;
		}
	}

	private void Start()
	{
		waitingHall.SetRoomObject(this);
		_occupiedBeds = new CustomerObject[bedsGameObjects.Length];
		string titleKey = "bed_room_title";
		if (RoomID.Contains("2"))
		{
			titleKey = "bed_room_title_2";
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
		int[] furnitureUpgrades = _furnitureUpgrades;
		int placeUpgrade = _placeUpgrade;
		if (currentFurnitureUpgrades[0] < furnitureUpgrades[0])
		{
			for (int i = 0; i < placeUpgrade; i++)
			{
				bedsParticleSystems[i].Play();
			}
		}
		if (currentFurnitureUpgrades[1] < furnitureUpgrades[1])
		{
			for (int j = 0; j < placeUpgrade; j++)
			{
				chestsParticleSystems[j].Play();
			}
		}
		if (currentFurnitureUpgrades[2] < furnitureUpgrades[2])
		{
			for (int k = currentFurnitureUpgrades[2]; k < furnitureUpgrades[2]; k++)
			{
				flowersParticleSystems[k].Play();
			}
		}
		if (currentFurnitureUpgrades[3] < furnitureUpgrades[3])
		{
			for (int l = currentFurnitureUpgrades[3]; l < furnitureUpgrades[3]; l++)
			{
				fireplaceParticleSystems[l].Play();
			}
		}
		if (currentFurnitureUpgrades[4] < furnitureUpgrades[4])
		{
			for (int m = currentFurnitureUpgrades[4]; m < furnitureUpgrades[4]; m++)
			{
				animalsParticleSystems[m].Play();
			}
		}
		if (currentFurnitureUpgrades[5] < furnitureUpgrades[5])
		{
			carpetsParticleSystems[furnitureUpgrades[5] - 1].Play();
		}
		if (currentFurnitureUpgrades[6] < furnitureUpgrades[6])
		{
			for (int n = currentFurnitureUpgrades[6]; n < furnitureUpgrades[6]; n++)
			{
				wardrobesParticleSystems[n].Play();
			}
		}
		if (currentFurnitureUpgrades[7] < furnitureUpgrades[7])
		{
			for (int num = 0; num < placeUpgrade; num++)
			{
				curtrainbedsParticleSystems[num].Play();
			}
		}
		if (currentFurnitureUpgrades[8] < furnitureUpgrades[8])
		{
			for (int num2 = currentFurnitureUpgrades[8]; num2 < furnitureUpgrades[8]; num2++)
			{
				picturesParticleSystems[num2].Play();
			}
		}
		if (currentFurnitureUpgrades[9] < furnitureUpgrades[9])
		{
			windowParticleSystems[furnitureUpgrades[9] - 1].Play();
		}
		for (int num3 = currentPlaceUpgrade; num3 < placeUpgrade; num3++)
		{
			bedsParticleSystems[num3].Play();
		}
		_signalBus.Fire(new SignalRoomUpgradesBuyingAnimationFinished(this));
	}

	private void RoomInit()
	{
		SetFurnitureUpgrade(0, 1, isNeedToSave: false);
		for (int i = 1; i < 10; i++)
		{
			SetFurnitureUpgrade(i, 0, isNeedToSave: false);
		}
		SetPlaceUpgrade(1, isNeedToSave: false);
		SetSpeedUpgrade(1, isNeedToSave: false);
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

	public int[] GetFurnitureUpgrades()
	{
		return _furnitureUpgrades;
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

	public void SetFurnitureUpgrade(int index, int level, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += level - _furnitureUpgrades[index];
		_furnitureUpgrades[index] = level;
		_tavernLogic.CalculateParamsPerMinute();
		switch (index)
		{
		case 0:
			SetBedsUpgrades(level);
			break;
		case 1:
			SetChestsUpgrades(level);
			break;
		case 2:
			SetFlowersUpgrades(level);
			break;
		case 3:
			SetFireplaceUpgrades(level);
			break;
		case 4:
			SetAnimalsUpgrades(level);
			break;
		case 5:
			SetCarpetsUpgrades(level);
			break;
		case 6:
			SetWardrobesUpgrades(level);
			break;
		case 7:
			SetCurtrainbedsUpgrades(level);
			break;
		case 8:
			SetPicturesUpgrades(level);
			break;
		case 9:
			SetWindowUpgrades(level);
			break;
		}
		if (isNeedToSave)
		{
			Save();
		}
	}

	private void SetBedsUpgrades(int level)
	{
		for (int i = 0; i < bedsUpgrades.Count; i++)
		{
			for (int j = 0; j < bedsUpgrades[i].Items.Length; j++)
			{
				bedsUpgrades[i].Items[j].SetActive(j == level - 1);
			}
		}
	}

	private void SetChestsUpgrades(int level)
	{
		for (int i = 0; i < chestUpgrades.Count; i++)
		{
			for (int j = 0; j < chestUpgrades[i].Items.Length; j++)
			{
				chestUpgrades[i].Items[j].SetActive(j == level - 1);
			}
		}
	}

	private void SetFlowersUpgrades(int level)
	{
		for (int i = 0; i < flowersUpgrades.Length; i++)
		{
			flowersUpgrades[i].SetActive(i < level);
		}
	}

	private void SetFireplaceUpgrades(int level)
	{
		for (int i = 0; i < fireplaceUpgrades.Length; i++)
		{
			fireplaceUpgrades[i].SetActive(i < level);
		}
	}

	private void SetAnimalsUpgrades(int level)
	{
		for (int i = 0; i < animalsUpgrades.Length; i++)
		{
			animalsUpgrades[i].SetActive(i < level);
		}
	}

	private void SetCarpetsUpgrades(int level)
	{
		for (int i = 0; i < carpetUpgrades.Length; i++)
		{
			carpetUpgrades[i].SetActive(i == level - 1);
		}
	}

	private void SetWardrobesUpgrades(int level)
	{
		for (int i = 0; i < wardrobesUpgrades.Length; i++)
		{
			wardrobesUpgrades[i].SetActive(i < level);
		}
	}

	private void SetCurtrainbedsUpgrades(int level)
	{
		for (int i = 0; i < curtrainbedsUpgrades.Count; i++)
		{
			for (int j = 0; j < curtrainbedsUpgrades[i].Items.Length; j++)
			{
				curtrainbedsUpgrades[i].Items[j].SetActive(j == level - 1);
			}
		}
	}

	private void SetPicturesUpgrades(int level)
	{
		for (int i = 0; i < picturesUpgrades.Length; i++)
		{
			picturesUpgrades[i].SetActive(i < level);
		}
	}

	private void SetWindowUpgrades(int level)
	{
		for (int i = 0; i < windowUpgrades.Length; i++)
		{
			windowUpgrades[i].SetActive(i == level - 1);
		}
	}

	public void SetPlaceUpgrade(int placeUpgrade, bool isNeedToSave = true)
	{
		RoomUpgradeLevel += placeUpgrade - _placeUpgrade;
		_placeUpgrade = placeUpgrade;
		_tavernLogic.CalculateParamsPerMinute();
		for (int i = 0; i < RoomConfig.Places.Count; i++)
		{
			bedsGameObjects[i].SetActive(_placeUpgrade - 1 >= i);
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
		return GetProfitSum(_furnitureUpgrades);
	}

	public BigInteger GetProfitSum(int[] upgrades)
	{
		BigInteger result = 0;
		for (int i = 0; i < upgrades.Length; i++)
		{
			int num = upgrades[i];
			for (int j = 0; j < num; j++)
			{
				result += RoomConfig.Furnitures[i].Profit[j];
			}
		}
		return result;
	}

	public override float GetActionTimeForAllPlaces()
	{
		if (_speedUpgrade > 0)
		{
			return RoomConfig.Speeds[_speedUpgrade - 1].Sec * (float)MaxCustomerPlaces;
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
			if (_occupiedBeds[i] == null)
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
			if (_occupiedBeds[i] == null || _occupiedBeds[i] == customerObject)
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
			if (_occupiedBeds[customerObject.RoomState.PlaceId] != null && _occupiedBeds[customerObject.RoomState.PlaceId] != customerObject)
			{
				throw new Exception("Unexpected behaviour, place for customer already occupied by another customer, customer_uuid: " + customerObject.UniqueId + "\n\rroomObjectId: " + RoomID + "\n\rwaitingHallId: 0\n\r" + $"placeId: {customerObject.RoomState.WaitingHallPlaceId}\n\r");
			}
			_occupiedBeds[customerObject.RoomState.PlaceId] = customerObject;
			return bedsGameObjects[customerObject.RoomState.PlaceId];
		}
		for (int i = 0; i < MaxCustomerPlaces; i++)
		{
			if (_occupiedBeds[i] == customerObject)
			{
				return bedsGameObjects[i];
			}
		}
		for (int j = 0; j < MaxCustomerPlaces; j++)
		{
			if (_occupiedBeds[j] == null)
			{
				_occupiedBeds[j] = customerObject;
				return bedsGameObjects[j];
			}
		}
		return null;
	}

	private void ReleaseBed(CustomerObject customerObject)
	{
		int num = Array.IndexOf(_occupiedBeds, customerObject);
		_occupiedBeds[num] = null;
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
			customerObject.SetCurrentRoomStatePlaceId(Array.IndexOf(bedsGameObjects, gameObject));
			yield return customerObject.NavMeshAgent.MoveToAndWait(gameObject.transform.position);
			customerObject.SetCurrentRoomStateActionId(2);
		}
		if (customerObject.RoomState.ActionId == 2)
		{
			GameObject bed = BookAndGetCustomerPlace(customerObject);
			customerObject.NavMeshAgent.WarpTo(bed.transform.position);
			yield return customerObject.PutOnChair(bedsCharacterPoints[Array.IndexOf(bedsGameObjects, bed)]);
			customerObject.AnimLie_Sleep(value: true);
			customerObject.ProgressBar.ShowAndSetValue(0f);
			float duration = RoomConfig.Speeds[_speedUpgrade - 1].Sec;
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
			ReleaseBed(customerObject);
			customerObject.AnimLie_Sleep(value: false);
			customerObject.StandUpFromChair(bed);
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
			currentFurnitureUpgrades = (int[])_furnitureUpgrades.Clone();
			currentPlaceUpgrade = _placeUpgrade;
			_uiService.GetPanel<BedRoomPanel>().Init(this);
			_uiService.OpenPanel<BedRoomPanel>();
		}
	}

	public override void Save()
	{
		Save(_furnitureUpgrades, _placeUpgrade, _speedUpgrade, _queuePlaceUpgrade, IsRoomBlocked, IsBuyingBlocked);
	}

	public void Save(int[] furnitureUpgrades, int placeUpgrade, int speedUpgrade, int queuePlaceUpgrade, bool isRoomBlocked, bool isBuyingBlocked)
	{
		RoomSaveBed roomSaveBed = new RoomSaveBed
		{
			FurnitureUpgrades = furnitureUpgrades,
			PlaceUpgrade = placeUpgrade,
			SpeedUpgrade = speedUpgrade,
			QueuePlaceUpgrade = queuePlaceUpgrade,
			IsRoomBlocked = isRoomBlocked,
			IsBuyingBlocked = isBuyingBlocked
		};
		_gameSave.Tavern.SetRoom(RoomID, roomSaveBed);
		Load();
	}

	public override void Load()
	{
		IRoomSave room = _gameSave.Tavern.GetRoom(RoomID);
		if (room != null)
		{
			RoomSaveBed roomSaveBed = (RoomSaveBed)(object)room;
			SetRoomBlocked(roomSaveBed.IsRoomBlocked, save: false);
			SetBuyingBlocked(roomSaveBed.IsBuyingBlocked, save: false);
			for (int i = 0; i < roomSaveBed.FurnitureUpgrades.Length; i++)
			{
				SetFurnitureUpgrade(i, roomSaveBed.FurnitureUpgrades[i], isNeedToSave: false);
			}
			SetPlaceUpgrade(roomSaveBed.PlaceUpgrade, isNeedToSave: false);
			SetSpeedUpgrade(roomSaveBed.SpeedUpgrade, isNeedToSave: false);
			SetQueuePlaceUpgrade(roomSaveBed.QueuePlaceUpgrade, isNeedToSave: false);
			if (!IsRoomBlocked)
			{
				PlayerPrefs.SetInt("bed_room_bought", 1);
				PlayerPrefs.Save();
			}
		}
	}
}
