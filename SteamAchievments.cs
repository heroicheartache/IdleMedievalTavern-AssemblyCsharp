using System.Collections.Generic;
using Steamworks;
using UnityEngine;

public class SteamAchievments : MonoBehaviour
{
	public class Achievement
	{
		public string Key;

		public bool Achieved;

		public Achievement(string key)
		{
			Key = key;
			Achieved = false;
		}
	}

	private CGameID m_GameID;

	private bool m_bRequestedStats;

	private bool m_bStatsValid;

	private bool m_bStoreStats;

	private Dictionary<string, Achievement> achievements = new Dictionary<string, Achievement>
	{
		{
			"award_hints01",
			new Achievement("award_hints")
		},
		{
			"award_hints02",
			new Achievement("award_hints")
		},
		{
			"award_quests01",
			new Achievement("award_quests")
		},
		{
			"award_quests02",
			new Achievement("award_quests")
		},
		{
			"award_quests03",
			new Achievement("award_quests")
		},
		{
			"award_quests04",
			new Achievement("award_quests")
		},
		{
			"award_meta_quests01",
			new Achievement("award_meta_quests")
		},
		{
			"award_meta_quests02",
			new Achievement("award_meta_quests")
		},
		{
			"award_meta_quests03",
			new Achievement("award_meta_quests")
		},
		{
			"award_meta_quests04",
			new Achievement("award_meta_quests")
		},
		{
			"award_hire_hero01",
			new Achievement("award_hire_hero")
		},
		{
			"award_hire_hero02",
			new Achievement("award_hire_hero")
		},
		{
			"award_hire_hero03",
			new Achievement("award_hire_hero")
		},
		{
			"award_hire_hero04",
			new Achievement("award_hire_hero")
		},
		{
			"award_change_equip01",
			new Achievement("award_change_equip")
		},
		{
			"award_change_equip02",
			new Achievement("award_change_equip")
		},
		{
			"award_change_equip03",
			new Achievement("award_change_equip")
		},
		{
			"award_change_equip04",
			new Achievement("award_change_equip")
		},
		{
			"award_caravan01",
			new Achievement("award_caravan")
		},
		{
			"award_caravan02",
			new Achievement("award_caravan")
		},
		{
			"award_caravan03",
			new Achievement("award_caravan")
		},
		{
			"award_caravan04",
			new Achievement("award_caravan")
		},
		{
			"award_dinner01",
			new Achievement("award_dinner")
		},
		{
			"award_dinner02",
			new Achievement("award_dinner")
		},
		{
			"award_dinner03",
			new Achievement("award_dinner")
		},
		{
			"award_dinner04",
			new Achievement("award_dinner")
		},
		{
			"award_bar01",
			new Achievement("award_bar")
		},
		{
			"award_bar02",
			new Achievement("award_bar")
		},
		{
			"award_bar03",
			new Achievement("award_bar")
		},
		{
			"award_bar04",
			new Achievement("award_bar")
		},
		{
			"award_doctor01",
			new Achievement("award_doctor")
		},
		{
			"award_doctor02",
			new Achievement("award_doctor")
		},
		{
			"award_doctor03",
			new Achievement("award_doctor")
		},
		{
			"award_doctor04",
			new Achievement("award_doctor")
		},
		{
			"award_entertainment01",
			new Achievement("award_entertainment")
		},
		{
			"award_entertainment02",
			new Achievement("award_entertainment")
		},
		{
			"award_entertainment03",
			new Achievement("award_entertainment")
		},
		{
			"award_entertainment04",
			new Achievement("award_entertainment")
		},
		{
			"award_amulet01",
			new Achievement("award_amulet")
		},
		{
			"award_amulet02",
			new Achievement("award_amulet")
		},
		{
			"award_amulet03",
			new Achievement("award_amulet")
		},
		{
			"award_amulet04",
			new Achievement("award_amulet")
		},
		{
			"award_tavern02",
			new Achievement("award_tavern")
		},
		{
			"award_tavern03",
			new Achievement("award_tavern")
		},
		{
			"award_tavern04",
			new Achievement("award_tavern")
		},
		{
			"award_upgrade01",
			new Achievement("award_upgrade")
		},
		{
			"award_upgrade02",
			new Achievement("award_upgrade")
		},
		{
			"award_upgrade03",
			new Achievement("award_upgrade")
		},
		{
			"award_upgrade04",
			new Achievement("award_upgrade")
		}
	};

