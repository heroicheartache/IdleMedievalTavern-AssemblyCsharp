using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

public class CustomersContext : IContext
{
	private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
	{
		Converters = new List<JsonConverter>
		{
			new Vector3Converter()
		}
	};

	private readonly int _tavernNumber;

	private Dictionary<string, CustomerSave> _customers = new Dictionary<string, CustomerSave>();

	private string CustomerIdsKey => string.Format("{0}_customers_{1}_ids", "game_save", _tavernNumber);

	private string CustomerInfoKey => string.Format("{0}_customers_{1}_info", "game_save", _tavernNumber);

	private string CustomerNeedsKey => string.Format("{0}_customers_{1}_needs", "game_save", _tavernNumber);

	private string CustomerRoomStateKey => string.Format("{0}_customers_{1}_room_state", "game_save", _tavernNumber);

	private string CustomerTransformKey => string.Format("{0}_customers_{1}_transform", "game_save", _tavernNumber);

	public Dictionary<string, CustomerSave> Customers
	{
		get
		{
			return _customers;
		}
		set
		{
			_customers = value;
			foreach (CustomerSave value2 in _customers.Values)
			{
				SetCustomerInfo(value2.UniqueId, value2.CustomerType, value2.Level, value2.HeroClassType, value2.QuestConfig, value2.Needs);
				SetCustomerNeeds(value2.UniqueId, value2.ServedNeeds, value2.CurrentNeedsIndex);
				SetCustomerRoomState(value2.UniqueId, value2.RoomState);
				SetCustomerTransform(value2.UniqueId, value2.Position, value2.Rotation);
			}
			UpdateCustomerIds();
		}
	}

