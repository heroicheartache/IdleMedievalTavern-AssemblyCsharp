using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using UnityEngine;

public class MinigameContext : IContext
{
	private DateTime _lastTimeReloadGame;

	private int _completedLevels;

	private int _lastCurrentLevel;

	private List<int> _claimedLevels;

	private int _reloadCounter;

	private bool _lastLevelCompleted;

	private string LastTimeReloadGameKey => "game_save_minigame_reload_time";

	private string CompletedLevelsKey => "game_save_minigame_completed_levels";

	private string LastCurrentLevelKey => "game_save_minigame_last_curr_level";

	private string ClaimedLevelsKey => "game_save_minigame_claimed_levels";

	private string ReloadCounterKey => "game_save_minigame_reload_counter";

	private string LastLevelCompletedKey => "game_save_minigame_last_level_completed";

	public DateTime LastTimeReloadGame
	{
		get
		{
			return _lastTimeReloadGame;
		}
		set
		{
			_lastTimeReloadGame = value;
			PlayerPrefs.SetString(LastTimeReloadGameKey, _lastTimeReloadGame.ToString(CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}
	}

	public int CompletedLevels
	{
		get
		{
			return _completedLevels;
		}
		set
		{
			_completedLevels = value;
			PlayerPrefs.SetInt(CompletedLevelsKey, _completedLevels);
			PlayerPrefs.Save();
		}
	}

	public int LastCurrentLevel
	{
		get
		{
			return _lastCurrentLevel;
		}
		set
		{
			_lastCurrentLevel = value;
			PlayerPrefs.SetInt(LastCurrentLevelKey, _lastCurrentLevel);
			PlayerPrefs.Save();
		}
	}

	public List<int> ClaimedLevels
	{
		get
		{
			return _claimedLevels;
		}
		set
		{
			_claimedLevels = value;
			PlayerPrefs.SetString(ClaimedLevelsKey, JsonConvert.SerializeObject(_claimedLevels));
			PlayerPrefs.Save();
		}
	}

	public bool LastLevelCompleted
	{
		get
		{
			return _lastLevelCompleted;
		}
		set
		{
			_lastLevelCompleted = value;
			PlayerPrefs.SetInt(LastLevelCompletedKey, _lastLevelCompleted ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public int ReloadCounter
	{
		get
		{
			return _reloadCounter;
		}
		set
		{
			_reloadCounter = value;
			PlayerPrefs.SetInt(ReloadCounterKey, _reloadCounter);
			PlayerPrefs.Save();
		}
	}

	public MinigameContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(LastTimeReloadGameKey))
		{
			_lastTimeReloadGame = DateTime.Parse(PlayerPrefs.GetString(LastTimeReloadGameKey), CultureInfo.InvariantCulture);
		}
		if (PlayerPrefs.HasKey(CompletedLevelsKey))
		{
			_completedLevels = PlayerPrefs.GetInt(CompletedLevelsKey);
		}
		if (PlayerPrefs.HasKey(LastCurrentLevelKey))
		{
			_lastCurrentLevel = PlayerPrefs.GetInt(LastCurrentLevelKey);
		}
		if (PlayerPrefs.HasKey(ClaimedLevelsKey))
		{
			_claimedLevels = JsonConvert.DeserializeObject<List<int>>(PlayerPrefs.GetString(ClaimedLevelsKey));
		}
		if (PlayerPrefs.HasKey(ReloadCounterKey))
		{
			_reloadCounter = PlayerPrefs.GetInt(ReloadCounterKey);
		}
		if (PlayerPrefs.HasKey(LastLevelCompletedKey))
		{
			_lastLevelCompleted = PlayerPrefs.GetInt(LastLevelCompletedKey) == 1;
		}
	}

	public void SetDefaults()
	{
		_lastTimeReloadGame = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-1.0);
		_completedLevels = 1;
		_lastCurrentLevel = 0;
		_claimedLevels = new List<int>();
		_reloadCounter = 0;
		_lastLevelCompleted = false;
	}

	public void ClearAll()
	{
		LastTimeReloadGame = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-1.0);
		CompletedLevels = 1;
		LastCurrentLevel = 0;
		ClaimedLevels = new List<int>();
		ReloadCounter = 0;
		LastLevelCompleted = false;
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			lastTimeReloadGame = LastTimeReloadGame,
			completedLevels = CompletedLevels,
			lastCurrentLevel = LastCurrentLevel,
			claimedLevels = ClaimedLevels,
			reloadCounter = ReloadCounter,
			lastLevelCompleted = LastLevelCompleted
		});
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			lastTimeReloadGame = default(DateTime),
			completedLevels = 0,
			lastCurrentLevel = 0,
			claimedLevels = new List<int>(),
			reloadCounter = 0,
			lastLevelCompleted = false
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		LastTimeReloadGame = anon.lastTimeReloadGame;
		CompletedLevels = anon.completedLevels;
		LastCurrentLevel = anon.lastCurrentLevel;
		ClaimedLevels = anon.claimedLevels;
		ReloadCounter = anon.reloadCounter;
		LastLevelCompleted = anon.lastLevelCompleted;
	}
}