	private bool isGetValue;

	private const string QuestStatsPath = "award_quests_stat04";

	private const string MetaQuestStatsPath = "award_meta_quests_stat04";

	private const string HireHeroStatsPath = "award_hire_hero_stat04";

	private const string ChangeEquipStatsPath = "award_change_equip_stat04";

	private const string CaravanStatsPath = "award_caravan_stat04";

	private const string DinnerStatsPath = "award_dinner_stat04";

	private const string BarStatsPath = "award_bar_stat04";

	private const string DoctorStatsPath = "award_doctor_stat04";

	private const string EntertainmentStatsPath = "award_entertainment_stat04";

	private const string AmuletStatsPath = "award_amulet_stat04";

	private const string HintPath = "award_hints";

	private const string TavernPath = "award_tavern";

	private const string UpgradePath = "award_upgrade";

	protected Callback<UserStatsReceived_t> m_UserStatsReceived;

	protected Callback<UserStatsStored_t> m_UserStatsStored;

	protected Callback<UserAchievementStored_t> m_UserAchievementStored;

	public int Hints { get; private set; }

	public int Quests { get; private set; }

	public int MetaQuests { get; private set; }

	public int HireHero { get; private set; }

	public int ChangeEquip { get; private set; }

	public int Caravan { get; private set; }

	public int Dinner { get; private set; }

	public int Bar { get; private set; }

	public int Doctor { get; private set; }

	public int Entertainment { get; private set; }

	public int Amulet { get; private set; }

	public int Tavern { get; private set; }

	public int Upgrade { get; private set; }

	private void OnEnable()
	{
		if (SteamManager.Initialized)
		{
			m_GameID = new CGameID(SteamUtils.GetAppID());
			m_UserStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
			m_UserStatsStored = Callback<UserStatsStored_t>.Create(OnUserStatsStored);
			m_UserAchievementStored = Callback<UserAchievementStored_t>.Create(OnAchievementStored);
			m_bRequestedStats = false;
		}
	}

