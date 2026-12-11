using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

[DefaultExecutionOrder(100)]
public class CustomerSpawner : MonoBehaviour
{
	private CustomerObject.Factory _customerFactory;

	private ITavernLogic _tavernLogic;

	private CustomerVisitService _customerVisitService;

	private GameSave _gameSave;

	private RoomsHolder _roomsHolder;

	private ConfigManager _configManager;

	private List<CustomerObject> _customers = new List<CustomerObject>();

	private float _lastSpawnTime;

	private int _guestCounter;

	private int _heroCounter;

	private int _questGiverCounter;

	private int _debugCountCustomers;

	private const int MaxCustomers = 45;

	[Inject]
	public void Construct(CustomerObject.Factory customerFactory, ITavernLogic tavernLogic, CustomerVisitService customerVisitService, GameSave gameSave, RoomsHolder roomsHolder, ConfigManager configManager)
	{
		_customerFactory = customerFactory;
		_tavernLogic = tavernLogic;
		_customerVisitService = customerVisitService;
		_gameSave = gameSave;
		_roomsHolder = roomsHolder;
		_configManager = configManager;
	}

	private void Start()
	{
		_lastSpawnTime = float.MinValue;
		Load();
	}

	private void Update()
	{
		_debugCountCustomers = _customers.Count;
		if (!_tavernLogic.IsSpawnAllowed())
		{
			_lastSpawnTime = Time.time;
		}
		else if (_customers.Count < 45)
		{
			float num = 60f / _tavernLogic.CustomersPerMinute();
			if (Time.time - _lastSpawnTime >= num)
			{
				Spawn(1);
			}
		}
	}

	private void Load()
	{
		_customers = new List<CustomerObject>(1000);
		Dictionary<string, CustomerSave> customerSaves = new Dictionary<string, CustomerSave>(_gameSave.Customers.Customers);
		SpawnCustomersFromSave(customerSaves);
	}

	public void Spawn(int count, float delaySec = 1f)
	{
		StartCoroutine(SpawnCharacters(count, delaySec));
	}

	public void Spawn(CustomerType[] customers, float delaySec = 1f)
	{
		StartCoroutine(SpawnCharacters(customers, delaySec));
	}

	private IEnumerator SpawnCharacters(CustomerType[] customers, float delaySec = 1f)
	{
		int i = 0;
		while (i < customers.Length)
		{
			CustomerObject customerObject;
			if (customers[i] == CustomerType.Hero)
			{
				CustomHeroCharacteristics heroCharacteristics = GetHeroCharacteristics();
				customerObject = SpawnCustomer(customers[i], heroCharacteristics);
			}
			else
			{
				customerObject = SpawnCustomer(customers[i], null);
			}
			customerObject.NavMeshAgent.enabled = false;
			customerObject.transform.position = new Vector3(-10000f, 0f, -10000f);
			_customerVisitService.PutCustomerOnRoute(customerObject, null, warpToStart: true);
			_lastSpawnTime = Time.time;
			yield return new WaitForSeconds(delaySec);
			int num = i + 1;
			i = num;
		}
	}

	private IEnumerator SpawnCharacters(int count, float delaySec = 1f)
	{
		int i = 0;
		while (i < count)
		{
			CustomerType customerType = GetCustomerType();
			CustomerObject customerObject;
			if (customerType == CustomerType.Hero)
			{
				CustomHeroCharacteristics heroCharacteristics = GetHeroCharacteristics();
				customerObject = SpawnCustomer(customerType, heroCharacteristics);
			}
			else
			{
				customerObject = SpawnCustomer(customerType, null);
			}
			customerObject.NavMeshAgent.enabled = false;
			customerObject.transform.position = new Vector3(-10000f, 0f, -10000f);
			_customerVisitService.PutCustomerOnRoute(customerObject, null, warpToStart: true);
			_lastSpawnTime = Time.time;
			yield return new WaitForSeconds(delaySec);
			int num = i + 1;
			i = num;
		}
	}

