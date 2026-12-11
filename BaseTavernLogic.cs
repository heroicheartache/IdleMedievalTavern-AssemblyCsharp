using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class BaseTavernLogic : MonoBehaviour, ITavernLogic
{
	protected List<HeroClassType> allowedHeroClasses = new List<HeroClassType>();

	protected QuestHeroClass allowedQuestClasses;

	protected float customersPerMinute;

	protected BigInteger profitPerMinute = 0;

	protected bool isSpawnAllowed;

	protected int minHeroLevel = 1;

	protected int maxHeroLevel = 1;

	protected int maxQuestDifficulty = 1;

	protected int minQuestGiverLevel = 1;

	protected int maxQuestGiverLevel = 1;

	protected float guestCoeff = 0.2f;

	protected float questGiverCoeff = 0.5f;

	protected float onlyQuestTaskQuestGiverCoeff = 0.3f;

	protected float onlyQuestTaskHeroCoeff = 0.3f;

	protected int maxEquipmentLevel = 100;

	protected int maxShopMetaHeroLevel = 100;

	protected List<int> availableMetaQuests = new List<int>();

	protected List<int> availableMetaSkills = new List<int>();

	protected List<int> availableMetaArtefacts = new List<int>();

	protected int minMetaHeroLevel;

	protected int maxMetaHeroLevel;

	protected int minMetaSkillLevel;

	protected int maxMetaSkillLevel;

	protected int ratingToOpenNextTavern;

	protected RoomsHolder _roomsHolder;

	[Inject]
	private void Construct(RoomsHolder roomsHolder)
	{
		_roomsHolder = roomsHolder;
	}

	public List<HeroClassType> AllowedHeroClasses()
	{
		return allowedHeroClasses;
	}

	public QuestHeroClass AllowedQuestClasses()
	{
		return allowedQuestClasses;
	}

	public float CustomersPerMinute()
	{
		return customersPerMinute;
	}

	public BigInteger ProfitPerMinute()
	{
		return profitPerMinute;
	}

	public bool IsSpawnAllowed()
	{
		return isSpawnAllowed;
	}

	public int MinHeroLevel()
	{
		return minHeroLevel;
	}

	public int MaxHeroLevel()
	{
		return maxHeroLevel;
	}

	public int MaxQuestDifficulty()
	{
		return maxQuestDifficulty;
	}

	public int MinQuestGiverLevel()
	{
		return minQuestGiverLevel;
	}

	public int MaxQuestGiverLevel()
	{
		return maxQuestGiverLevel;
	}

	public float GuestCoeff()
	{
		return guestCoeff;
	}

	public float QuestGiverCoeff()
	{
		return questGiverCoeff;
	}

	public float OnlyQuestTaskQuestGiverCoeff()
	{
		return onlyQuestTaskQuestGiverCoeff;
	}

	public float OnlyQuestTaskHeroCoeff()
	{
		return onlyQuestTaskHeroCoeff;
	}

	public int MaxEquipmentLevel()
	{
		return maxEquipmentLevel;
	}

	public int MaxShopMetaHeroLevel()
	{
		return maxShopMetaHeroLevel;
	}

	public List<int> AvailableMetaQuests()
	{
		return availableMetaQuests;
	}

	public List<int> AvailableMetaSkills()
	{
		return availableMetaSkills;
	}

	public List<int> AvailableMetaArtefacts()
	{
		return availableMetaArtefacts;
	}

	public int MinMetaHeroLevel()
	{
		return minMetaHeroLevel;
	}

	public int MaxMetaHeroLevel()
	{
		return maxMetaHeroLevel;
	}

	public int MinMetaSkillLevel()
	{
		return minMetaSkillLevel;
	}

	public int MaxMetaSkillLevel()
	{
		return maxMetaSkillLevel;
	}

	public int RatingToOpenNextTavern()
	{
		return ratingToOpenNextTavern;
	}

	public void CalculateParamsPerMinute()
	{
		float num = 5f;
		int num2 = 0;
		BigInteger bigInteger = 0;
		float num3 = 0f;
		List<BaseRoomObject> allRooms = _roomsHolder.GetAllRooms();
		int num4 = 0;
		foreach (BaseRoomObject item in allRooms)
		{
			if (!item.RoomID.Equals("quest_room") && !item.IsRoomBlocked)
			{
				num2 += item.MaxCustomerPlaces;
				bigInteger += item.GetProfitSum();
				num3 += item.GetActionTimeForAllPlaces();
				num4++;
			}
		}
		num3 += num;
		if (num3 != 0f && num2 != 0)
		{
			float num5 = num3 / (float)num2;
			float num6 = (float)num4 / 2f + 1f / (float)num4;
			customersPerMinute = 90f / num5 * num6;
		}
		else
		{
			customersPerMinute = 4f;
		}
		float value = num3 / 60f;
		BigInteger bigInteger2 = new BigInteger(value);
		profitPerMinute = bigInteger2 * bigInteger;
	}
}
