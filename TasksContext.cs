using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class TasksContext : IContext
{
	private readonly int _tavernNumber;

	private List<int> _claimedTasks;

	private string ClaimedTasksKey => string.Format("{0}_tasks_{1}_claimed", "game_save", _tavernNumber);

	public List<int> ClaimedTasks
	{
		get
		{
			return _claimedTasks;
		}
		set
		{
			_claimedTasks = value;
			PlayerPrefs.SetString(ClaimedTasksKey, JsonConvert.SerializeObject(_claimedTasks));
			PlayerPrefs.Save();
		}
	}

	public TasksContext(int tavernNumber)
	{
		_tavernNumber = tavernNumber;
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(ClaimedTasksKey))
		{
			_claimedTasks = JsonConvert.DeserializeObject<List<int>>(PlayerPrefs.GetString(ClaimedTasksKey));
		}
	}

	public void SetOtherTavernClaimedTasks(int tavernNumber, List<int> claimedTasks)
	{
		PlayerPrefs.SetString(string.Format("{0}_tasks_{1}_claimed", "game_save", tavernNumber), JsonConvert.SerializeObject(claimedTasks));
		PlayerPrefs.Save();
	}

	public void SetDefaults()
	{
		_claimedTasks = new List<int>();
	}

	public void ClearAll()
	{
		ClaimedTasks = new List<int>();
	}

	public void ClearTavern(int tavernNumber)
	{
		PlayerPrefs.DeleteKey(string.Format("{0}_tasks_{1}_claimed", "game_save", tavernNumber));
		PlayerPrefs.Save();
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(ClaimedTasks);
	}

	public void Restore(string stringBackup)
	{
		ClaimedTasks = JsonConvert.DeserializeObject<List<int>>(stringBackup);
	}
}