	private void SpawnCustomersFromSave(Dictionary<string, CustomerSave> customerSaves)
	{
		foreach (CustomerSave value in customerSaves.Values)
		{
			CustomerObject customerObject = SpawnBlankCustomer(value.CustomerType, value.HeroClassType);
			customerObject.NavMeshAgent.WarpTo(new Vector3(value.Position.x, value.Position.y, value.Position.z));
			customerObject.transform.eulerAngles = new Vector3(customerObject.transform.eulerAngles.x, value.Rotation, customerObject.transform.eulerAngles.z);
			try
			{
				customerObject.SetUniqueId(value.UniqueId);
				customerObject.SetCustomerLevel(value.Level);
				customerObject.SetNeeds(value.Needs, value.ServedNeeds, value.CurrentNeedsIndex);
				CustomerType customerType = value.CustomerType;
				if (customerType != CustomerType.Hero && customerType == CustomerType.QuestGiver)
				{
					((QuestGiverObject)customerObject).SetQuestInfo(value.QuestConfig);
				}
				if (!string.IsNullOrEmpty(value.RoomState.RoomId))
				{
					customerObject.SetCurrentRoomId(value.RoomState.RoomId, save: false);
					customerObject.SetCurrentRoomStateWaitingHallId(value.RoomState.WaitingHallId, save: false);
					customerObject.SetCurrentRoomStateWaitingHallPlaceId(value.RoomState.WaitingHallPlaceId, save: false);
					customerObject.SetCurrentRoomStatePlaceId(value.RoomState.PlaceId, save: false);
					customerObject.SetCurrentRoomStateActionId(value.RoomState.ActionId, save: false);
					customerObject.SetCurrentRoomStatePassedTime(value.RoomState.PassedTime, save: false);
					BaseRoomObject room = _roomsHolder.GetRoom(value.RoomState.RoomId);
					if (room == null)
					{
						continue;
					}
					if (value.RoomState.WaitingHallId >= 0 && value.RoomState.WaitingHallPlaceId >= 0)
					{
						room.GetWaitingHallById(value.RoomState.WaitingHallId).ForcePutCustomer(customerObject, value.RoomState.WaitingHallPlaceId);
					}
					if (value.RoomState.PlaceId >= 0)
					{
						room.BookAndGetCustomerPlace(customerObject);
					}
				}
			}
			catch
			{
				Object.Destroy(customerObject.gameObject);
				continue;
			}
			UpdateCustomerTypeCount(value.CustomerType);
			_customerVisitService.PutCustomerOnRoute(customerObject, value, warpToStart: false);
			_customers.Add(customerObject);
		}
	}

	private CustomerObject SpawnCustomer(CustomerType type, CustomerCharacteristics characteristics)
	{
		CustomerObject customerObject = SpawnBlankCustomer(type, (characteristics is HeroCharacteristics heroCharacteristics) ? heroCharacteristics.heroClass : ((HeroClassType)0));
		customerObject.SetUniqueId(UUIDUtils.GetUUID());
		customerObject.SetNeeds(GetCustomerNeeds(type));
		customerObject.SetCustomerLevel(GetCustomerLevel(type));
		if (type != CustomerType.Hero && type == CustomerType.QuestGiver)
		{
			((QuestGiverObject)customerObject).SetQuestInfo(GetQuestForQuestGiver());
		}
		_customers.Add(customerObject);
		UpdateCustomerTypeCount(type);
		CreateCustomerSave(customerObject);
		return customerObject;
	}

	private CustomerObject SpawnBlankCustomer(CustomerType type, HeroClassType heroClassType)
	{
		CustomerObject customerObject = _customerFactory.Create(type, heroClassType);
		customerObject.NavMeshAgent.enabled = false;
		customerObject.transform.position = new Vector3(-10000f, 0f, -10000f);
		customerObject.OnSaveNeedsRequest += SaveCustomerNeeds;
		customerObject.OnSaveRoomStateRequest += SaveCustomerRoomState;
		customerObject.OnSaveTransformRequest += SaveCustomerTransform;
		customerObject.OnDestroyed += OnCustomerDestroyed;
		return customerObject;
	}

	private void CreateCustomerSave(CustomerObject customerObject)
	{
		CustomerSave customerSave = new CustomerSave
		{
			UniqueId = customerObject.UniqueId,
			CustomerType = customerObject.CustomerType,
			Level = customerObject.Level,
			HeroClassType = ((customerObject.CustomerType == CustomerType.Hero) ? ((HeroCharacteristics)customerObject.Characteristics).heroClass : ((HeroClassType)0)),
			QuestConfig = ((customerObject is QuestGiverObject questGiverObject) ? questGiverObject.QuestConfig : default(QuestConfig)),
			Needs = customerObject.Needs,
			ServedNeeds = customerObject.ServedNeeds,
			CurrentNeedsIndex = customerObject.CurrentNeedsIndex,
			RoomState = customerObject.RoomState,
			Position = customerObject.transform.position,
			Rotation = customerObject.transform.eulerAngles.y
		};
		_gameSave.Customers.AddCustomer(customerSave);
	}

