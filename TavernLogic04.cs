using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class TavernLogic04 : BaseTavernLogic
{
	private SignalBus _signalBus;

	private MetaGameHelper _metaGameHelper;

	private CustomerSpawner _customerSpawner;

	private GameSave _gameSave;

	private TavernsMapButton tavernsMapButton;

	private List<string> tags = new List<string>();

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
		ratingToOpenNextTavern = 10000;
		isSpawnAllowed = false;
		maxEquipmentLevel = 26;
		maxShopMetaHeroLevel = 26;
		maxQuestDifficulty = 1;
		minQuestGiverLevel = 4;
		maxQuestGiverLevel = 4;
		minHeroLevel = 4;
		maxHeroLevel = 4;
		minMetaHeroLevel = 4;
		maxMetaHeroLevel = 7;
		minMetaSkillLevel = 4;
		maxMetaSkillLevel = 7;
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
		yield return new WaitForSecondsRealtime(1f);
		OnRatingChanged();
	}

	private void OnRatingChanged()
	{
		if (_gameSave.Currencies.Rating <= 0L && !tags.Contains("first_customers"))
		{
			_customerSpawner.Spawn(6, 3f);
		}
		tags.Add("first_customers");
		int tavernNumber = _gameSave.SimpleValues.TavernNumber;
		tavernsMapButton.gameObject.SetActive(_metaGameHelper.GetRating() >= ratingToOpenNextTavern || tavernNumber != 1);
		if (_metaGameHelper.GetRating() >= ratingToOpenNextTavern && _gameSave.SimpleValues.MaxTavernNumber <= tavernNumber)
		{
			_gameSave.SimpleValues.MaxTavernNumber++;
			_signalBus.Fire<SignalNewTavernAvailable>();
		}
		if (_metaGameHelper.GetRating() >= 0L)
		{
			isSpawnAllowed = true;
		}
		if (_metaGameHelper.GetRating() >= 215L && !tags.Contains("rating_215"))
		{
			tags.Add("rating_215");
			maxQuestDifficulty = 2;
			minQuestGiverLevel = 5;
			maxQuestGiverLevel = 6;
			minHeroLevel = 5;
			maxHeroLevel = 6;
			minMetaHeroLevel = 5;
			maxMetaHeroLevel = 8;
			minMetaSkillLevel = 5;
			maxMetaSkillLevel = 8;
		}
		if (_metaGameHelper.GetRating() >= 495L && !tags.Contains("rating_495"))
		{
			tags.Add("rating_495");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 6;
			maxQuestGiverLevel = 7;
			minHeroLevel = 6;
			maxHeroLevel = 7;
			minMetaHeroLevel = 6;
			maxMetaHeroLevel = 10;
			minMetaSkillLevel = 6;
			maxMetaSkillLevel = 10;
		}
		if (_metaGameHelper.GetRating() >= 800L && !tags.Contains("rating_800"))
		{
			tags.Add("rating_800");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 6;
			maxQuestGiverLevel = 10;
			minHeroLevel = 6;
			maxHeroLevel = 10;
			minMetaHeroLevel = 7;
			maxMetaHeroLevel = 11;
			minMetaSkillLevel = 7;
			maxMetaSkillLevel = 11;
		}
		if (_metaGameHelper.GetRating() >= 960L && !tags.Contains("rating_960"))
		{
			tags.Add("rating_960");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 7;
			maxQuestGiverLevel = 12;
			minHeroLevel = 7;
			maxHeroLevel = 12;
			minMetaHeroLevel = 8;
			maxMetaHeroLevel = 13;
			minMetaSkillLevel = 8;
			maxMetaSkillLevel = 13;
		}
		if (_metaGameHelper.GetRating() >= 1170L && !tags.Contains("rating_1170"))
		{
			tags.Add("rating_1170");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 8;
			maxQuestGiverLevel = 13;
			minHeroLevel = 8;
			maxHeroLevel = 13;
			minMetaHeroLevel = 9;
			maxMetaHeroLevel = 14;
			minMetaSkillLevel = 9;
			maxMetaSkillLevel = 14;
		}
		if (_metaGameHelper.GetRating() >= 1350L && !tags.Contains("rating_1350"))
		{
			tags.Add("rating_1350");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 9;
			maxQuestGiverLevel = 14;
			minHeroLevel = 9;
			maxHeroLevel = 14;
			minMetaHeroLevel = 10;
			maxMetaHeroLevel = 15;
			minMetaSkillLevel = 10;
			maxMetaSkillLevel = 15;
		}
		if (_metaGameHelper.GetRating() >= 1605L && !tags.Contains("rating_1605"))
		{
			tags.Add("rating_1605");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 10;
			maxQuestGiverLevel = 15;
			minHeroLevel = 10;
			maxHeroLevel = 15;
			minMetaHeroLevel = 11;
			maxMetaHeroLevel = 16;
			minMetaSkillLevel = 11;
			maxMetaSkillLevel = 16;
		}
		if (_metaGameHelper.GetRating() >= 1770L && !tags.Contains("rating_1770"))
		{
			tags.Add("rating_1770");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 11;
			maxQuestGiverLevel = 16;
			minHeroLevel = 11;
			maxHeroLevel = 16;
			minMetaHeroLevel = 12;
			maxMetaHeroLevel = 18;
			minMetaSkillLevel = 12;
			maxMetaSkillLevel = 18;
		}
		if (_metaGameHelper.GetRating() >= 2105L && !tags.Contains("rating_2105"))
		{
			tags.Add("rating_2105");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 12;
			maxQuestGiverLevel = 17;
			minHeroLevel = 12;
			maxHeroLevel = 17;
			minMetaHeroLevel = 13;
			maxMetaHeroLevel = 20;
			minMetaSkillLevel = 13;
			maxMetaSkillLevel = 20;
		}
		if (_metaGameHelper.GetRating() >= 2300L && !tags.Contains("rating_2300"))
		{
			tags.Add("rating_2300");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 13;
			maxQuestGiverLevel = 18;
			minHeroLevel = 13;
			maxHeroLevel = 18;
			minMetaHeroLevel = 14;
			maxMetaHeroLevel = 22;
			minMetaSkillLevel = 14;
			maxMetaSkillLevel = 22;
		}
		if (_metaGameHelper.GetRating() >= 2605L && !tags.Contains("rating_2605"))
		{
			tags.Add("rating_2300");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 14;
			maxQuestGiverLevel = 19;
			minHeroLevel = 14;
			maxHeroLevel = 19;
			minMetaHeroLevel = 15;
			maxMetaHeroLevel = 23;
			minMetaSkillLevel = 15;
			maxMetaSkillLevel = 23;
		}
		if (_metaGameHelper.GetRating() >= 2830L && !tags.Contains("rating_2830"))
		{
			tags.Add("rating_2300");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 15;
			maxQuestGiverLevel = 20;
			minHeroLevel = 15;
			maxHeroLevel = 20;
			minMetaHeroLevel = 16;
			maxMetaHeroLevel = 24;
			minMetaSkillLevel = 16;
			maxMetaSkillLevel = 24;
		}
		if (_metaGameHelper.GetRating() >= 3095L && !tags.Contains("rating_3095"))
		{
			tags.Add("rating_3095");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 16;
			maxQuestGiverLevel = 21;
			minHeroLevel = 16;
			maxHeroLevel = 21;
			minMetaHeroLevel = 17;
			maxMetaHeroLevel = 26;
			minMetaSkillLevel = 17;
			maxMetaSkillLevel = 26;
		}
	}
}
