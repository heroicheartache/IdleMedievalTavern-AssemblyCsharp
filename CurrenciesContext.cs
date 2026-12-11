using System;
using System.Numerics;
using Newtonsoft.Json;
using UnityEngine;

public class CurrenciesContext : IContext
{
	private readonly ConfigManager _configManager;

	private readonly int _tavernNumber;

	private BigInteger _coins;

	private BigInteger _rating;

	private BigInteger _gems;

	private BigInteger _energy;

	private BigInteger _armorScrolls;

	private BigInteger _heroScrolls;

	private BigInteger _skillScrolls;

	private string CoinsKey => string.Format("{0}_currencies_{1}_coins", "game_save", _tavernNumber);

	private string RatingKey => string.Format("{0}_currencies_{1}_rating", "game_save", _tavernNumber);

	private string GemsKey => "game_save_currencies_gems";

	private string EnergyKey => "game_save_currencies_energy";

	private string ArmorScrollsKey => "game_save_currencies_armor_scrolls";

	private string HeroScrollsKey => "game_save_currencies_hero_scrolls";

	private string SkillScrollsKey => "game_save_currencies_skill_scrolls";

	public BigInteger Coins
	{
		get
		{
			return _coins;
		}
		set
		{
			_coins = value;
			PlayerPrefs.SetString(CoinsKey, value.ToString());
			PlayerPrefs.Save();
		}
	}

	public BigInteger Rating
	{
		get
		{
			return _rating;
		}
		set
		{
			_rating = value;
			PlayerPrefs.SetString(RatingKey, value.ToString());
			PlayerPrefs.Save();
			PlayerPrefs.Save();
		}
	}

	public BigInteger Gems
	{
		get
		{
			return _gems;
		}
		set
		{
			_gems = value;
			PlayerPrefs.SetString(GemsKey, value.ToString());
			PlayerPrefs.Save();
		}
	}

	public BigInteger Energy
	{
		get
		{
			return _energy;
		}
		set
		{
			_energy = value;
			PlayerPrefs.SetString(EnergyKey, value.ToString());
			PlayerPrefs.Save();
		}
	}

	public BigInteger ArmorScrolls
	{
		get
		{
			return _armorScrolls;
		}
		set
		{
			_armorScrolls = value;
			PlayerPrefs.SetString(ArmorScrollsKey, value.ToString());
			PlayerPrefs.Save();
		}
	}

	public BigInteger HeroScrolls
	{
		get
		{
			return _heroScrolls;
		}
		set
		{
			_heroScrolls = value;
			PlayerPrefs.SetString(HeroScrollsKey, value.ToString());
			PlayerPrefs.Save();
		}
	}

	public BigInteger SkillScrolls
	{
		get
		{
			return _skillScrolls;
		}
		set
		{
			_skillScrolls = value;
			PlayerPrefs.SetString(SkillScrollsKey, value.ToString());
			PlayerPrefs.Save();
		}
	}

	public CurrenciesContext(ConfigManager configManager, int tavernNumber)
	{
		_configManager = configManager;
		_tavernNumber = tavernNumber;
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(CoinsKey))
		{
			_coins = BigInteger.Parse(PlayerPrefs.GetString(CoinsKey));
		}
		if (PlayerPrefs.HasKey(RatingKey))
		{
			_rating = BigInteger.Parse(PlayerPrefs.GetString(RatingKey));
		}
		if (PlayerPrefs.HasKey(GemsKey))
		{
			_gems = BigInteger.Parse(PlayerPrefs.GetString(GemsKey));
		}
		if (PlayerPrefs.HasKey(EnergyKey))
		{
			_energy = BigInteger.Parse(PlayerPrefs.GetString(EnergyKey));
		}
		if (PlayerPrefs.HasKey(ArmorScrollsKey))
		{
			_armorScrolls = BigInteger.Parse(PlayerPrefs.GetString(ArmorScrollsKey));
		}
		if (PlayerPrefs.HasKey(HeroScrollsKey))
		{
			_heroScrolls = BigInteger.Parse(PlayerPrefs.GetString(HeroScrollsKey));
		}
		if (PlayerPrefs.HasKey(SkillScrollsKey))
		{
			_skillScrolls = BigInteger.Parse(PlayerPrefs.GetString(SkillScrollsKey));
		}
	}

	public BigInteger GetOtherTavernCoins(int tavernNumber)
	{
		return BigInteger.Parse(PlayerPrefs.GetString(string.Format("{0}_currencies_{1}_coins", "game_save", tavernNumber), GetDefaultCoins(tavernNumber).ToString()));
	}

	public void SetOtherTavernCoins(int tavernNumber, BigInteger coins)
	{
		PlayerPrefs.SetString(string.Format("{0}_currencies_{1}_coins", "game_save", tavernNumber), coins.ToString());
		PlayerPrefs.Save();
	}

	public BigInteger GetOtherTavernRating(int tavernNumber)
	{
		return BigInteger.Parse(PlayerPrefs.GetString(string.Format("{0}_currencies_{1}_rating", "game_save", tavernNumber), "0"));
	}

	public void SetOtherTavernRating(int tavernNumber, BigInteger rating)
	{
		PlayerPrefs.SetString(string.Format("{0}_currencies_{1}_rating", "game_save", tavernNumber), rating.ToString());
		PlayerPrefs.Save();
	}

	private BigInteger GetDefaultCoins(int tavernNumber)
	{
		return tavernNumber switch
		{
			1 => 1200, 
			2 => 5000, 
			3 => 10000, 
			4 => 20000, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public void SetDefaults()
	{
		_coins = GetDefaultCoins(_tavernNumber);
		_rating = 0;
		_gems = 50;
		_energy = _configManager.GetMetaConfig().MaxEnergy;
		_armorScrolls = 0;
		_heroScrolls = 50;
		_skillScrolls = 50;
	}

	public void ClearAll()
	{
		Coins = GetDefaultCoins(_tavernNumber);
		Rating = 0;
		Gems = 50;
		Energy = _configManager.GetMetaConfig().MaxEnergy;
		ArmorScrolls = 0;
		HeroScrolls = 50;
		SkillScrolls = 50;
	}

	public void ClearTavern(int tavernNumber)
	{
		string key = string.Format("{0}_currencies_{1}_coins", "game_save", tavernNumber);
		string key2 = string.Format("{0}_currencies_{1}_rating", "game_save", tavernNumber);
		PlayerPrefs.DeleteKey(key);
		PlayerPrefs.DeleteKey(key2);
		PlayerPrefs.Save();
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			coins = Coins,
			rating = Rating,
			gems = Gems,
			energy = Energy,
			armorScrolls = ArmorScrolls,
			heroScrolls = HeroScrolls,
			skillScrolls = SkillScrolls
		});
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			coins = default(BigInteger),
			rating = default(BigInteger),
			gems = default(BigInteger),
			energy = default(BigInteger),
			armorScrolls = default(BigInteger),
			heroScrolls = default(BigInteger),
			skillScrolls = default(BigInteger)
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		Coins = anon.coins;
		Rating = anon.rating;
		Gems = anon.gems;
		Energy = anon.energy;
		ArmorScrolls = anon.armorScrolls;
		HeroScrolls = anon.heroScrolls;
		SkillScrolls = anon.skillScrolls;
	}
}