	private void SaveCustomerNeeds(CustomerObject customerObject)
	{
		_gameSave.Customers.SetCustomerNeeds(customerObject.UniqueId, customerObject.ServedNeeds, customerObject.CurrentNeedsIndex);
	}

	private void SaveCustomerRoomState(CustomerObject customerObject)
	{
		_gameSave.Customers.SetCustomerRoomState(customerObject.UniqueId, customerObject.RoomState);
	}

	private void SaveCustomerTransform(CustomerObject customerObject)
	{
		Vector3 position = customerObject.transform.position;
		float y = customerObject.transform.eulerAngles.y;
		_gameSave.Customers.SetCustomerTransform(customerObject.UniqueId, position, y);
	}

	private void OnCustomerDestroyed(CustomerObject customerObject)
	{
		_gameSave.Customers.RemoveCustomer(customerObject.UniqueId);
		_customers.Remove(customerObject);
	}

	public bool IsThereBeCustomerCurrently(CustomerType type)
	{
		return _customers.Exists((CustomerObject x) => x.CustomerType == type);
	}

	private List<CustomerNeeds> GetCustomerNeeds(CustomerType type)
	{
		return type switch
		{
			CustomerType.Hero => GetHeroNeeds(), 
			CustomerType.QuestGiver => GetQuestGiverNeeds(), 
			_ => GetGuestNeeds(), 
		};
	}

	private int GetCustomerLevel(CustomerType type)
	{
		return type switch
		{
			CustomerType.Hero => GetHeroLevel(), 
			CustomerType.QuestGiver => GetQuestGiverLevel(), 
			_ => 1, 
		};
	}

	private void UpdateCustomerTypeCount(CustomerType type)
	{
		switch (type)
		{
		case CustomerType.QuestGiver:
			_questGiverCounter++;
			break;
		case CustomerType.Hero:
			_heroCounter++;
			break;
		default:
			_guestCounter++;
			break;
		}
	}

	private void ShuffleInOrder(List<CustomerNeeds> list)
	{
		SortedDictionary<float, CustomerNeeds> sortedDictionary = new SortedDictionary<float, CustomerNeeds>();
		foreach (CustomerNeeds item in list)
		{
			foreach (BaseRoomObject allRoom in _roomsHolder.GetAllRooms())
			{
				if (item == allRoom.ServedNeeds && !allRoom.IsRoomBlocked)
				{
					float num;
					for (num = allRoom.FreeCustomerPlaceNum(); sortedDictionary.ContainsKey(num); num += 0.001f)
					{
					}
					sortedDictionary.Add(num, item);
				}
			}
		}
		list.Clear();
		foreach (float key in sortedDictionary.Keys)
		{
			list.Insert(0, sortedDictionary[key]);
		}
	}

	private CustomerType GetCustomerType()
	{
		if (_guestCounter == 0 && _heroCounter == 0 && _questGiverCounter == 0)
		{
			return CustomerType.QuestGiver;
		}
		if (_guestCounter == 0 && _heroCounter == 0 && _questGiverCounter == 1)
		{
			return CustomerType.Hero;
		}
		float num = (float)_guestCounter / (float)Mathf.Max(_heroCounter + _questGiverCounter, 1);
		float num2 = (float)_questGiverCounter / (float)Mathf.Max(_heroCounter, 1);
		if (num <= _tavernLogic.GuestCoeff())
		{
			return CustomerType.Guest;
		}
		if (num2 <= _tavernLogic.QuestGiverCoeff())
		{
			return CustomerType.QuestGiver;
		}
		return CustomerType.Hero;
	}

	private CustomHeroCharacteristics GetHeroCharacteristics()
	{
		List<HeroClassType> list = _tavernLogic.AllowedHeroClasses();
		HeroClassType heroClass = list[Random.Range(0, list.Count)];
		return new CustomHeroCharacteristics
		{
			heroClass = heroClass
		};
	}

