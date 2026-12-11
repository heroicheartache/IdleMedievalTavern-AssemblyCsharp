using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class TavernContext : IContext
{
	private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
	{
		TypeNameHandling = TypeNameHandling.All,
		TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full
	};

	private readonly int _tavernNumber;

	private Dictionary<string, IRoomSave> _rooms;

	private string RoomsKey => string.Format("{0}_tavern_{1}_rooms", "game_save", _tavernNumber);

	private Dictionary<string, IRoomSave> Rooms
	{
		get
		{
			return _rooms;
		}
		set
		{
			_rooms = value;
			PlayerPrefs.SetString(RoomsKey, JsonConvert.SerializeObject(_rooms, SerializerSettings));
			PlayerPrefs.Save();
		}
	}

	public TavernContext(int tavernNumber)
	{
		_tavernNumber = tavernNumber;
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(RoomsKey))
		{
			_rooms = JsonConvert.DeserializeObject<Dictionary<string, IRoomSave>>(PlayerPrefs.GetString(RoomsKey), SerializerSettings);
		}
	}

	public void SetOtherTavernRooms(int tavernNumber, Dictionary<string, IRoomSave> rooms)
	{
		PlayerPrefs.SetString(string.Format("{0}_tavern_{1}_rooms", "game_save", tavernNumber), JsonConvert.SerializeObject(rooms, SerializerSettings));
		PlayerPrefs.Save();
	}

	public IRoomSave GetRoom(string name)
	{
		if (Rooms.ContainsKey(name))
		{
			return Rooms[name];
		}
		return null;
	}

	public void SetRoom(string name, IRoomSave roomSave)
	{
		if (Rooms.ContainsKey(name))
		{
			Rooms[name] = roomSave;
		}
		else
		{
			Rooms.Add(name, roomSave);
		}
		Rooms = Rooms;
	}

	public void SetDefaults()
	{
		_rooms = new Dictionary<string, IRoomSave>();
	}

	public void ClearAll()
	{
		Rooms = new Dictionary<string, IRoomSave>();
	}

	public void ClearTavern(int tavernNumber)
	{
		PlayerPrefs.DeleteKey(string.Format("{0}_tavern_{1}_rooms", "game_save", tavernNumber));
		PlayerPrefs.Save();
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(Rooms, SerializerSettings);
	}

	public void Restore(string stringBackup)
	{
		Rooms = JsonConvert.DeserializeObject<Dictionary<string, IRoomSave>>(stringBackup, SerializerSettings);
	}
}
