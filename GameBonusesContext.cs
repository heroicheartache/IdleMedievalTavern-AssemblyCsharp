using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class GameBonusesContext : IContext
{
	private Dictionary<GameBonusType, DateTime> _currentBonuses;

	private string CurrentBonusesKey => "game_save_current_bonuses";

	public Dictionary<GameBonusType, DateTime> CurrentBonuses
	{
		get
		{
			return _currentBonuses;
		}
		set
		{
			_currentBonuses = value;
			PlayerPrefs.SetString(CurrentBonusesKey, JsonConvert.SerializeObject(_currentBonuses));
			PlayerPrefs.Save();
		}
	}

	public GameBonusesContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(CurrentBonusesKey))
		{
			_currentBonuses = JsonConvert.DeserializeObject<Dictionary<GameBonusType, DateTime>>(PlayerPrefs.GetString(CurrentBonusesKey));
		}
	}

	public void SetDefaults()
	{
		_currentBonuses = new Dictionary<GameBonusType, DateTime>();
	}

	public void ClearAll()
	{
		CurrentBonuses = new Dictionary<GameBonusType, DateTime>();
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(CurrentBonuses);
	}

	public void Restore(string stringBackup)
	{
		CurrentBonuses = JsonConvert.DeserializeObject<Dictionary<GameBonusType, DateTime>>(stringBackup);
	}
}