	private List<CustomerNeeds> GetGuestNeeds()
	{
		List<CustomerNeeds> list = new List<CustomerNeeds>
		{
			CustomerNeeds.Drink,
			CustomerNeeds.Eat,
			CustomerNeeds.Sleep,
			CustomerNeeds.Heal,
			CustomerNeeds.AxeThrowing,
			CustomerNeeds.AxeThrowing2,
			CustomerNeeds.AxeThrowing3,
			CustomerNeeds.MagicAmulet,
			CustomerNeeds.AxeThrowing4
		};
		ShuffleInOrder(list);
		return list;
	}

	private List<CustomerNeeds> GetQuestGiverNeeds()
	{
		List<CustomerNeeds> list = new List<CustomerNeeds>
		{
			CustomerNeeds.Drink,
			CustomerNeeds.Eat,
			CustomerNeeds.Sleep,
			CustomerNeeds.Heal,
			CustomerNeeds.AxeThrowing,
			CustomerNeeds.AxeThrowing2,
			CustomerNeeds.AxeThrowing3,
			CustomerNeeds.MagicAmulet,
			CustomerNeeds.AxeThrowing4
		};
		List<CustomerNeeds> list2 = new List<CustomerNeeds>();
		if (_gameSave.Tutorial.TutorialStage > 3 && Random.Range(0f, 1f) <= _tavernLogic.OnlyQuestTaskQuestGiverCoeff())
		{
			list2.Clear();
		}
		else
		{
			ShuffleInOrder(list);
			list2.Add(list[0]);
		}
		list2.Add(CustomerNeeds.Quest);
		return list2;
	}

	private int GetQuestGiverLevel()
	{
		return Random.Range(_tavernLogic.MinQuestGiverLevel(), _tavernLogic.MaxQuestGiverLevel() + 1);
	}

	private QuestConfig GetQuestForQuestGiver()
	{
		int num = int.MaxValue;
		int num2 = int.MinValue;
		TavernQuestsConfig tavernQuestsConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).TavernQuestsConfig;
		QuestConfig[] quests = tavernQuestsConfig.Quests;
		for (int i = 0; i < quests.Length; i++)
		{
			QuestConfig questConfig = quests[i];
			if (num > questConfig.Difficulty)
			{
				num = questConfig.Difficulty;
			}
			if (num2 < questConfig.Difficulty)
			{
				num2 = questConfig.Difficulty;
			}
		}
		num2 = ((_tavernLogic.MaxQuestDifficulty() < num2) ? _tavernLogic.MaxQuestDifficulty() : num2);
		int randomDifficulty = Random.Range(num, num2 + 1);
		HashSet<QuestHeroClass> hashSet = new HashSet<QuestHeroClass>();
		foreach (QuestConfig item in tavernQuestsConfig.Quests.Where((QuestConfig x) => x.Difficulty == randomDifficulty))
		{
			if ((_tavernLogic.AllowedQuestClasses() & item.Class) == item.Class)
			{
				hashSet.Add(item.Class);
			}
		}
		QuestHeroClass randomClass = hashSet.ElementAt(Random.Range(0, hashSet.Count));
		List<QuestConfig> list = tavernQuestsConfig.Quests.Where((QuestConfig x) => x.Difficulty == randomDifficulty && x.Class == randomClass).ToList();
		return list[Random.Range(0, list.Count)];
	}

	private List<CustomerNeeds> GetHeroNeeds()
	{
		List<CustomerNeeds> list = new List<CustomerNeeds>
		{
			CustomerNeeds.Drink,
			CustomerNeeds.Eat,
			CustomerNeeds.Sleep,
			CustomerNeeds.Heal,
			CustomerNeeds.AxeThrowing,
			CustomerNeeds.AxeThrowing2,
			CustomerNeeds.AxeThrowing3,
			CustomerNeeds.MagicAmulet,
			CustomerNeeds.AxeThrowing4
		};
		ShuffleInOrder(list);
		if (_gameSave.Tutorial.TutorialStage > 3 && Random.Range(0f, 1f) <= _tavernLogic.OnlyQuestTaskHeroCoeff())
		{
			list.Clear();
		}
		list.Add(CustomerNeeds.Quest);
		return list;
	}

	private int GetHeroLevel()
	{
		return Random.Range(_tavernLogic.MinHeroLevel(), _tavernLogic.MaxHeroLevel() + 1);
	}
}
