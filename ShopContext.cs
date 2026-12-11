using System;
using System.Globalization;
using Newtonsoft.Json;
using UnityEngine;

public class ShopContext : IContext
{
	private DateTime _lastReloadTimeFreeGemButton;

	private bool _timePanelIsOpened;

	private string LastReloadTimeFreeGemButtonKey => "game_save_lastReloadTimeFreeGemButton";

	private string TimePanelIsOpenedKey => "game_save_timePanelIsOpened";

	public DateTime LastReloadTimeFreeGemButton
	{
		get
		{
			return _lastReloadTimeFreeGemButton;
		}
		set
		{
			_lastReloadTimeFreeGemButton = value;
			PlayerPrefs.SetString(LastReloadTimeFreeGemButtonKey, _lastReloadTimeFreeGemButton.ToString(CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}
	}

	public bool TimePanelIsOpened
	{
		get
		{
			return _timePanelIsOpened;
		}
		set
		{
			_timePanelIsOpened = value;
			PlayerPrefs.SetInt(TimePanelIsOpenedKey, _timePanelIsOpened ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public ShopContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(LastReloadTimeFreeGemButtonKey))
		{
			_lastReloadTimeFreeGemButton = DateTime.Parse(PlayerPrefs.GetString(LastReloadTimeFreeGemButtonKey), CultureInfo.InvariantCulture);
		}
		if (PlayerPrefs.HasKey(TimePanelIsOpenedKey))
		{
			_timePanelIsOpened = PlayerPrefs.GetInt(TimePanelIsOpenedKey) == 1;
		}
	}

	private void SetDefaults()
	{
		_timePanelIsOpened = true;
		_lastReloadTimeFreeGemButton = DateTime.Now;
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			lastReloadTimeFreeGemButton = _lastReloadTimeFreeGemButton,
			timePanelIsOpened = _timePanelIsOpened
		});
	}

	public void ClearAll()
	{
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			lastReloadTimeFreeGemButton = default(DateTime),
			timePanelIsOpened = false
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		LastReloadTimeFreeGemButton = anon.lastReloadTimeFreeGemButton;
		TimePanelIsOpened = anon.timePanelIsOpened;
	}
}
