using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class TutorialContext : IContext
{
	private readonly int _tavernNumber;

	private int _tutorialStage;

	private HashSet<int> _startedTutorialStages;

	private string TutorialStageKey => string.Format("{0}_tutorial_{1}_stage", "game_save", _tavernNumber);

	private string StartedTutorialStagesKey => string.Format("{0}_tutorial_{1}_started_stages", "game_save", _tavernNumber);

	public int TutorialStage
	{
		get
		{
			return _tutorialStage;
		}
		set
		{
			_tutorialStage = value;
			PlayerPrefs.SetInt(TutorialStageKey, _tutorialStage);
			PlayerPrefs.Save();
		}
	}

	public HashSet<int> StartedTutorialStages
	{
		get
		{
			return _startedTutorialStages;
		}
		set
		{
			_startedTutorialStages = value;
			PlayerPrefs.SetString(StartedTutorialStagesKey, JsonConvert.SerializeObject(_startedTutorialStages));
			PlayerPrefs.Save();
		}
	}

	public TutorialContext(int tavernNumber)
	{
		_tavernNumber = tavernNumber;
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(TutorialStageKey))
		{
			_tutorialStage = PlayerPrefs.GetInt(TutorialStageKey);
		}
		if (PlayerPrefs.HasKey(StartedTutorialStagesKey))
		{
			_startedTutorialStages = JsonConvert.DeserializeObject<HashSet<int>>(PlayerPrefs.GetString(StartedTutorialStagesKey));
		}
	}

	public void SetOtherTavernTutorialStage(int tavernNumber, int tutorialStage)
	{
		PlayerPrefs.SetInt(string.Format("{0}_tutorial_{1}_stage", "game_save", tavernNumber), tutorialStage);
		PlayerPrefs.Save();
	}

	public void SetOtherTavernStartedTutorialStages(int tavernNumber, HashSet<int> startedTutorialStages)
	{
		PlayerPrefs.SetString(string.Format("{0}_tutorial_{1}_started_stages", "game_save", tavernNumber), JsonConvert.SerializeObject(startedTutorialStages));
		PlayerPrefs.Save();
	}

	public void SetDefaults()
	{
		_tutorialStage = 0;
		_startedTutorialStages = new HashSet<int>();
	}

	public void ClearAll()
	{
		TutorialStage = 0;
		StartedTutorialStages = new HashSet<int>();
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			tutorialStage = TutorialStage,
			startedTutorialStages = StartedTutorialStages
		});
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			tutorialStage = 0,
			startedTutorialStages = new HashSet<int>()
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		TutorialStage = anon.tutorialStage;
		StartedTutorialStages = anon.startedTutorialStages;
	}
}
