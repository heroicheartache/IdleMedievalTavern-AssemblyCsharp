using System;
using System.Globalization;
using Newtonsoft.Json;
using UnityEngine;

public class TraderContext : IContext
{
	private readonly ConfigManager _configManager;

	private int _countFreeTrades;

	private DateTime _lastFreeTradesUpdateTime;

	private string CountFreeTradesKey => "game_save_trader_count_free_trades";

	private string LastFreeTradesUpdateTimeKey => "game_save_trader_last_update_time";

	public int CountFreeTrades
	{
		get
		{
			return _countFreeTrades;
		}
		set
		{
			_countFreeTrades = value;
			PlayerPrefs.SetInt(CountFreeTradesKey, _countFreeTrades);
			PlayerPrefs.Save();
		}
	}

	public DateTime LastFreeTradesUpdateTime
	{
		get
		{
			return _lastFreeTradesUpdateTime;
		}
		set
		{
			_lastFreeTradesUpdateTime = value;
			PlayerPrefs.SetString(LastFreeTradesUpdateTimeKey, _lastFreeTradesUpdateTime.ToString(CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}
	}

	public TraderContext(ConfigManager configManager)
	{
		_configManager = configManager;
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(CountFreeTradesKey))
		{
			_countFreeTrades = PlayerPrefs.GetInt(CountFreeTradesKey);
		}
		if (PlayerPrefs.HasKey(LastFreeTradesUpdateTimeKey))
		{
			_lastFreeTradesUpdateTime = DateTime.Parse(PlayerPrefs.GetString(LastFreeTradesUpdateTimeKey), CultureInfo.InvariantCulture);
		}
	}

	public void SetDefaults()
	{
		_countFreeTrades = _configManager.GetMetaConfig().MaxCountFreeTrades;
		_lastFreeTradesUpdateTime = DateTime.MinValue;
	}

	public void ClearAll()
	{
		CountFreeTrades = _configManager.GetMetaConfig().MaxCountFreeTrades;
		LastFreeTradesUpdateTime = DateTime.MinValue;
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			countFreeTrades = CountFreeTrades,
			lastFreeTradesUpdateTime = LastFreeTradesUpdateTime
		});
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			countFreeTrades = 0,
			lastFreeTradesUpdateTime = default(DateTime)
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		CountFreeTrades = anon.countFreeTrades;
		LastFreeTradesUpdateTime = anon.lastFreeTradesUpdateTime;
	}
}
