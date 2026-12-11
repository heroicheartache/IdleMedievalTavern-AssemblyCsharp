using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using UnityEngine;

public class DailyTaskContext : IContext
{
	private DateTime _lastReloadTime;

	private List<DailyTaskConfig> _activeTasks;

	private List<int> _currentValue;

	private List<int> _targetValue;

	private bool _isTakeReward;

	private string LastReloadTimeKey => "game_save_daily_task_last_reload_time";

	private string ActiveTasksKey => "game_save_daily_task_active_Tasks";

	private string CurrentValueKey => "game_save_daily_task_current_value";

	private string TargetValueKey => "game_save_daily_task_target_value";

	private string IsTakeRewardKey => "game_save_daily_task_is_take_reward";

	public DateTime LastTimeReloadGame
	{
		get
		{
			return _lastReloadTime;
		}
		set
		{
			_lastReloadTime = value;
			PlayerPrefs.SetString(LastReloadTimeKey, _lastReloadTime.ToString(CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}
	}

	public List<DailyTaskConfig> ActiveTasks
	{
		get
		{
			return _activeTasks;
		}
		set
		{
			_activeTasks = value;
			PlayerPrefs.SetString(ActiveTasksKey, JsonConvert.SerializeObject(_activeTasks));
			PlayerPrefs.Save();
		}
	}

	public List<int> CurrentValues
	{
		get
		{
			return _currentValue;
		}
		set
		{
			_currentValue = value;
			PlayerPrefs.SetString(CurrentValueKey, JsonConvert.SerializeObject(_currentValue));
			PlayerPrefs.Save();
		}
	}

	public List<int> TargetValue
	{
		get
		{
			return _targetValue;
		}
		set
		{
			_targetValue = value;
			PlayerPrefs.SetString(TargetValueKey, JsonConvert.SerializeObject(_targetValue));
			PlayerPrefs.Save();
		}
	}

	public bool IsTakeReward
	{
		get
		{
			return _isTakeReward;
		}
		set
		{
			_isTakeReward = value;
			PlayerPrefs.SetInt(IsTakeRewardKey, _isTakeReward ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public DailyTaskContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(LastReloadTimeKey))
		{
			_lastReloadTime = DateTime.Parse(PlayerPrefs.GetString(LastReloadTimeKey), CultureInfo.InvariantCulture);
		}
		if (PlayerPrefs.HasKey(ActiveTasksKey))
		{
			_activeTasks = JsonConvert.DeserializeObject<List<DailyTaskConfig>>(PlayerPrefs.GetString(ActiveTasksKey));
		}
		if (PlayerPrefs.HasKey(CurrentValueKey))
		{
			_currentValue = JsonConvert.DeserializeObject<List<int>>(PlayerPrefs.GetString(CurrentValueKey));
		}
		if (PlayerPrefs.HasKey(TargetValueKey))
		{
			_targetValue = JsonConvert.DeserializeObject<List<int>>(PlayerPrefs.GetString(TargetValueKey));
		}
		if (PlayerPrefs.HasKey(IsTakeRewardKey))
		{
			_isTakeReward = PlayerPrefs.GetInt(IsTakeRewardKey) == 1;
		}
	}

	public void SetDefaults()
	{
		_lastReloadTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-1.0);
		_activeTasks = new List<DailyTaskConfig>();
		_currentValue = new List<int>();
		_targetValue = new List<int>();
		_isTakeReward = false;
	}

	public void ClearAll()
	{
		LastTimeReloadGame = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-1.0);
		ActiveTasks = new List<DailyTaskConfig>();
		CurrentValues = new List<int>();
		TargetValue = new List<int>();
		IsTakeReward = false;
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			lastTimeReloadGame = LastTimeReloadGame,
			activeTasks = ActiveTasks,
			currentValue = CurrentValues,
			targetValue = TargetValue,
			isTakeReward = IsTakeReward
		});
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			lastTimeReloadGame = default(DateTime),
			activeTasks = new List<DailyTaskConfig>(),
			currentValue = new List<int>(),
			targetValue = new List<int>(),
			isTakeReward = false
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		LastTimeReloadGame = anon.lastTimeReloadGame;
		ActiveTasks = anon.activeTasks;
		CurrentValues = anon.currentValue;
		TargetValue = anon.targetValue;
		IsTakeReward = anon.isTakeReward;
	}
}
