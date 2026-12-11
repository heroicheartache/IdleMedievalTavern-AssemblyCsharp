using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class TavernTaskService
{
	private GameSave _gameSave;

	private SignalBus _signalBus;

	private RoomsHolder _roomsHolder;

	private ConfigManager _configManager;

	private TavernTaskDispenser _taskDispenser;

	private LocalizationManager _localizationManager;

	private MetaGameHelper _metaGameHelper;

	private List<TaskConfig> _currentTasks;

	private Dictionary<TaskConfig, object> _lastTaskValues = new Dictionary<TaskConfig, object>();

	private bool _currentTaskCompleted;

	private const int MaxTasksAtTime = 4;

	[Inject]
	public void Construct(GameSave gameSave, SignalBus signalBus, RoomsHolder roomsHolder, ConfigManager configManager, TavernTaskDispenser taskDispenser, LocalizationManager localizationManager, MetaGameHelper metaGameHelper)
	{
		_gameSave = gameSave;
		_signalBus = signalBus;
		_roomsHolder = roomsHolder;
		_configManager = configManager;
		_taskDispenser = taskDispenser;
		_localizationManager = localizationManager;
		_metaGameHelper = metaGameHelper;
		_signalBus.Subscribe<SignalRoomBought>(CheckCurrentTasks);
		_signalBus.Subscribe<SignalRoomPlaceUpgrade>(CheckCurrentTasks);
		_signalBus.Subscribe<SignalRoomQueuePlaceUpgrade>(CheckCurrentTasks);
		_signalBus.Subscribe<SignalRoomItemUpgrade>(CheckCurrentTasks);
		_signalBus.Subscribe<SignalRoomSpeedUpgrade>(CheckCurrentTasks);
		_signalBus.Subscribe<SignalRoomUpgradesBuyingAnimationFinished>(CheckCurrentTasks);
		LoadCurrentTasks();
	}

	private void LoadCurrentTasks()
	{
		_currentTasks = new List<TaskConfig>();
		int num = 0;
		while (_currentTasks.Count < 4)
		{
			if (_gameSave.Tasks.ClaimedTasks.Contains(num))
			{
				num++;
				continue;
			}
			TaskConfig taskConfig = _taskDispenser.Get(num);
			if (taskConfig == null)
			{
				break;
			}
			_currentTasks.Add(taskConfig);
			num++;
		}
		CheckCurrentTasks();
	}

	private void CheckCurrentTasks()
	{
		if (_currentTasks == null)
		{
			return;
		}
		foreach (TaskConfig currentTask in _currentTasks)
		{
			if (IsTaskCompleted(currentTask) && !_currentTaskCompleted)
			{
				_currentTaskCompleted = true;
				_signalBus.Fire(new SignalTavernTaskCompleted(_taskDispenser.GetNumber(currentTask)));
			}
			if (IsTaskProgressChanged(currentTask))
			{
				UpdateTaskProgressChanged(currentTask);
				_signalBus.Fire(new SignalTavernTaskProgressChange(_taskDispenser.GetNumber(currentTask)));
			}
		}
	}

	public bool AreThereTasksCurrently()
	{
		if (_currentTasks != null)
		{
			return _currentTasks.Count > 0;
		}
		return false;
	}

	public bool AreAnyTaskCompleted()
	{
		if (_currentTasks == null)
		{
			return false;
		}
		foreach (TaskConfig currentTask in _currentTasks)
		{
			if (IsTaskCompleted(currentTask))
			{
				return true;
			}
		}
		return false;
	}

	public List<TaskConfig> GetCurrentTasks()
	{
		return _currentTasks;
	}

	public void ClaimTask(TaskConfig task)
	{
		if (IsTaskCompleted(task))
		{
			_metaGameHelper.AddCoins(task.RewardCoins);
			_metaGameHelper.AddGems(task.RewardGems);
			_gameSave.Tasks.ClaimedTasks.Add(_taskDispenser.GetNumber(task));
			_gameSave.Tasks.ClaimedTasks = _gameSave.Tasks.ClaimedTasks;
			_currentTaskCompleted = false;
			LoadCurrentTasks();
			_signalBus.Fire(new SignalTavernTaskClaimed(_taskDispenser.GetNumber(task), task.RewardCoins, task.RewardGems));
		}
	}

	public bool IsTaskCompleted(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return false;
		}
		switch (task.Param)
		{
		case "buy":
			return IsTaskBuyRoomCompleted(task);
		case "speed":
			return IsTaskDecreaseRoomUseTimeCompleted(task);
		case "place":
			return IsTaskIncreaseRoomPlacesCompleted(task);
		case "queue":
			return IsTaskIncreaseRoomQueuePlacesCompleted(task);
		case "price":
			if (task.Room.Contains("axe_throwing_room"))
			{
				return IsTaskIncreaseAxeThrowingRoomUsePriceCompleted(task);
			}
			return IsTaskIncreaseRoomUsePriceCompleted(task);
		case "item":
			return IsTaskUpgradeRoomItemCompleted(task);
		default:
			throw new NotImplementedException();
		}
	}

	public string GetFormattedTaskTitle(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return _localizationManager.GetText("task_no_tasks");
		}
		return string.Format(_localizationManager.GetText("task_number"), _taskDispenser.GetNumber(task) + 1);
	}

	public string GetFormattedTaskDesc(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return _localizationManager.GetText("task_no_tasks");
		}
		string id = "task_" + task.Room + "_" + task.Param;
		string text = _localizationManager.GetText(id);
		TavernConfig tavernConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber);
		string rawString = text;
		switch (task.Param)
		{
		case "speed":
			rawString = string.Format(text, GetRoomUseTime(task.Room, task.ItemValue));
			break;
		case "place":
			rawString = string.Format(text, task.ItemValue);
			break;
		case "queue":
			rawString = string.Format(text, task.ItemValue);
			break;
		case "price":
			rawString = ((!task.Room.Contains("axe_throwing_room")) ? string.Format(text, task.ItemValue) : string.Format(text, GetAxeThrowingRoomProfit(task.Room switch
			{
				"axe_throwing_room" => 1, 
				"axe_throwing_room_2" => 2, 
				"axe_throwing_room_3" => 3, 
				"axe_throwing_room_4" => 4, 
				_ => throw new ArgumentOutOfRangeException(), 
			}, task.ItemValue).Format()));
			break;
		case "item":
			switch (task.Room)
			{
			case "dining_room":
			{
				DiningRoomConfig diningRoom = tavernConfig.DiningRoom;
				string text7 = _localizationManager.GetText(diningRoom.Foods[task.ItemIndex].Id);
				rawString = string.Format(text, text7, task.ItemValue);
				break;
			}
			case "bar":
			{
				BarRoomConfig barRoom = tavernConfig.BarRoom;
				string text6 = _localizationManager.GetText(barRoom.Drinks[task.ItemIndex].Id);
				rawString = string.Format(text, text6, task.ItemValue);
				break;
			}
			case "bed_room":
			{
				BedroomConfig bedroom = tavernConfig.Bedroom;
				string text5 = _localizationManager.GetText(bedroom.Furnitures[task.ItemIndex].Id);
				rawString = string.Format(text, text5, task.ItemValue);
				break;
			}
			case "bed_room_2":
			{
				BedroomConfig bedroom_ = tavernConfig.Bedroom_2;
				string text4 = _localizationManager.GetText(bedroom_.Furnitures[task.ItemIndex].Id);
				rawString = string.Format(text, text4, task.ItemValue);
				break;
			}
			case "doctor_room":
			{
				DoctorRoomConfig doctorRoom = tavernConfig.DoctorRoom;
				string text3 = _localizationManager.GetText(doctorRoom.Mixtures[task.ItemIndex].Id);
				rawString = string.Format(text, text3, task.ItemValue);
				break;
			}
			case "wizard_room":
			{
				DoctorRoomConfig wizardRoom = tavernConfig.WizardRoom;
				string text2 = _localizationManager.GetText(wizardRoom.Mixtures[task.ItemIndex].Id);
				rawString = string.Format(text, text2, task.ItemValue);
				break;
			}
			default:
				throw new NotImplementedException();
			}
			break;
		default:
			throw new NotImplementedException();
		case "buy":
			break;
		}
		return ParseTaskDescriptionTags(rawString);
	}

	public string GetFormattedTaskProgress(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return string.Empty;
		}
		switch (task.Param)
		{
		case "buy":
			return $"{GetTaskBuyRoomProgress(task)}/{task.ItemValue}";
		case "speed":
			return $"{GetTaskDecreaseRoomUseTimeProgress(task)}/{GetRoomUseTime(task.Room, task.ItemValue)}";
		case "place":
			return $"{GetTaskIncreaseRoomPlacesProgress(task)}/{task.ItemValue}";
		case "queue":
			return $"{GetTaskIncreaseRoomQueuePlacesProgress(task)}/{task.ItemValue}";
		case "price":
		{
			if (task.Room.Contains("axe_throwing_room"))
			{
				int number = task.Room switch
				{
					"axe_throwing_room" => 1, 
					"axe_throwing_room_2" => 2, 
					"axe_throwing_room_3" => 3, 
					"axe_throwing_room_4" => 4, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
				return GetTaskIncreaseAxeThrowingRoomUsePriceProgress(task).Format() + "/" + GetAxeThrowingRoomProfit(number, task.ItemValue).Format();
			}
			BigInteger number2 = task.ItemValue;
			return GetTaskIncreaseRoomUsePriceProgress(task).Format() + "/" + number2.Format();
		}
		case "item":
			return $"{GetTaskUpgradeRoomItemProgress(task)}/{task.ItemValue}";
		default:
			throw new NotImplementedException();
		}
	}

	private string ParseTaskDescriptionTags(string rawString)
	{
		return rawString.Replace("<cb>", "<color=#FF2400><b>").Replace("<ce>", "</color></b>");
	}

	public float GetNormalizedTaskProgress(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return 0f;
		}
		switch (task.Param)
		{
		case "buy":
			return (float)GetTaskBuyRoomProgress(task) / (float)task.ItemValue;
		case "speed":
			return GetRoomUseTime(task.Room, task.ItemValue) / GetTaskDecreaseRoomUseTimeProgress(task);
		case "place":
			return (float)GetTaskIncreaseRoomPlacesProgress(task) / (float)task.ItemValue;
		case "queue":
			return (float)GetTaskIncreaseRoomQueuePlacesProgress(task) / (float)task.ItemValue;
		case "price":
			if (task.Room.Contains("axe_throwing_room"))
			{
				int number = task.Room switch
				{
					"axe_throwing_room" => 1, 
					"axe_throwing_room_2" => 2, 
					"axe_throwing_room_3" => 3, 
					"axe_throwing_room_4" => 4, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
				return (float)GetTaskIncreaseAxeThrowingRoomUsePriceProgress(task).Divide(GetAxeThrowingRoomProfit(number, task.ItemValue));
			}
			return (float)GetTaskIncreaseRoomUsePriceProgress(task).Divide(task.ItemValue);
		case "item":
			return (float)GetTaskUpgradeRoomItemProgress(task) / (float)task.ItemValue;
		default:
			throw new NotImplementedException();
		}
	}

	public UnityEngine.Vector3 GetTaskCameraFocus(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return default;
		}
		return GetRoomObjectByTargetRoom(task.Room).CameraPosition;
	}

	public ICameraFocusable GetTaskCameraFocusObject(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return null;
		}
		return GetRoomObjectByTargetRoom(task.Room);
	}

	private T GetLastTaskProgressValue<T>(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return default;
		}
		if (_lastTaskValues.ContainsKey(task))
		{
			return (T)_lastTaskValues[task];
		}
		return default;
	}

	private void SetLastTaskProgressValue<T>(TaskConfig task, T value)
	{
		if (_currentTasks != null && _currentTasks.Contains(task))
		{
			if (_lastTaskValues.ContainsKey(task))
			{
				_lastTaskValues[task] = value;
			}
			else
			{
				_lastTaskValues.Add(task, value);
			}
		}
	}

	private bool IsTaskProgressChanged(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return false;
		}
		switch (task.Param)
		{
		case "buy":
			return GetTaskBuyRoomProgress(task) > GetLastTaskProgressValue<int>(task);
		case "speed":
			return GetTaskDecreaseRoomUseTimeProgress(task) > GetLastTaskProgressValue<float>(task);
		case "place":
			return GetTaskIncreaseRoomPlacesProgress(task) > GetLastTaskProgressValue<int>(task);
		case "queue":
			return GetTaskIncreaseRoomQueuePlacesProgress(task) > GetLastTaskProgressValue<int>(task);
		case "price":
			if (task.Room.Contains("axe_throwing_room"))
			{
				return GetTaskIncreaseAxeThrowingRoomUsePriceProgress(task) > GetLastTaskProgressValue<BigInteger>(task);
			}
			return GetTaskIncreaseRoomUsePriceProgress(task) > GetLastTaskProgressValue<BigInteger>(task);
		case "item":
			return GetTaskUpgradeRoomItemProgress(task) > GetLastTaskProgressValue<int>(task);
		default:
			throw new NotImplementedException();
		}
	}

	private void UpdateTaskProgressChanged(TaskConfig task)
	{
		if (_currentTasks == null || !_currentTasks.Contains(task))
		{
			return;
		}
		switch (task.Param)
		{
		case "buy":
			SetLastTaskProgressValue(task, GetTaskBuyRoomProgress(task));
			break;
		case "speed":
			SetLastTaskProgressValue(task, GetTaskDecreaseRoomUseTimeProgress(task));
			break;
		case "place":
			SetLastTaskProgressValue(task, GetTaskIncreaseRoomPlacesProgress(task));
			break;
		case "queue":
			SetLastTaskProgressValue(task, GetTaskIncreaseRoomQueuePlacesProgress(task));
			break;
		case "price":
			if (task.Room.Contains("axe_throwing_room"))
			{
				SetLastTaskProgressValue(task, GetTaskIncreaseAxeThrowingRoomUsePriceProgress(task));
			}
			else
			{
				SetLastTaskProgressValue(task, GetTaskIncreaseRoomUsePriceProgress(task));
			}
			break;
		case "item":
			SetLastTaskProgressValue(task, GetTaskUpgradeRoomItemProgress(task));
			break;
		default:
			throw new NotImplementedException();
		}
	}

	private bool IsTaskBuyRoomCompleted(TaskConfig task)
	{
		return GetTaskBuyRoomProgress(task) >= 1;
	}

	private bool IsTaskDecreaseRoomUseTimeCompleted(TaskConfig task)
	{
		return GetTaskDecreaseRoomUseTimeProgress(task) <= GetRoomUseTime(task.Room, task.ItemValue);
	}

	private bool IsTaskIncreaseRoomPlacesCompleted(TaskConfig task)
	{
		return GetTaskIncreaseRoomPlacesProgress(task) >= task.ItemValue;
	}

	private bool IsTaskIncreaseRoomQueuePlacesCompleted(TaskConfig task)
	{
		return GetTaskIncreaseRoomQueuePlacesProgress(task) >= task.ItemValue;
	}

	private bool IsTaskIncreaseRoomUsePriceCompleted(TaskConfig task)
	{
		return GetTaskIncreaseRoomUsePriceProgress(task) >= task.ItemValue;
	}

	private bool IsTaskUpgradeRoomItemCompleted(TaskConfig task)
	{
		return GetTaskUpgradeRoomItemProgress(task) >= task.ItemValue;
	}

	private bool IsTaskIncreaseAxeThrowingRoomUsePriceCompleted(TaskConfig task)
	{
		int number = task.Room switch
		{
			"axe_throwing_room" => 1, 
			"axe_throwing_room_2" => 2, 
			"axe_throwing_room_3" => 3, 
			"axe_throwing_room_4" => 4, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		return GetTaskIncreaseAxeThrowingRoomUsePriceProgress(task) >= GetAxeThrowingRoomProfit(number, task.ItemValue);
	}

	private int GetTaskBuyRoomProgress(TaskConfig task)
	{
		if (!GetRoomObjectByTargetRoom(task.Room).IsRoomBlocked)
		{
			return 1;
		}
		return 0;
	}

	private float GetTaskDecreaseRoomUseTimeProgress(TaskConfig task)
	{
		BaseRoomObject roomObjectByTargetRoom = GetRoomObjectByTargetRoom(task.Room);
		TavernConfig tavernConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber);
		if (!(roomObjectByTargetRoom is DiningRoomObject diningRoomObject))
		{
			if (!(roomObjectByTargetRoom is BarRoomObject barRoomObject))
			{
				int[] speedUpgrades;
				if (!(roomObjectByTargetRoom is AxeThrowingRoomObject axeThrowingRoomObject))
				{
					string room;
					if (!(roomObjectByTargetRoom is BedRoomObject bedRoomObject))
					{
						if (!(roomObjectByTargetRoom is QuestRoomObject questRoomObject))
						{
							if (roomObjectByTargetRoom is DoctorRoomObject doctorRoomObject)
							{
								room = task.Room;
								DoctorRoomConfig doctorRoomConfig;
								if (!(room == "doctor_room"))
								{
									if (!(room == "wizard_room"))
									{
										throw new ArgumentOutOfRangeException();
									}
									doctorRoomConfig = tavernConfig.WizardRoom;
								}
								else
								{
									doctorRoomConfig = tavernConfig.DoctorRoom;
								}
								DoctorRoomConfig doctorRoomConfig2 = doctorRoomConfig;
								float num = float.MaxValue;
								speedUpgrades = doctorRoomObject.GetSpeedUpgrades();
								foreach (int num2 in speedUpgrades)
								{
									if (num2 > 0 && num >= doctorRoomConfig2.Speeds[num2 - 1].Sec)
									{
										num = doctorRoomConfig2.Speeds[num2 - 1].Sec;
									}
								}
								return num;
							}
							throw new NotImplementedException();
						}
						float num3 = float.MaxValue;
						speedUpgrades = questRoomObject.GetSpeedUpgrades();
						foreach (int num4 in speedUpgrades)
						{
							if (num4 > 0 && num3 >= tavernConfig.QuestRoom.Speeds[num4 - 1].Sec)
							{
								num3 = tavernConfig.QuestRoom.Speeds[num4 - 1].Sec;
							}
						}
						return num3;
					}
					room = task.Room;
					BedroomConfig bedroomConfig;
					if (!(room == "bed_room"))
					{
						if (!(room == "bed_room_2"))
						{
							throw new ArgumentOutOfRangeException();
						}
						bedroomConfig = tavernConfig.Bedroom_2;
					}
					else
					{
						bedroomConfig = tavernConfig.Bedroom;
					}
					return bedroomConfig.Speeds[bedRoomObject.GetSpeedUpgrade() - 1].Sec;
				}
				AxeThrowingRoomConfig axeThrowingRoomConfig = task.Room switch
				{
					"axe_throwing_room" => tavernConfig.AxeThrowingRoom, 
					"axe_throwing_room_2" => tavernConfig.AxeThrowingRoom_2, 
					"axe_throwing_room_3" => tavernConfig.AxeThrowingRoom_3, 
					"axe_throwing_room_4" => tavernConfig.AxeThrowingRoom_4, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
				float num5 = float.MaxValue;
				speedUpgrades = axeThrowingRoomObject.GetSpeedUpgrades();
				foreach (int num6 in speedUpgrades)
				{
					if (num6 > 0 && num5 >= axeThrowingRoomConfig.Speeds[num6 - 1].Sec)
					{
						num5 = axeThrowingRoomConfig.Speeds[num6 - 1].Sec;
					}
				}
				return num5;
			}
			return tavernConfig.BarRoom.Speeds[barRoomObject.GetSpeedUpgrade() - 1].Sec;
		}
		return tavernConfig.DiningRoom.Speeds[diningRoomObject.GetSpeedUpgrade() - 1].Sec;
	}

	private int GetTaskIncreaseRoomPlacesProgress(TaskConfig task)
	{
		BaseRoomObject roomObjectByTargetRoom = GetRoomObjectByTargetRoom(task.Room);
		if (task.Room == "quest_room")
		{
			return roomObjectByTargetRoom.MaxCustomerPlaces / 2;
		}
		return roomObjectByTargetRoom.MaxCustomerPlaces;
	}

	private int GetTaskIncreaseRoomQueuePlacesProgress(TaskConfig task)
	{
		return GetRoomObjectByTargetRoom(task.Room).MaxCustomerQueuePlaces;
	}

	private BigInteger GetTaskIncreaseAxeThrowingRoomUsePriceProgress(TaskConfig task)
	{
		AxeThrowingRoomObject axeThrowingRoomObject = (AxeThrowingRoomObject)GetRoomObjectByTargetRoom(task.Room);
		return GetAxeThrowingRoomProfit(task.Room switch
		{
			"axe_throwing_room" => 1, 
			"axe_throwing_room_2" => 2, 
			"axe_throwing_room_3" => 3, 
			"axe_throwing_room_4" => 4, 
			_ => throw new ArgumentOutOfRangeException(), 
		}, axeThrowingRoomObject.GetPriceUpgrade());
	}

	private int GetTaskUpgradeRoomItemProgress(TaskConfig task)
	{
		BaseRoomObject roomObjectByTargetRoom = GetRoomObjectByTargetRoom(task.Room);
		if (!(roomObjectByTargetRoom is DiningRoomObject diningRoomObject))
		{
			if (!(roomObjectByTargetRoom is BarRoomObject barRoomObject))
			{
				if (!(roomObjectByTargetRoom is BedRoomObject bedRoomObject))
				{
					if (roomObjectByTargetRoom is DoctorRoomObject doctorRoomObject)
					{
						return doctorRoomObject.GetMixtureUpgrades()[task.ItemIndex];
					}
					throw new NotImplementedException();
				}
				return bedRoomObject.GetFurnitureUpgrades()[task.ItemIndex];
			}
			return barRoomObject.GetDrinkUpgrades()[task.ItemIndex];
		}
		return diningRoomObject.GetFoodUpgrades()[task.ItemIndex];
	}

	private BigInteger GetTaskIncreaseRoomUsePriceProgress(TaskConfig task)
	{
		return GetRoomObjectByTargetRoom(task.Room).GetProfitSum();
	}

	private BaseRoomObject GetRoomObjectByTargetRoom(string targetRoom)
	{
		return targetRoom switch
		{
			"dining_room" => _roomsHolder.GetFirstOrDefaultRoom<DiningRoomObject>(), 
			"bar" => _roomsHolder.GetFirstOrDefaultRoom<BarRoomObject>(), 
			"axe_throwing_room" => _roomsHolder.GetRoom("axe_throwing_room"), 
			"axe_throwing_room_2" => _roomsHolder.GetRoom("axe_throwing_room_2"), 
			"axe_throwing_room_3" => _roomsHolder.GetRoom("axe_throwing_room_3"), 
			"axe_throwing_room_4" => _roomsHolder.GetRoom("axe_throwing_room_4"), 
			"bed_room" => _roomsHolder.GetRoom("bed_room"), 
			"bed_room_2" => _roomsHolder.GetRoom("bed_room_2"), 
			"quest_room" => _roomsHolder.GetFirstOrDefaultRoom<QuestRoomObject>(), 
			"doctor_room" => _roomsHolder.GetRoom("doctor_room"), 
			"wizard_room" => _roomsHolder.GetRoom("wizard_room"), 
			_ => throw new NotImplementedException(), 
		};
	}

	private float GetRoomUseTime(string targetRoom, int speedUpgrade)
	{
		TavernConfig tavernConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber);
		return targetRoom switch
		{
			"dining_room" => tavernConfig.DiningRoom.Speeds.First((DiningRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"bar" => tavernConfig.BarRoom.Speeds.First((BarRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"axe_throwing_room" => tavernConfig.AxeThrowingRoom.Speeds.First((AxeThrowingRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"axe_throwing_room_2" => tavernConfig.AxeThrowingRoom_2.Speeds.First((AxeThrowingRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"axe_throwing_room_3" => tavernConfig.AxeThrowingRoom_3.Speeds.First((AxeThrowingRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"axe_throwing_room_4" => tavernConfig.AxeThrowingRoom_4.Speeds.First((AxeThrowingRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"bed_room" => tavernConfig.Bedroom.Speeds.First((BedroomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"bed_room_2" => tavernConfig.Bedroom_2.Speeds.First((BedroomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"quest_room" => tavernConfig.QuestRoom.Speeds.First((QuestRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"doctor_room" => tavernConfig.DoctorRoom.Speeds.First((DoctorRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			"wizard_room" => tavernConfig.WizardRoom.Speeds.First((DoctorRoomConfig.Speed x) => x.Level == speedUpgrade).Sec, 
			_ => throw new NotImplementedException(), 
		};
	}

	private BigInteger GetAxeThrowingRoomProfit(int number, int upgrade)
	{
		TavernConfig tavernConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber);
		return (number switch
		{
			1 => tavernConfig.AxeThrowingRoom, 
			2 => tavernConfig.AxeThrowingRoom_2, 
			3 => tavernConfig.AxeThrowingRoom_3, 
			4 => tavernConfig.AxeThrowingRoom_4, 
			_ => throw new ArgumentOutOfRangeException(), 
		}).Prices.First((AxeThrowingRoomConfig.Price x) => x.Level == upgrade).Profit;
	}
}
