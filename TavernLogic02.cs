using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class TavernLogic02 : BaseTavernLogic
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
		isSpawnAllowed = false;
		ratingToOpenNextTavern = 3750;
		maxEquipmentLevel = 13;
		maxShopMetaHeroLevel = 13;
		maxQuestDifficulty = 1;
		minQuestGiverLevel = 3;
		maxQuestGiverLevel = 3;
		minHeroLevel = 3;
		maxHeroLevel = 3;
		minMetaHeroLevel = 1;
		maxMetaHeroLevel = 4;
		minMetaSkillLevel = 1;
		maxMetaSkillLevel = 4;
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
		if (_metaGameHelper.GetRating() >= 200L && !tags.Contains("rating_200"))
		{
			tags.Add("rating_200");
			maxQuestDifficulty = 2;
			minQuestGiverLevel = 3;
			maxQuestGiverLevel = 4;
			minHeroLevel = 3;
			maxHeroLevel = 4;
			minMetaHeroLevel = 2;
			maxMetaHeroLevel = 5;
			minMetaSkillLevel = 2;
			maxMetaSkillLevel = 5;
		}
		if (_metaGameHelper.GetRating() >= 550L && !tags.Contains("rating_550"))
		{
			tags.Add("rating_550");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 3;
			maxQuestGiverLevel = 5;
			minHeroLevel = 3;
			maxHeroLevel = 5;
			minMetaHeroLevel = 2;
			maxMetaHeroLevel = 6;
			minMetaSkillLevel = 2;
			maxMetaSkillLevel = 6;
		}
		if (_metaGameHelper.GetRating() >= 790L && !tags.Contains("rating_790"))
		{
			tags.Add("rating_790");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 3;
			maxQuestGiverLevel = 6;
			minHeroLevel = 3;
			maxHeroLevel = 6;
			minMetaHeroLevel = 3;
			maxMetaHeroLevel = 7;
			minMetaSkillLevel = 3;
			maxMetaSkillLevel = 7;
		}
		if (_metaGameHelper.GetRating() >= 990L && !tags.Contains("rating_990"))
		{
			tags.Add("rating_990");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 4;
			maxQuestGiverLevel = 8;
			minHeroLevel = 4;
			maxHeroLevel = 8;
			minMetaHeroLevel = 4;
			maxMetaHeroLevel = 9;
			minMetaSkillLevel = 4;
			maxMetaSkillLevel = 9;
		}
		if (_metaGameHelper.GetRating() >= 1345L && !tags.Contains("rating_1345"))
		{
			tags.Add("rating_1345");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 5;
			maxQuestGiverLevel = 10;
			minHeroLevel = 5;
			maxHeroLevel = 10;
			minMetaHeroLevel = 5;
			maxMetaHeroLevel = 10;
			minMetaSkillLevel = 5;
			maxMetaSkillLevel = 10;
		}
		if (_metaGameHelper.GetRating() >= 1575L && !tags.Contains("rating_1575"))
		{
			tags.Add("rating_1575");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 6;
			maxQuestGiverLevel = 11;
			minHeroLevel = 6;
			maxHeroLevel = 11;
			minMetaHeroLevel = 6;
			maxMetaHeroLevel = 11;
			minMetaSkillLevel = 6;
			maxMetaSkillLevel = 11;
		}
		if (_metaGameHelper.GetRating() >= 1800L && !tags.Contains("rating_1800"))
		{
			tags.Add("rating_1800");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 7;
			maxQuestGiverLevel = 12;
			minHeroLevel = 7;
			maxHeroLevel = 12;
			minMetaHeroLevel = 7;
			maxMetaHeroLevel = 12;
			minMetaSkillLevel = 7;
			maxMetaSkillLevel = 12;
		}
		if (_metaGameHelper.GetRating() >= 2080L && !tags.Contains("rating_2080"))
		{
			tags.Add("rating_2080");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 8;
			maxQuestGiverLevel = 13;
			minHeroLevel = 8;
			maxHeroLevel = 13;
			minMetaHeroLevel = 8;
			maxMetaHeroLevel = 13;
			minMetaSkillLevel = 8;
			maxMetaSkillLevel = 13;
		}
		if (_metaGameHelper.GetRating() >= 2345L && !tags.Contains("rating_2345"))
		{
			tags.Add("rating_2345");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 9;
			maxQuestGiverLevel = 14;
			minHeroLevel = 9;
			maxHeroLevel = 14;
			minMetaHeroLevel = 9;
			maxMetaHeroLevel = 14;
			minMetaSkillLevel = 9;
			maxMetaSkillLevel = 14;
		}
		if (_metaGameHelper.GetRating() >= 2690L && !tags.Contains("rating_2690"))
		{
			tags.Add("rating_2690");
			maxQuestDifficulty = 3;
			minQuestGiverLevel = 10;
			maxQuestGiverLevel = 15;
			minHeroLevel = 10;
			maxHeroLevel = 15;
			minMetaHeroLevel = 10;
			maxMetaHeroLevel = 15;
			minMetaSkillLevel = 10;
			maxMetaSkillLevel = 15;
		}
	}
}
