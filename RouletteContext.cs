using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using Newtonsoft.Json;
using UnityEngine;

public class RouletteContext : IContext
{
	private List<BigInteger> _rouletteRewards;

	private DateTime _lastReloadTimeRoulette;

	private bool _isUseFreeSpin;

	private int _tryCount;

	private string LastReloadTimeRouletteKey => "game_save_lastReloadTimeRoulette";

	private string RouletteRewardsKey => "game_save_rouletteRewards";

	private string IsUseFreeSpinKey => "game_save_isUseFreeSpin";

	private string TryCountKey => "game_save_tryCount";

	public DateTime LastReloadTimeRoulette
	{
		get
		{
			return _lastReloadTimeRoulette;
		}
		set
		{
			_lastReloadTimeRoulette = value;
			PlayerPrefs.SetString(LastReloadTimeRouletteKey, _lastReloadTimeRoulette.ToString(CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}
	}

	public bool IsUseFreeSpin
	{
		get
		{
			return _isUseFreeSpin;
		}
		set
		{
			_isUseFreeSpin = value;
			PlayerPrefs.SetInt(IsUseFreeSpinKey, _isUseFreeSpin ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public int TryCount
	{
		get
		{
			return _tryCount;
		}
		set
		{
			_tryCount = value;
			PlayerPrefs.SetInt(TryCountKey, _tryCount);
			PlayerPrefs.Save();
		}
	}

	public List<BigInteger> RouletteRewards
	{
		get
		{
			return _rouletteRewards;
		}
		set
		{
			_rouletteRewards = value;
			PlayerPrefs.SetString(RouletteRewardsKey, JsonConvert.SerializeObject(_rouletteRewards));
			PlayerPrefs.Save();
		}
	}

	public RouletteContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(LastReloadTimeRouletteKey))
		{
			_lastReloadTimeRoulette = DateTime.Parse(PlayerPrefs.GetString(LastReloadTimeRouletteKey), CultureInfo.InvariantCulture);
		}
		if (PlayerPrefs.HasKey(TryCountKey))
		{
			_tryCount = PlayerPrefs.GetInt(TryCountKey);
		}
		if (PlayerPrefs.HasKey(IsUseFreeSpinKey))
		{
			_isUseFreeSpin = PlayerPrefs.GetInt(IsUseFreeSpinKey) == 1;
		}
		if (PlayerPrefs.HasKey(RouletteRewardsKey))
		{
			_rouletteRewards = JsonConvert.DeserializeObject<List<BigInteger>>(PlayerPrefs.GetString(RouletteRewardsKey));
		}
	}

	public void SetDefaults()
	{
		_lastReloadTimeRoulette = DateTime.Now;
		_tryCount = 5;
		_isUseFreeSpin = false;
		_rouletteRewards = new List<BigInteger>();
	}

	public void ClearAll()
	{
		LastReloadTimeRoulette = DateTime.Now;
		TryCount = 5;
		IsUseFreeSpin = false;
		RouletteRewards = new List<BigInteger>();
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new { _lastReloadTimeRoulette, _rouletteRewards, _isUseFreeSpin, _tryCount });
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			_lastReloadTimeRoulette = default(DateTime),
			_rouletteRewards = new List<BigInteger>(),
			_isUseFreeSpin = false,
			_tryCount = 0
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		LastReloadTimeRoulette = anon._lastReloadTimeRoulette;
		RouletteRewards = anon._rouletteRewards;
		IsUseFreeSpin = anon._isUseFreeSpin;
		TryCount = anon._tryCount;
	}
}
