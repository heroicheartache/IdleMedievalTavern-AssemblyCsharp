using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class GameBonusService : ITickable
{
	private readonly SignalBus _signalBus;

	private readonly GameSave _gameSave;

	private Dictionary<GameBonusType, float> _cooldowns = new Dictionary<GameBonusType, float>();

	private Dictionary<GameBonusType, float> _timeLimits = new Dictionary<GameBonusType, float>();

	public GameBonusService(SignalBus signalBus, GameSave gameSave)
	{
		_signalBus = signalBus;
		_gameSave = gameSave;
		AddCooldown(GameBonusType.CustomerBonus, GetBonusCooldown(GameBonusType.CustomerBonus));
		AddCooldown(GameBonusType.EnergyBonus, GetBonusCooldown(GameBonusType.EnergyBonus));
		AddCooldown(GameBonusType.GoldBonus, GetBonusCooldown(GameBonusType.GoldBonus));
		AddCooldown(GameBonusType.Caravan01, GetBonusCooldown(GameBonusType.Caravan01));
		AddCooldown(GameBonusType.Caravan02, GetBonusCooldown(GameBonusType.Caravan02));
		_signalBus.Fire(new SignalGameBonusCooldownChanged());
	}

	public float GetActiveBonusRemainingTime(GameBonusType type)
	{
		Dictionary<GameBonusType, DateTime> currentBonuses = _gameSave.GameBonuses.CurrentBonuses;
		if (!currentBonuses.ContainsKey(type))
		{
			return 0f;
		}
		return (float)(currentBonuses[type].AddSeconds(GetBonusDuration(type)) - DateTime.UtcNow).TotalSeconds;
	}

	public bool IsActive(GameBonusType type)
	{
		return GetActiveBonusRemainingTime(type) > 0f;
	}

	public bool IsCooldown(GameBonusType type)
	{
		return _cooldowns.ContainsKey(type);
	}

	public void Activate(GameBonusType type)
	{
		Dictionary<GameBonusType, DateTime> currentBonuses = _gameSave.GameBonuses.CurrentBonuses;
		if (!currentBonuses.ContainsKey(type))
		{
			currentBonuses.Add(type, DateTime.UtcNow);
		}
		currentBonuses[type] = DateTime.UtcNow;
		_gameSave.GameBonuses.CurrentBonuses = currentBonuses;
		_signalBus.Fire(new SignalGameBonusActiveChanged());
		AddCooldown(type);
	}

	public void AddCooldown(GameBonusType type)
	{
		AddCooldown(type, GetBonusCooldown(type));
	}

	private void AddCooldown(GameBonusType type, float cooldown)
	{
		if (_timeLimits.ContainsKey(type))
		{
			_timeLimits.Remove(type);
		}
		if (_cooldowns.ContainsKey(type))
		{
			_cooldowns[type] = cooldown;
		}
		else
		{
			_cooldowns.Add(type, cooldown);
		}
		_signalBus.Fire(new SignalGameBonusCooldownChanged());
	}

	public float GetTimeLimit(GameBonusType type)
	{
		if (!_timeLimits.ContainsKey(type))
		{
			return 0f;
		}
		return _timeLimits[type];
	}

	public void Tick()
	{
		if (_gameSave.SimpleValues.TavernNumber != 1 || _gameSave.Tutorial.TutorialStage >= 6)
		{
			CheckActiveBonuses();
			CheckTimeLimits();
			CheckCooldowns();
		}
	}

	private void CheckActiveBonuses()
	{
		bool flag = false;
		Dictionary<GameBonusType, DateTime> currentBonuses = _gameSave.GameBonuses.CurrentBonuses;
		foreach (GameBonusType item in currentBonuses.Keys.ToList())
		{
			if (!IsActive(item))
			{
				currentBonuses.Remove(item);
				flag = true;
			}
		}
		if (flag)
		{
			_gameSave.GameBonuses.CurrentBonuses = currentBonuses;
			_signalBus.Fire(new SignalGameBonusActiveChanged());
		}
	}

	private void CheckTimeLimits()
	{
		int num = 0;
		GameBonusType[] array = (GameBonusType[])Enum.GetValues(typeof(GameBonusType));
		foreach (GameBonusType gameBonusType in array)
		{
			if (IsCooldown(gameBonusType))
			{
				continue;
			}
			if (_timeLimits.ContainsKey(gameBonusType))
			{
				_timeLimits[gameBonusType] -= Time.deltaTime;
				if (_timeLimits[gameBonusType] <= 0f)
				{
					_timeLimits.Remove(gameBonusType);
					AddCooldown(gameBonusType, GetBonusCooldown(gameBonusType));
					_signalBus.Fire(new SignalGameBonusCooldownChanged());
				}
			}
			else
			{
				_timeLimits.Add(gameBonusType, GetBonusTimeLimit(gameBonusType));
			}
			num++;
		}
		if (num > 0)
		{
			_signalBus.Fire(new SignalGameBonusTimeLimitChanged());
		}
	}

	private void CheckCooldowns()
	{
		List<GameBonusType> list = _cooldowns.Keys.ToList();
		foreach (GameBonusType item in list)
		{
			_cooldowns[item] -= Time.deltaTime;
			if (_cooldowns[item] <= 0f)
			{
				_cooldowns.Remove(item);
			}
		}
		if (list.Count > 0)
		{
			_signalBus.Fire(new SignalGameBonusCooldownChanged());
		}
	}

	private float GetBonusTimeLimit(GameBonusType type)
	{
		return type switch
		{
			GameBonusType.CustomerBonus => 120f, 
			GameBonusType.EnergyBonus => 120f, 
			GameBonusType.GoldBonus => 120f, 
			GameBonusType.Caravan01 => 120f, 
			GameBonusType.Caravan02 => 120f, 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
	}

	private float GetBonusCooldown(GameBonusType type)
	{
		return type switch
		{
			GameBonusType.CustomerBonus => UnityEngine.Random.Range(30f, 72f), 
			GameBonusType.EnergyBonus => UnityEngine.Random.Range(30f, 72f), 
			GameBonusType.GoldBonus => UnityEngine.Random.Range(30f, 72f), 
			GameBonusType.Caravan01 => UnityEngine.Random.Range(60f, 120f), 
			GameBonusType.Caravan02 => UnityEngine.Random.Range(120f, 180f), 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
	}

	private float GetBonusDuration(GameBonusType type)
	{
		return type switch
		{
			GameBonusType.CustomerBonus => 0f, 
			GameBonusType.EnergyBonus => 0f, 
			GameBonusType.GoldBonus => 1800f, 
			GameBonusType.Caravan01 => 0f, 
			GameBonusType.Caravan02 => 0f, 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
	}
}
