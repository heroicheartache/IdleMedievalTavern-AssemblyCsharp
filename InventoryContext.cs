using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class InventoryContext : IContext
{
	private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
	{
		TypeNameHandling = TypeNameHandling.All,
		TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full
	};

	private Dictionary<string, GameItem> _items;

	private bool _isDefaultItemsAdded;

	private string ItemsKey => "game_save_inventory_items";

	private string IsDefaultItemsAddedKey => "game_save_inventory_is_default_items_added";

	public Dictionary<string, GameItem> Items
	{
		get
		{
			return _items;
		}
		set
		{
			_items = value;
			PlayerPrefs.SetString(ItemsKey, JsonConvert.SerializeObject(Items, SerializerSettings));
			PlayerPrefs.Save();
		}
	}

	public bool IsDefaultItemsAdded
	{
		get
		{
			return _isDefaultItemsAdded;
		}
		set
		{
			_isDefaultItemsAdded = value;
			PlayerPrefs.SetInt(IsDefaultItemsAddedKey, _isDefaultItemsAdded ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public InventoryContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(ItemsKey))
		{
			_items = JsonConvert.DeserializeObject<Dictionary<string, GameItem>>(PlayerPrefs.GetString(ItemsKey), SerializerSettings);
		}
		if (PlayerPrefs.HasKey(IsDefaultItemsAddedKey))
		{
			_isDefaultItemsAdded = PlayerPrefs.GetInt(IsDefaultItemsAddedKey) == 1;
		}
	}

	public void SetDefaults()
	{
		_items = new Dictionary<string, GameItem>();
		_isDefaultItemsAdded = false;
	}

	public void ClearAll()
	{
		Items = new Dictionary<string, GameItem>();
		IsDefaultItemsAdded = false;
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			items = Items,
			isDefaultItemsAdded = IsDefaultItemsAdded
		}, SerializerSettings);
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			items = new Dictionary<string, GameItem>(),
			isDefaultItemsAdded = false
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject, SerializerSettings);
		Items = anon.items;
		IsDefaultItemsAdded = anon.isDefaultItemsAdded;
	}
}
