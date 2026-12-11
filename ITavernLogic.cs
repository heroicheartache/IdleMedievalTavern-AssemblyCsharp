using System.Collections.Generic;
using System.Numerics;

public interface ITavernLogic
{
	List<HeroClassType> AllowedHeroClasses();

	QuestHeroClass AllowedQuestClasses();

	float CustomersPerMinute();

	BigInteger ProfitPerMinute();

	bool IsSpawnAllowed();

	int MaxQuestDifficulty();

	int MinQuestGiverLevel();

	int MaxQuestGiverLevel();

	int MinHeroLevel();

	int MaxHeroLevel();

	int MinMetaHeroLevel();

	int MaxMetaHeroLevel();

	int MinMetaSkillLevel();

	int MaxMetaSkillLevel();

	float GuestCoeff();

	float QuestGiverCoeff();

	float OnlyQuestTaskQuestGiverCoeff();

	float OnlyQuestTaskHeroCoeff();

	int MaxEquipmentLevel();

	int MaxShopMetaHeroLevel();

	List<int> AvailableMetaQuests();

	List<int> AvailableMetaSkills();

	List<int> AvailableMetaArtefacts();

	int RatingToOpenNextTavern();

	void CalculateParamsPerMinute();
}
