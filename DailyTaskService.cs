using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class DailyTaskService : ITickable
{
	private GameSave _gameSave;

	private ConfigManager _configManager;

	private SignalBus _signalBus;

	private DailyTaskConfig[] _dailyTasks;

	private Dictionary<KeyCode, DailyTaskType> _keyToTaskType = new Dictionary<KeyCode, DailyTaskType>
	{
		{
			KeyCode.Alpha1,
			DailyTaskType.Quest
		},
		{
			KeyCode.Alpha2,
			DailyTaskType.MetaQuest
		},
		{
			KeyCode.Alpha3,
			DailyTaskType.CaravenSell
		},
		{
			KeyCode.Alpha4,
			DailyTaskType.CaravenSell_x2
		},
		{
			KeyCode.Alpha5,
			DailyTaskType.FillEnergy
		},
		{
			KeyCode.Alpha6,
			DailyTaskType.KnifeHitStage
		}
	};

	[Inject]
	public void Construct(GameSave gameSave, ConfigManager configManager, SignalBus signalBus)
	{
		_configManager = configManager;
		_signalBus = signalBus;
		_gameSave = gameSave;
	}

	public void Tick()
	{
		if (_gameSave.SavesLoaded)
		{
			CheckReloadTime();
			FastCheck();
		}
	}

	public void CheckPanel()
	{
		if (_gameSave.DailyTask.CurrentValues.Count == 0)
		{
			_signalBus.Fire(new SignalEnableNotificationDotDailyTask(state: false));
			return;
		}
		bool state = _gameSave.DailyTask.CurrentValues.Zip(_gameSave.DailyTask.TargetValue, (int current, int target) => current >= target).All((bool x) => x);
		if (!_gameSave.DailyTask.IsTakeReward)
		{
			_signalBus.Fire(new SignalEnableNotificationDotDailyTask(state));
		}
	}

	public void AddTaskValue(DailyTaskType dailyTaskType)
	{
		List<int> currentValues = _gameSave.DailyTask.CurrentValues;
		string taskKey = GetTaskKey(dailyTaskType);
		for (int i = 0; i < _gameSave.DailyTask.ActiveTasks.Count; i++)
		{
			if (_gameSave.DailyTask.ActiveTasks[i].TaskType == taskKey)
			{
				currentValues[i]++;
			}
		}
		_gameSave.DailyTask.CurrentValues = currentValues;
		CheckPanel();
	}

	public void ChangeRandomTasks(int itemsLength)
	{
		_dailyTasks = _configManager.GetDailyTasksConfig();
		List<DailyTaskConfig> list = _dailyTasks.OrderBy((DailyTaskConfig x) => Guid.NewGuid()).Take(itemsLength).ToList();
		_gameSave.DailyTask.ActiveTasks = list;
		_gameSave.DailyTask.TargetValue = list.Select((DailyTaskConfig x) => UnityEngine.Random.Range(x.MinValue, x.MaxValue + 1)).ToList();
		_gameSave.DailyTask.CurrentValues = Enumerable.Repeat(0, itemsLength).ToList();
	}

	public DailyTaskConfig GetNewRandomTask()
	{
		bool flag = true;
		DailyTaskConfig result = null;
		do
		{
			result = _configManager.GetDailyTasksConfig()[UnityEngine.Random.Range(0, _configManager.GetDailyTasksConfig().Length)];
		}
		while (_gameSave.DailyTask.ActiveTasks.Any((DailyTaskConfig x) => x.TaskType == result.TaskType));
		return result;
	}

	public string GetTimeToReload()
	{
		TimeSpan refreshTimeSpan = GetRefreshTimeSpan();
		return $"{(int)refreshTimeSpan.TotalHours:00}:{refreshTimeSpan.Minutes:00}:{refreshTimeSpan.Seconds:00}";
	}

	private void CheckReloadTime()
	{
		if (GetRefreshTimeSpan() <= TimeSpan.Zero || Input.GetKeyDown(KeyCode.R))
		{
			_gameSave.DailyTask.LastTimeReloadGame = DateTime.Now;
			_gameSave.DailyTask.ActiveTasks = new List<DailyTaskConfig>();
			_gameSave.DailyTask.CurrentValues = new List<int>();
			_gameSave.DailyTask.TargetValue = new List<int>();
			_gameSave.DailyTask.IsTakeReward = false;
		}
	}

	private void FastCheck()
	{
		foreach (KeyValuePair<KeyCode, DailyTaskType> item in _keyToTaskType)
		{
			if (Input.GetKeyDown(item.Key))
			{
				AddTaskValue(item.Value);
			}
		}
	}

	private TimeSpan GetRefreshTimeSpan()
	{
		DateTime now = DateTime.Now;
		DateTime lastTimeReloadGame = _gameSave.DailyTask.LastTimeReloadGame;
		return new DateTime(lastTimeReloadGame.Year, lastTimeReloadGame.Month, lastTimeReloadGame.Day).AddDays(1.0) - now;
	}

	private string GetTaskKey(DailyTaskType dailyTaskType)
	{
		string result = string.Empty;
		switch (dailyTaskType)
		{
		case DailyTaskType.Quest:
			result = "daily_goal_quest";
			break;
		case DailyTaskType.MetaQuest:
			result = "daily_goal_meta_quest";
			break;
		case DailyTaskType.CaravenSell:
			result = "daily_goal_caraven_sell";
			break;
		case DailyTaskType.CaravenSell_x2:
			result = "daily_goal_caraven_sell_x2";
			break;
		case DailyTaskType.FillEnergy:
			result = "daily_goal_fill_energy";
			break;
		case DailyTaskType.KnifeHitStage:
			result = "daily_goal_knife_hit_stage";
			break;
		}
		return result;
	}
}
