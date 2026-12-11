using System;
using Newtonsoft.Json;
using UnityEngine;

public class SimpleValuesContext : IContext
{
	private string SaveVersionKey => "game_save_save_version";

	private string CheatsEnableKey => "game_save_cheats_enable";

	private string TavernNumberKey => "game_save_tavern_number";

	private string MaxTavernNumberKey => "game_save_max_tavern_number";

	private string MaxTavernNumberEventKey => "game_save_max_tavern_number_event";

	private string EnergyRestorePauseTimeKey => "game_save_energy_restore_pause_time";

	private string GameplayTimeKey => "game_save_gameplay_time";

	private string LastTrackedMinuteKey => "game_save_last_tracked_minute";

	private string RefreshFreeTradesAdsKey => "game_save_refresh_free_trades_ads";

	public string SaveVersion
	{
		get
		{
			return GetCustomValue(SaveVersionKey, "0.0.1");
		}
		set
		{
			SetCustomValue(SaveVersionKey, value);
		}
	}

	public bool CheatsEnabled
	{
		get
		{
			return GetCustomValue(CheatsEnableKey, defaultValue: false);
		}
		set
		{
			SetCustomValue(CheatsEnableKey, value);
		}
	}

	public int TavernNumber
	{
		get
		{
			return GetCustomValue(TavernNumberKey, 1);
		}
		set
		{
			SetCustomValue(TavernNumberKey, value);
		}
	}

	public int MaxTavernNumber
	{
		get
		{
			return GetCustomValue(MaxTavernNumberKey, 1);
		}
		set
		{
			SetCustomValue(MaxTavernNumberKey, value);
		}
	}

	public int MaxTavernNumberEvent
	{
		get
		{
			return GetCustomValue(MaxTavernNumberEventKey, 0);
		}
		set
		{
			SetCustomValue(MaxTavernNumberEventKey, value);
		}
	}

	public float GameplayTime
	{
		get
		{
			return GetCustomValue(GameplayTimeKey, 0f);
		}
		set
		{
			SetCustomValue(GameplayTimeKey, value);
		}
	}

	public int LastTrackedMinute
	{
		get
		{
			return GetCustomValue(LastTrackedMinuteKey, 0);
		}
		set
		{
			SetCustomValue(LastTrackedMinuteKey, value);
		}
	}

	public DateTime RefreshFreeTradesAds
	{
		get
		{
			return GetCustomValue(RefreshFreeTradesAdsKey, DateTime.MinValue);
		}
		set
		{
			SetCustomValue(RefreshFreeTradesAdsKey, value);
		}
	}

	private string IsNewTavernKey(int tavernNumber)
	{
		return string.Format("{0}_is_new_tavern_{1}", "game_save", tavernNumber);
	}

	private string FocusLostTimeKey(int tavernNumber)
	{
		return string.Format("{0}_focus_lost_time_{1}", "game_save", tavernNumber);
	}

	private string PurchaseStateKey(PurchaseManager.RealGoods goods)
	{
		return goods switch
		{
			PurchaseManager.RealGoods.ManagerCaretaker => "manager01", 
			PurchaseManager.RealGoods.ManagerSecretary => "manager02", 
			PurchaseManager.RealGoods.ManagerFinancier => "manager03", 
			PurchaseManager.RealGoods.ManagerCommandor => "manager04", 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public bool GetIsNewTavern(int tavernNumber)
	{
		return GetCustomValue(IsNewTavernKey(tavernNumber), defaultValue: false);
	}

	public void SetIsNewTavern(int tavernNumber, bool value)
	{
		SetCustomValue(IsNewTavernKey(tavernNumber), value);
	}

	public bool GetEnergyRestorePauseTime(out DateTime pauseTime)
	{
		pauseTime = GetCustomValue(EnergyRestorePauseTimeKey, DateTime.MinValue);
		return HasCustomValue(EnergyRestorePauseTimeKey);
	}

	public void SetEnergyRestorePauseTime(DateTime pauseTime)
	{
		SetCustomValue(EnergyRestorePauseTimeKey, pauseTime);
	}

	public DateTime GetFocusLostTime(int tavernNumber)
	{
		return GetCustomValue(FocusLostTimeKey(tavernNumber), DateTime.UtcNow);
	}

	public void SetFocusLostTime(int tavernNumber, DateTime time)
	{
		SetCustomValue(FocusLostTimeKey(tavernNumber), time);
	}

	public bool GetPurchaseState(PurchaseManager.RealGoods goods)
	{
		return GetCustomValue(PurchaseStateKey(goods), defaultValue: false);
	}

	public void SetPurchaseState(PurchaseManager.RealGoods goods, bool value)
	{
		SetCustomValue(PurchaseStateKey(goods), value);
	}

	public bool HasCustomValue(string key)
	{
		return PlayerPrefs.HasKey("custom_value_" + key);
	}

	public T GetCustomValue<T>(string key, T defaultValue = default(T))
	{
		string key2 = "custom_value_" + key;
		if (!PlayerPrefs.HasKey(key2))
		{
			return defaultValue;
		}
		return JsonConvert.DeserializeObject<T>(PlayerPrefs.GetString(key2));
	}

	public void SetCustomValue<T>(string key, T value)
	{
		PlayerPrefs.SetString("custom_value_" + key, JsonConvert.SerializeObject(value));
		PlayerPrefs.Save();
	}

	public void UnsetCustomValue(string key)
	{
		PlayerPrefs.DeleteKey(key);
		PlayerPrefs.Save();
	}

	public void LoadFromDisk()
	{
	}

	public void ClearAll()
	{
		int maxTavernNumber = MaxTavernNumber;
		UnsetCustomValue(SaveVersionKey);
		UnsetCustomValue(CheatsEnableKey);
		UnsetCustomValue(TavernNumberKey);
		UnsetCustomValue(MaxTavernNumberKey);
		UnsetCustomValue(MaxTavernNumberEventKey);
		for (int i = 1; i <= maxTavernNumber; i++)
		{
			UnsetCustomValue(IsNewTavernKey(i));
		}
		UnsetCustomValue(EnergyRestorePauseTimeKey);
		UnsetCustomValue(GameplayTimeKey);
		UnsetCustomValue(LastTrackedMinuteKey);
		for (int j = 1; j <= maxTavernNumber; j++)
		{
			UnsetCustomValue(FocusLostTimeKey(j));
		}
		UnsetCustomValue(PurchaseStateKey(PurchaseManager.RealGoods.ManagerCaretaker));
		UnsetCustomValue(PurchaseStateKey(PurchaseManager.RealGoods.ManagerSecretary));
		UnsetCustomValue(PurchaseStateKey(PurchaseManager.RealGoods.ManagerFinancier));
		UnsetCustomValue(PurchaseStateKey(PurchaseManager.RealGoods.ManagerCommandor));
		UnsetCustomValue(RefreshFreeTradesAdsKey);
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		throw new NotImplementedException();
	}

	public void Restore(string stringBackup)
	{
		throw new NotImplementedException();
	}
}
