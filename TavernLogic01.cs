using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class TavernLogic01 : BaseTavernLogic
{
	private SignalBus _signalBus;

	private MetaGameHelper _metaGameHelper;

	private CustomerSpawner _customerSpawner;

	private GameSave _gameSave;

	private TavernsMapButton tavernsMapButton;

	private TavernDailyGoalsButton dayliGoalsButton;

	private List<string> tags = new List<string>();

	private BigInteger _lastStartRating;

	private BigInteger _lastRating;

	[Inject]
	public void Construct(SignalBus signalBus, MetaGameHelper metaGameHelper, CustomerSpawner customerSpawner, GameSave gameSave)
	{
		_signalBus = signalBus;
		_metaGameHelper = metaGameHelper;
		_customerSpawner = customerSpawner;
		_gameSave = gameSave;
		_signalBus.Subscribe<ISignalRatingChanged>(OnRatingChanged);
	}

	private IEnumerator Start()
	{
		tavernsMapButton = Object.FindObjectOfType<TavernsMapButton>(includeInactive: true);
		dayliGoalsButton = Object.FindObjectOfType<TavernDailyGoalsButton>(includeInactive: true);
		isSpawnAllowed = false;
		ratingToOpenNextTavern = 2750;
		maxEquipmentLevel = 7;
		maxShopMetaHeroLevel = 7;
		maxQuestDifficulty = 1;
		minQuestGiverLevel = 1;
		maxQuestGiverLevel = 1;
		minHeroLevel = 1;
		maxHeroLevel = 1;
		minMetaHeroLevel = 1;
		maxMetaHeroLevel = 2;
		minMetaSkillLevel = 1;
		maxMetaSkillLevel = 2;
		allowedHeroClasses.Add(HeroClassType.Knight);
		allowedHeroClasses.Add(HeroClassType.Ranger);
		allowedHeroClasses.Add(HeroClassType.Saboteur);
		allowedQuestClasses = QuestHeroClass.All;
		availableMetaQuests.Add(1);
		availableMetaQuests.Add(2);
		availableMetaQuests.Add(3);
		availableMetaQuests.Add(4);
		availableMetaQuests.Add(5);
		availableMetaQuests.Add(6);
		availableMetaQuests.Add(7);
		availableMetaQuests.Add(8);
		availableMetaQuests.Add(9);
		availableMetaQuests.Add(10);
		availableMetaQuests.Add(11);
		availableMetaQuests.Add(12);
		availableMetaSkills.Add(1);
		availableMetaSkills.Add(2);
		availableMetaSkills.Add(3);
		availableMetaSkills.Add(4);
		availableMetaSkills.Add(5);
		availableMetaSkills.Add(6);
		availableMetaSkills.Add(7);
		availableMetaSkills.Add(8);
		availableMetaSkills.Add(9);
		availableMetaSkills.Add(10);
		availableMetaSkills.Add(11);
		availableMetaSkills.Add(12);
		_lastStartRating = _metaGameHelper.GetRating();
		yield return new WaitForSecondsRealtime(1f);
		OnRatingChanged();
	}

	private void OnRatingChanged()
	{
		int tavernNumber = _gameSave.SimpleValues.TavernNumber;
		tavernsMapButton.gameObject.SetActive(_metaGameHelper.GetRating() >= ratingToOpenNextTavern || tavernNumber != 1);
		dayliGoalsButton.gameObject.SetActive(_metaGameHelper.GetRating() >= 1200L || tavernNumber != 1);
		if (_metaGameHelper.GetRating() >= ratingToOpenNextTavern && _gameSave.Tutorial.TutorialStage >= 6 && _gameSave.SimpleValues.MaxTavernNumber <= tavernNumber)
		{
			_gameSave.SimpleValues.MaxTavernNumber++;
			_signalBus.Fire<SignalNewTavernAvailable>();
		}
		if (_lastStartRating < 1200L && _lastRating < 1200L && _metaGameHelper.GetRating() >= 1200L)
		{
			_signalBus.Fire<SignalKnifeMinigameAvailable>();
		}
		if (_metaGameHelper.GetRating() >= 1L)
		{
			isSpawnAllowed = true;
		}
		if (_metaGameHelper.GetRating() >= 320L && !tags.Contains("rating_320"))
		{
			tags.Add("rating_320");
			maxQuestDifficulty = 2;
			maxQuestGiverLevel = 2;
			maxHeroLevel = 2;
			minMetaHeroLevel = 1;
			maxMetaHeroLevel = 3;
			minMetaSkillLevel = 1;
			maxMetaSkillLevel = 3;
		}
		if (_metaGameHelper.GetRating() >= 500L && !tags.Contains("rating_500"))
		{
			tags.Add("rating_500");
			allowedQuestClasses |= QuestHeroClass.Knight | QuestHeroClass.Ranger | QuestHeroClass.Saboteur;
			maxQuestDifficulty = 3;
			maxQuestGiverLevel = 3;
			maxHeroLevel = 3;
			minMetaHeroLevel = 1;
			maxMetaHeroLevel = 4;
			minMetaSkillLevel = 1;
			maxMetaSkillLevel = 4;
		}
		if (_metaGameHelper.GetRating() >= 680L && !tags.Contains("rating_680"))
		{
			tags.Add("rating_680");
			minQuestGiverLevel = 2;
			minHeroLevel = 2;
			maxQuestGiverLevel = 5;
			maxHeroLevel = 5;
			minMetaHeroLevel = 1;
			maxMetaHeroLevel = 5;
			minMetaSkillLevel = 1;
			maxMetaSkillLevel = 5;
		}
		if (_metaGameHelper.GetRating() >= 985L && !tags.Contains("rating_985"))
		{
			tags.Add("rating_985");
			minQuestGiverLevel = 4;
			minHeroLevel = 4;
			maxQuestGiverLevel = 7;
			maxHeroLevel = 7;
			minMetaHeroLevel = 2;
			maxMetaHeroLevel = 6;
			minMetaSkillLevel = 2;
			maxMetaSkillLevel = 6;
		}
		if (_metaGameHelper.GetRating() >= 1660L && !tags.Contains("rating_1660"))
		{
			tags.Add("rating_1660");
			minQuestGiverLevel = 5;
			minHeroLevel = 5;
			maxQuestGiverLevel = 8;
			maxHeroLevel = 8;
			minMetaHeroLevel = 2;
			maxMetaHeroLevel = 7;
			minMetaSkillLevel = 2;
			maxMetaSkillLevel = 7;
		}
		if (_metaGameHelper.GetRating() >= 2000L && !tags.Contains("rating_2000"))
		{
			tags.Add("rating_2000");
			minQuestGiverLevel = 6;
			minHeroLevel = 6;
			maxQuestGiverLevel = 9;
			maxHeroLevel = 9;
			minMetaHeroLevel = 3;
			maxMetaHeroLevel = 8;
			minMetaSkillLevel = 3;
			maxMetaSkillLevel = 8;
		}
		if (_metaGameHelper.GetRating() >= 2500L && !tags.Contains("rating_2500"))
		{
			tags.Add("rating_2500");
			minQuestGiverLevel = 6;
			minHeroLevel = 6;
			maxQuestGiverLevel = 10;
			maxHeroLevel = 10;
			minMetaHeroLevel = 4;
			maxMetaHeroLevel = 9;
			minMetaSkillLevel = 4;
			maxMetaSkillLevel = 9;
		}
		_lastRating = _metaGameHelper.GetRating();
	}
}
