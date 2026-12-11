using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class CustomHeroesContext : IContext
{
	private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
	{
		TypeNameHandling = TypeNameHandling.All,
		TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full
	};

	private List<CustomHero> _heroes;

	private string HeroesKey => "game_save_custom_heroes";

	public List<CustomHero> Heroes
	{
		get
		{
			return _heroes;
		}
		set
		{
			_heroes = value;
			PlayerPrefs.SetString(HeroesKey, JsonConvert.SerializeObject(Heroes, SerializerSettings));
			PlayerPrefs.Save();
		}
	}

	public CustomHeroesContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(HeroesKey))
		{
			_heroes = JsonConvert.DeserializeObject<List<CustomHero>>(PlayerPrefs.GetString(HeroesKey));
		}
	}

	public void SetDefaults()
	{
		_heroes = new List<CustomHero>();
	}

	public void ClearAll()
	{
		Heroes = new List<CustomHero>();
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(Heroes, SerializerSettings);
	}

	public void Restore(string stringBackup)
	{
		Heroes = JsonConvert.DeserializeObject<List<CustomHero>>(stringBackup);
	}
}
