using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using UnityEngine;

public class MetaQuestsContext : IContext
{
	private readonly int _tavernNumber;

	private DateTime _lastNewMetaQuestsUpdateTime;

	private List<MetaQuest> _currentNewMetaQuests;

	private List<MetaQuestInProgress> _currentInProgressMetaQuests;

	private string LastNewMetaQuestsUpdateTimeKey => string.Format("{0}_meta_quests_{1}_update_time", "game_save", _tavernNumber);

	private string CurrentNewMetaQuestsKey => string.Format("{0}_curr_new_meta_{1}_quests", "game_save", _tavernNumber);

	private string CurrentInProgressMetaQuestsKey => string.Format("{0}_curr_in_progress_{1}_meta_quests", "game_save", _tavernNumber);

	public DateTime LastNewMetaQuestsUpdateTime
	{
		get
		{
			return _lastNewMetaQuestsUpdateTime;
		}
		set
		{
			_lastNewMetaQuestsUpdateTime = value;
			PlayerPrefs.SetString(LastNewMetaQuestsUpdateTimeKey, _lastNewMetaQuestsUpdateTime.ToString(CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}
	}

	public List<MetaQuest> CurrentNewMetaQuests
	{
		get
		{
			return _currentNewMetaQuests;
		}
		set
		{
			_currentNewMetaQuests = value;
			PlayerPrefs.SetString(CurrentNewMetaQuestsKey, JsonConvert.SerializeObject(_currentNewMetaQuests));
			PlayerPrefs.Save();
		}
	}

	public List<MetaQuestInProgress> CurrentInProgressMetaQuests
	{
		get
		{
			return _currentInProgressMetaQuests;
		}
		set
		{
			_currentInProgressMetaQuests = value;
			PlayerPrefs.SetString(CurrentInProgressMetaQuestsKey, JsonConvert.SerializeObject(_currentInProgressMetaQuests));
			PlayerPrefs.Save();
		}
	}

	public MetaQuestsContext(int tavernNumber)
	{
		_tavernNumber = tavernNumber;
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(LastNewMetaQuestsUpdateTimeKey))
		{
			_lastNewMetaQuestsUpdateTime = DateTime.Parse(PlayerPrefs.GetString(LastNewMetaQuestsUpdateTimeKey), CultureInfo.InvariantCulture);
		}
		if (PlayerPrefs.HasKey(CurrentNewMetaQuestsKey))
		{
			_currentNewMetaQuests = JsonConvert.DeserializeObject<List<MetaQuest>>(PlayerPrefs.GetString(CurrentNewMetaQuestsKey));
		}
		if (PlayerPrefs.HasKey(CurrentInProgressMetaQuestsKey))
		{
			_currentInProgressMetaQuests = JsonConvert.DeserializeObject<List<MetaQuestInProgress>>(PlayerPrefs.GetString(CurrentInProgressMetaQuestsKey));
		}
	}

	public List<MetaQuestInProgress> GetOtherTavernCurrentInProgressMetaQuests(int tavernNumber)
	{
		return JsonConvert.DeserializeObject<List<MetaQuestInProgress>>(PlayerPrefs.GetString(string.Format("{0}_curr_in_progress_{1}_meta_quests", "game_save", tavernNumber)));
	}

	public void SetDefaults()
	{
		_lastNewMetaQuestsUpdateTime = default;
		_currentNewMetaQuests = new List<MetaQuest>();
		_currentInProgressMetaQuests = new List<MetaQuestInProgress>();
	}

	public void ClearAll()
	{
		LastNewMetaQuestsUpdateTime = default;
		CurrentNewMetaQuests = new List<MetaQuest>();
		CurrentInProgressMetaQuests = new List<MetaQuestInProgress>();
	}

	public void ClearTavern(int tavernNumber)
	{
		string key = string.Format("{0}_meta_quests_{1}_update_time", "game_save", tavernNumber);
		string key2 = string.Format("{0}_curr_new_meta_{1}_quests", "game_save", tavernNumber);
		string key3 = string.Format("{0}_curr_in_progress_{1}_meta_quests", "game_save", tavernNumber);
		PlayerPrefs.DeleteKey(key);
		PlayerPrefs.DeleteKey(key2);
		PlayerPrefs.DeleteKey(key3);
		PlayerPrefs.Save();
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			lastNewMetaQuestsUpdateTime = LastNewMetaQuestsUpdateTime,
			currNewMetaQuests = CurrentNewMetaQuests,
			currInProgressMetaQuests = CurrentInProgressMetaQuests
		});
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			lastNewMetaQuestsUpdateTime = default(DateTime),
			currNewMetaQuests = new List<MetaQuest>(),
			currInProgressMetaQuests = new List<MetaQuestInProgress>()
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		LastNewMetaQuestsUpdateTime = anon.lastNewMetaQuestsUpdateTime;
		CurrentNewMetaQuests = anon.currNewMetaQuests;
		CurrentInProgressMetaQuests = anon.currInProgressMetaQuests;
	}
}