	private void Update()
	{
		if (!SteamManager.Initialized)
		{
			return;
		}
		if (!m_bRequestedStats)
		{
			if (!SteamManager.Initialized)
			{
				m_bRequestedStats = true;
				return;
			}
			bool bRequestedStats = SteamUserStats.RequestCurrentStats();
			m_bRequestedStats = bRequestedStats;
		}
		if (!m_bStatsValid)
		{
			return;
		}
		foreach (string key in achievements.Keys)
		{
			if (achievements[key].Achieved)
			{
				continue;
			}
			switch (key)
			{
			case "award_hints01":
				if (Hints >= AwardTargets.GetTargets("award_hints")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_hints02":
				if (Hints >= AwardTargets.GetTargets("award_hints")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_quests01":
				if (Quests >= AwardTargets.GetTargets("award_quests")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_quests02":
				if (Quests >= AwardTargets.GetTargets("award_quests")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_quests03":
				if (Quests >= AwardTargets.GetTargets("award_quests")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_quests04":
				if (Quests >= AwardTargets.GetTargets("award_quests")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_meta_quests01":
				if (MetaQuests >= AwardTargets.GetTargets("award_meta_quests")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_meta_quests02":
				if (MetaQuests >= AwardTargets.GetTargets("award_meta_quests")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_meta_quests03":
				if (MetaQuests >= AwardTargets.GetTargets("award_meta_quests")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_meta_quests04":
				if (MetaQuests >= AwardTargets.GetTargets("award_meta_quests")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_hire_hero01":
				if (HireHero >= AwardTargets.GetTargets("award_hire_hero")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_hire_hero02":
				if (HireHero >= AwardTargets.GetTargets("award_hire_hero")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_hire_hero03":
				if (HireHero >= AwardTargets.GetTargets("award_hire_hero")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_hire_hero04":
				if (HireHero >= AwardTargets.GetTargets("award_hire_hero")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_caravan01":
				if (Caravan >= AwardTargets.GetTargets("award_caravan")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_caravan02":
				if (Caravan >= AwardTargets.GetTargets("award_caravan")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_caravan03":
				if (Caravan >= AwardTargets.GetTargets("award_caravan")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_caravan04":
				if (Caravan >= AwardTargets.GetTargets("award_caravan")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_dinner01":
				if (Dinner >= AwardTargets.GetTargets("award_dinner")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_dinner02":
				if (Dinner >= AwardTargets.GetTargets("award_dinner")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_dinner03":
				if (Dinner >= AwardTargets.GetTargets("award_dinner")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_dinner04":
				if (Dinner >= AwardTargets.GetTargets("award_dinner")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_bar01":
				if (Bar >= AwardTargets.GetTargets("award_bar")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_bar02":
				if (Bar >= AwardTargets.GetTargets("award_bar")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_bar03":
				if (Bar >= AwardTargets.GetTargets("award_bar")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_bar04":
				if (Bar >= AwardTargets.GetTargets("award_bar")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_doctor01":
				if (Doctor >= AwardTargets.GetTargets("award_doctor")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_doctor02":
				if (Doctor >= AwardTargets.GetTargets("award_doctor")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_doctor03":
				if (Doctor >= AwardTargets.GetTargets("award_doctor")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_doctor04":
				if (Doctor >= AwardTargets.GetTargets("award_doctor")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_entertainment01":
				if (Entertainment >= AwardTargets.GetTargets("award_entertainment")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_entertainment02":
				if (Entertainment >= AwardTargets.GetTargets("award_entertainment")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_entertainment03":
				if (Entertainment >= AwardTargets.GetTargets("award_entertainment")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_entertainment04":
				if (Entertainment >= AwardTargets.GetTargets("award_entertainment")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_amulet01":
				if (Amulet >= AwardTargets.GetTargets("award_amulet")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_amulet02":
				if (Amulet >= AwardTargets.GetTargets("award_amulet")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_amulet03":
				if (Amulet >= AwardTargets.GetTargets("award_amulet")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_amulet04":
				if (Amulet >= AwardTargets.GetTargets("award_amulet")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_tavern02":
				if (Tavern >= AwardTargets.GetTargets("award_tavern")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_tavern03":
				if (Tavern >= AwardTargets.GetTargets("award_tavern")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_tavern04":
				if (Tavern >= AwardTargets.GetTargets("award_tavern")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_upgrade01":
				if (Upgrade >= AwardTargets.GetTargets("award_upgrade")[0])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_upgrade02":
				if (Upgrade >= AwardTargets.GetTargets("award_upgrade")[1])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_upgrade03":
				if (Upgrade >= AwardTargets.GetTargets("award_upgrade")[2])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			case "award_upgrade04":
				if (Upgrade >= AwardTargets.GetTargets("award_upgrade")[3])
				{
					UnlockAchievement(key, achievements[key]);
				}
				break;
			}
			if (m_bStoreStats && isGetValue)
			{
				SteamUserStats.SetStat("award_hints", Hints);
				SteamUserStats.SetStat("award_quests_stat04", Quests);
				SteamUserStats.SetStat("award_meta_quests_stat04", MetaQuests);
				SteamUserStats.SetStat("award_hire_hero_stat04", HireHero);
				SteamUserStats.SetStat("award_change_equip_stat04", ChangeEquip);
				SteamUserStats.SetStat("award_caravan_stat04", Caravan);
				SteamUserStats.SetStat("award_dinner_stat04", Dinner);
				SteamUserStats.SetStat("award_bar_stat04", Bar);
				SteamUserStats.SetStat("award_doctor_stat04", Doctor);
				SteamUserStats.SetStat("award_entertainment_stat04", Entertainment);
				SteamUserStats.SetStat("award_amulet_stat04", Amulet);
				SteamUserStats.SetStat("award_tavern", Tavern);
				SteamUserStats.SetStat("award_upgrade", Upgrade);
				bool flag = SteamUserStats.StoreStats();
				m_bStoreStats = !flag;
			}
		}
	}

	public void UpdateAchievment(string key, int value)
	{
		if (isGetValue)
		{
			switch (key)
			{
			case "award_hints":
				Hints = value;
				break;
			case "award_quests":
				Quests += value;
				break;
			case "award_meta_quests":
				MetaQuests += value;
				break;
			case "award_hire_hero":
				HireHero += value;
				break;
			case "award_change_equip":
				ChangeEquip += value;
				break;
			case "award_caravan":
				Caravan += value;
				break;
			case "award_dinner":
				Dinner += value;
				break;
			case "award_bar":
				Bar += value;
				break;
			case "award_doctor":
				Doctor += value;
				break;
			case "award_entertainment":
				Entertainment += value;
				break;
			case "award_amulet":
				Amulet += value;
				break;
			case "award_tavern":
				Tavern = value;
				break;
			case "award_upgrade":
				Upgrade = value;
				break;
			}
			m_bStoreStats = true;
		}
	}

	public void UnlockAchievement(string key, Achievement achievement)
	{
		achievement.Achieved = true;
		SteamUserStats.SetAchievement(key);
		m_bStoreStats = true;
	}

	private void OnUserStatsReceived(UserStatsReceived_t pCallback)
	{
		if (!SteamManager.Initialized || (ulong)m_GameID != pCallback.m_nGameID)
		{
			return;
		}
		if (EResult.k_EResultOK == pCallback.m_eResult)
		{
			Debug.Log("Received stats and achievements from Steam\n");
			m_bStatsValid = true;
			foreach (string key in achievements.Keys)
			{
				if (SteamUserStats.GetAchievement(key, out achievements[key].Achieved))
				{
					Debug.Log(key + " - " + SteamUserStats.GetAchievementDisplayAttribute(key, "name"));
				}
				else
				{
					Debug.LogWarning("SteamUserStats.GetAchievement failed for Achievement " + key + "\nIs it registered in the Steam Partner site?");
				}
			}
			SteamUserStats.GetStat("award_hints", out int pData);
			SteamUserStats.GetStat("award_quests_stat04", out int pData2);
			SteamUserStats.GetStat("award_meta_quests_stat04", out int pData3);
			SteamUserStats.GetStat("award_hire_hero_stat04", out int pData4);
			SteamUserStats.GetStat("award_change_equip_stat04", out int pData5);
			SteamUserStats.GetStat("award_caravan_stat04", out int pData6);
			SteamUserStats.GetStat("award_dinner_stat04", out int pData7);
			SteamUserStats.GetStat("award_bar_stat04", out int pData8);
			SteamUserStats.GetStat("award_doctor_stat04", out int pData9);
			SteamUserStats.GetStat("award_entertainment_stat04", out int pData10);
			SteamUserStats.GetStat("award_amulet_stat04", out int pData11);
			SteamUserStats.GetStat("award_tavern", out int pData12);
			SteamUserStats.GetStat("award_upgrade", out int pData13);
			Hints = pData;
			Quests = pData2;
			MetaQuests = pData3;
			HireHero = pData4;
			ChangeEquip = pData5;
			Caravan = pData6;
			Dinner = pData7;
			Bar = pData8;
			Doctor = pData9;
			Entertainment = pData10;
			Amulet = pData11;
			Tavern = pData12;
			Upgrade = pData13;
			isGetValue = true;
		}
		else
		{
			Debug.Log("RequestStats - failed, " + pCallback.m_eResult);
		}
	}

	private void OnUserStatsStored(UserStatsStored_t pCallback)
	{
		if ((ulong)m_GameID == pCallback.m_nGameID)
		{
			if (EResult.k_EResultOK == pCallback.m_eResult)
			{
				Debug.Log("StoreStats - success");
			}
			else if (EResult.k_EResultInvalidParam == pCallback.m_eResult)
			{
				Debug.Log("StoreStats - some failed to validate");
				OnUserStatsReceived(new UserStatsReceived_t
				{
					m_eResult = EResult.k_EResultOK,
					m_nGameID = (ulong)m_GameID
				});
			}
			else
			{
				Debug.Log("StoreStats - failed, " + pCallback.m_eResult);
			}
		}
	}

	private void OnAchievementStored(UserAchievementStored_t pCallback)
	{
		if ((ulong)m_GameID == pCallback.m_nGameID)
		{
			if (pCallback.m_nMaxProgress == 0)
			{
				Debug.Log("Achievement '" + pCallback.m_rgchAchievementName + "' unlocked!");
				return;
			}
			Debug.Log("Achievement '" + pCallback.m_rgchAchievementName + "' progress callback, (" + pCallback.m_nCurProgress + "," + pCallback.m_nMaxProgress + ")");
		}
	}
}