	public CustomersContext(int tavernNumber)
	{
		_tavernNumber = tavernNumber;
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(CustomerIdsKey))
		{
			_customers.Clear();
			string[] array = JsonConvert.DeserializeObject<string[]>(PlayerPrefs.GetString(CustomerIdsKey, "[]"));
			foreach (string text in array)
			{
				(CustomerType, int, HeroClassType, QuestConfig, List<CustomerNeeds>) tuple = LoadCustomerInfo(text);
				CustomerType item = tuple.Item1;
				int item2 = tuple.Item2;
				HeroClassType item3 = tuple.Item3;
				QuestConfig item4 = tuple.Item4;
				List<CustomerNeeds> item5 = tuple.Item5;
				(List<bool>, int) tuple2 = LoadCustomerNeeds(text);
				List<bool> item6 = tuple2.Item1;
				int item7 = tuple2.Item2;
				CustomerRoomState roomState = LoadCustomerRoomState(text);
				(Vector3, float) tuple3 = LoadCustomerTransform(text);
				Vector3 item8 = tuple3.Item1;
				float item9 = tuple3.Item2;
				CustomerSave value = new CustomerSave
				{
					UniqueId = text,
					CustomerType = item,
					Level = item2,
					HeroClassType = item3,
					QuestConfig = item4,
					Needs = item5,
					ServedNeeds = item6,
					CurrentNeedsIndex = item7,
					RoomState = roomState,
					Position = item8,
					Rotation = item9
				};
				_customers.Add(text, value);
			}
		}
	}

	public void AddCustomer(CustomerSave customerSave)
	{
		SetCustomerInfo(customerSave.UniqueId, customerSave.CustomerType, customerSave.Level, customerSave.HeroClassType, customerSave.QuestConfig, customerSave.Needs);
		SetCustomerNeeds(customerSave.UniqueId, customerSave.ServedNeeds, customerSave.CurrentNeedsIndex);
		SetCustomerRoomState(customerSave.UniqueId, customerSave.RoomState);
		SetCustomerTransform(customerSave.UniqueId, customerSave.Position, customerSave.Rotation);
		_customers.Add(customerSave.UniqueId, customerSave);
		UpdateCustomerIds();
	}

	public void RemoveCustomer(string uniqueId)
	{
		_customers.Remove(uniqueId);
		UpdateCustomerIds();
	}

	public void SetCustomerInfo(string uniqueId, CustomerType customerType, int level, HeroClassType heroClassType, QuestConfig questConfig, List<CustomerNeeds> needs)
	{
		string key = CustomerInfoKey + "_" + uniqueId;
		var value = new { customerType, level, heroClassType, questConfig, needs };
		PlayerPrefs.SetString(key, JsonConvert.SerializeObject(value));
		PlayerPrefs.Save();
	}

	public void SetCustomerNeeds(string uniqueId, List<bool> servedNeeds, int currNeedsIndex)
	{
		string text = CustomerNeedsKey + "_" + uniqueId;
		PlayerPrefs.SetString(text + "_served", JsonConvert.SerializeObject(servedNeeds));
		PlayerPrefs.SetInt(text + "_curr_index", currNeedsIndex);
		PlayerPrefs.Save();
	}

	public void SetCustomerRoomState(string uniqueId, CustomerRoomState roomState)
	{
		string text = CustomerRoomStateKey + "_" + uniqueId;
		PlayerPrefs.SetString(text + "_room_id", roomState.RoomId);
		PlayerPrefs.SetInt(text + "_waiting_hall_id", roomState.WaitingHallId);
		PlayerPrefs.SetInt(text + "_waiting_hall_place_id", roomState.WaitingHallPlaceId);
		PlayerPrefs.SetInt(text + "_place_id", roomState.PlaceId);
		PlayerPrefs.SetInt(text + "_action_id", roomState.ActionId);
		PlayerPrefs.SetFloat(text + "_passed_time", roomState.PassedTime);
		PlayerPrefs.Save();
	}

	public void SetCustomerTransform(string uniqueId, Vector3 position, float rotation)
	{
		string text = CustomerTransformKey + "_" + uniqueId;
		PlayerPrefs.SetString(value: JsonConvert.SerializeObject(new { position, rotation }, SerializerSettings), key: text + "_transform");
		PlayerPrefs.Save();
	}

	private void UpdateCustomerIds()
	{
		PlayerPrefs.SetString(CustomerIdsKey, JsonConvert.SerializeObject(_customers.Keys.ToArray()));
		PlayerPrefs.Save();
	}

	private (CustomerType, int, HeroClassType, QuestConfig, List<CustomerNeeds>) LoadCustomerInfo(string uniqueId)
	{
		string key = CustomerInfoKey + "_" + uniqueId;
		var anonymousTypeObject = new
		{
			customerType = CustomerType.Guest,
			level = 0,
			heroClassType = (HeroClassType)0,
			questConfig = default(QuestConfig),
			needs = new List<CustomerNeeds>()
		};
		CustomerType item;
		int item2;
		HeroClassType item3;
		QuestConfig item4;
		List<CustomerNeeds> item5;
		try
		{
			var anon = JsonConvert.DeserializeAnonymousType(PlayerPrefs.GetString(key), anonymousTypeObject);
			item = anon.customerType;
			item2 = anon.level;
			item3 = anon.heroClassType;
			item4 = anon.questConfig;
			item5 = anon.needs;
		}
		catch
		{
			item = CustomerType.Guest;
			item2 = 1;
			item3 = HeroClassType.Knight;
			item4 = default;
			item5 = new List<CustomerNeeds>();
		}
		return (item, item2, item3, item4, item5);
	}

	private (List<bool>, int) LoadCustomerNeeds(string uniqueId)
	{
		string text = CustomerNeedsKey + "_" + uniqueId;
		List<bool> item;
		int item2;
		try
		{
			item = JsonConvert.DeserializeObject<List<bool>>(PlayerPrefs.GetString(text + "_served"));
			item2 = PlayerPrefs.GetInt(text + "_curr_index");
		}
		catch
		{
			item = new List<bool>();
			item2 = 0;
		}
		return (item, item2);
	}

	private CustomerRoomState LoadCustomerRoomState(string uniqueId)
	{
		string text = CustomerRoomStateKey + "_" + uniqueId;
		string roomId;
		int waitingHallId;
		int waitingHallPlaceId;
		int placeId;
		int actionId;
		float passedTime;
		try
		{
			roomId = PlayerPrefs.GetString(text + "_room_id");
			waitingHallId = PlayerPrefs.GetInt(text + "_waiting_hall_id");
			waitingHallPlaceId = PlayerPrefs.GetInt(text + "_waiting_hall_place_id");
			placeId = PlayerPrefs.GetInt(text + "_place_id");
			actionId = PlayerPrefs.GetInt(text + "_action_id");
			passedTime = PlayerPrefs.GetInt(text + "_passed_time");
		}
		catch
		{
			roomId = "";
			waitingHallId = -1;
			waitingHallPlaceId = -1;
			placeId = -1;
			actionId = 0;
			passedTime = 0f;
		}
		return new CustomerRoomState
		{
			RoomId = roomId,
			WaitingHallId = waitingHallId,
			WaitingHallPlaceId = waitingHallPlaceId,
			PlaceId = placeId,
			ActionId = actionId,
			PassedTime = passedTime
		};
	}

	private (Vector3, float) LoadCustomerTransform(string uniqueId)
	{
		string key = CustomerTransformKey + "_" + uniqueId;
		var anonymousTypeObject = new
		{
			position = default(Vector3),
			rotation = 0f
		};
		Vector3 item;
		float item2;
		try
		{
			var anon = JsonConvert.DeserializeAnonymousType(PlayerPrefs.GetString(key), anonymousTypeObject);
			item = anon.position;
			item2 = anon.rotation;
		}
		catch
		{
			item = Vector3.zero;
			item2 = 0f;
		}
		return (item, item2);
	}

	public void SetDefaults()
	{
		_customers = new Dictionary<string, CustomerSave>();
	}

	public void ClearAll()
	{
		_customers.Clear();
		UpdateCustomerIds();
	}

	public void ClearTavern(int tavernNumber)
	{
		string key = string.Format("{0}_customers_{1}_ids", "game_save", tavernNumber);
		string key2 = string.Format("{0}_customers_{1}_info", "game_save", tavernNumber);
		string key3 = string.Format("{0}_customers_{1}_needs", "game_save", tavernNumber);
		string key4 = string.Format("{0}_customers_{1}_room_state", "game_save", tavernNumber);
		string key5 = string.Format("{0}_customers_{1}_transform", "game_save", tavernNumber);
		PlayerPrefs.DeleteKey(key);
		PlayerPrefs.DeleteKey(key2);
		PlayerPrefs.DeleteKey(key3);
		PlayerPrefs.DeleteKey(key4);
		PlayerPrefs.DeleteKey(key5);
		PlayerPrefs.Save();
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(_customers, SerializerSettings);
	}

	public void Restore(string stringBackup)
	{
		_customers = JsonConvert.DeserializeObject<Dictionary<string, CustomerSave>>(stringBackup, SerializerSettings);
		foreach (CustomerSave value in _customers.Values)
		{
			SetCustomerInfo(value.UniqueId, value.CustomerType, value.Level, value.HeroClassType, value.QuestConfig, value.Needs);
			SetCustomerNeeds(value.UniqueId, value.ServedNeeds, value.CurrentNeedsIndex);
			SetCustomerRoomState(value.UniqueId, value.RoomState);
			SetCustomerTransform(value.UniqueId, value.Position, value.Rotation);
		}
		UpdateCustomerIds();
	}
}
