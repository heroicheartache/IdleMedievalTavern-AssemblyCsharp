using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class SteamContext : IContext
{
	private List<SteamShopItem> _steamShopItems;

	private string SteamPriceItemKey => "game_save_steamPriceItem";

	public List<SteamShopItem> SteamShopItems
	{
		get
		{
			return _steamShopItems;
		}
		set
		{
			_steamShopItems = value;
			PlayerPrefs.SetString(SteamPriceItemKey, JsonConvert.SerializeObject(_steamShopItems));
			PlayerPrefs.Save();
		}
	}

	public SteamContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(SteamPriceItemKey))
		{
			_steamShopItems = JsonConvert.DeserializeObject<List<SteamShopItem>>(PlayerPrefs.GetString(SteamPriceItemKey));
		}
	}

	public void SetDefaults()
	{
		_steamShopItems = new List<SteamShopItem>();
	}

	public void ClearAll()
	{
		SteamShopItems = new List<SteamShopItem>();
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			steamShopItems = SteamShopItems
		});
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			steamShopItems = new List<SteamShopItem>()
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		SteamShopItems = anon.steamShopItems;
	}

	public void ClearTavern(int tavernNumber)
	{
	}
}
