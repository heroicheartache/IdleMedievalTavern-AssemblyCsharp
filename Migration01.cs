using System;
using System.Collections.Generic;
using System.Numerics;
using Newtonsoft.Json;
using UnityEngine;

public class Migration01 : IMigration
{
	public interface ITavernRoomSave
	{
	}

	public class AxeThrowingRoomSave : ITavernRoomSave
	{
		public int priceUpgrade;

		public int[] speedUpgrades;

		public int queuePlaceUpgrade;

		public bool isRoomBlocked;

		public bool isBuyingBlocked;
	}

	public class BarRoomSave : ITavernRoomSave
	{
		public int[] drinkUpgrades;

		public int placeUpgrade;

		public int speedUpgrade;

		public int queuePlaceUpgrade;

		public bool isRoomBlocked;

		public bool isBuyingBlocked;
	}

	public class BedRoomSave : ITavernRoomSave
	{
		public int[] furnitureUpgrades;

		public int placeUpgrade;

		public int speedUpgrade;

		public int queuePlaceUpgrade;

		public bool isRoomBlocked;

		public bool isBuyingBlocked;
	}

	public class DiningRoomSave : ITavernRoomSave
	{
		public int[] foodUpgrades;

		public int placeUpgrade;

		public int speedUpgrade;

		public int queuePlaceUpgrade;

		public bool isRoomBlocked;

		public bool isBuyingBlocked;
	}

	public class DoctorRoomSave : ITavernRoomSave
	{
		public int[] mixtureUpgrades;

		public int[] speedUpgrades;

		public int queuePlaceUpgrade;

		public bool isRoomBlocked;

		public bool isBuyingBlocked;
	}

	public class QuestRoomSave : ITavernRoomSave
	{
		public int[] speedUpgrades;

		public int queuePlaceUpgrade;

		public bool isRoomBlocked;

		public bool isBuyingBlocked;
	}

	public void CheckMigration(GameSave gameSave)
	{
		try
		{
			if (IsMigrationRequired())
			{
				MigrateCurrencies(gameSave.Currencies);
				MigrateCustomHeroes(gameSave.CustomHeroes);
				MigrateGameBonuses(gameSave.GameBonuses);
				MigrateInventory(gameSave.Inventory);
				MigrateTasks(gameSave.Tasks);
				MigrateTavern(gameSave.Tavern);
				MigrateTutorial(gameSave.Tutorial);
				MigrateOtherThings(gameSave);
				CompleteMigration();
				gameSave.LoadFromDisk();
				Debug.Log($"Migration successfully finished: {GetType()}");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"Migration error, {GetType()}, {ex.StackTrace}");
		}
	}

	private bool IsMigrationRequired()
	{
		if (PlayerPrefs.HasKey("simple_value_major_saves_version"))
		{
			return JsonConvert.DeserializeObject<int>(PlayerPrefs.GetString("simple_value_major_saves_version")) == 6;
		}
		return false;
	}

	private void CompleteMigration()
	{
		PlayerPrefs.DeleteKey("simple_value_major_saves_version");
		PlayerPrefs.Save();
	}

	private void MigrateCurrencies(CurrenciesContext currenciesContext)
	{
		for (int i = 1; i <= 4; i++)
		{
			if (PlayerPrefs.HasKey($"state_TavernState_{i}_data_unit_coins"))
			{
				BigInteger coins = BigInteger.Parse(PlayerPrefs.GetString($"state_TavernState_{i}_data_unit_coins"));
				currenciesContext.SetOtherTavernCoins(i, coins);
				PlayerPrefs.DeleteKey($"state_TavernState_{i}_data_unit_coins");
			}
			if (PlayerPrefs.HasKey($"state_TavernState_{i}_data_unit_rating"))
			{
				BigInteger rating = BigInteger.Parse(PlayerPrefs.GetString($"state_TavernState_{i}_data_unit_rating"));
				currenciesContext.SetOtherTavernRating(i, rating);
				PlayerPrefs.DeleteKey($"state_TavernState_{i}_data_unit_rating");
			}
		}
		if (PlayerPrefs.HasKey("state_GlobalCurrencyState_data_unit_gems"))
		{
			BigInteger gems = BigInteger.Parse(PlayerPrefs.GetString("state_GlobalCurrencyState_data_unit_gems"));
			currenciesContext.Gems = gems;
			PlayerPrefs.DeleteKey("state_GlobalCurrencyState_data_unit_gems");
		}
		if (PlayerPrefs.HasKey("state_GlobalCurrencyState_data_unit_energy"))
		{
			BigInteger energy = BigInteger.Parse(PlayerPrefs.GetString("state_GlobalCurrencyState_data_unit_energy"));
			currenciesContext.Energy = energy;
			PlayerPrefs.DeleteKey("state_GlobalCurrencyState_data_unit_energy");
		}
		if (PlayerPrefs.HasKey("state_GlobalCurrencyState_data_armorScrolls"))
		{
			BigInteger armorScrolls = BigInteger.Parse(PlayerPrefs.GetString("state_GlobalCurrencyState_data_armorScrolls"));
			currenciesContext.ArmorScrolls = armorScrolls;
			PlayerPrefs.DeleteKey("state_GlobalCurrencyState_data_armorScrolls");
		}
		if (PlayerPrefs.HasKey("state_GlobalCurrencyState_data_heroScrolls"))
		{
			BigInteger heroScrolls = BigInteger.Parse(PlayerPrefs.GetString("state_GlobalCurrencyState_data_heroScrolls"));
			currenciesContext.HeroScrolls = heroScrolls;
			PlayerPrefs.DeleteKey("state_GlobalCurrencyState_data_heroScrolls");
		}
		if (PlayerPrefs.HasKey("state_GlobalCurrencyState_data_skillScrolls"))
		{
			BigInteger skillScrolls = BigInteger.Parse(PlayerPrefs.GetString("state_GlobalCurrencyState_data_skillScrolls"));
			currenciesContext.SkillScrolls = skillScrolls;
			PlayerPrefs.DeleteKey("state_GlobalCurrencyState_data_skillScrolls");
		}
	}

	private void MigrateCustomHeroes(CustomHeroesContext customHeroesContext)
	{
		if (PlayerPrefs.HasKey("state_CustomHeroesState_data_unit_heroes"))
		{
			JsonSerializerSettings settings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full
			};
			string value = PlayerPrefs.GetString("state_CustomHeroesState_data_unit_heroes");
			customHeroesContext.Heroes = JsonConvert.DeserializeObject<List<CustomHero>>(value, settings);
			PlayerPrefs.DeleteKey("state_CustomHeroesState_data_unit_heroes");
		}
	}

	private void MigrateGameBonuses(GameBonusesContext gameBonusesContext)
	{
		if (PlayerPrefs.HasKey("state_GameBonusState_data_unit_currentBonuses"))
		{
			JsonSerializerSettings settings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.Auto,
				TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple
			};
			string value = PlayerPrefs.GetString("state_GameBonusState_data_unit_currentBonuses");
			gameBonusesContext.CurrentBonuses = JsonConvert.DeserializeObject<Dictionary<GameBonusType, DateTime>>(value, settings);
			PlayerPrefs.DeleteKey("state_GameBonusState_data_unit_currentBonuses");
		}
	}

	private void MigrateInventory(InventoryContext inventoryContext)
	{
		if (PlayerPrefs.HasKey("state_InventoryState_data_unit_items"))
		{
			JsonSerializerSettings settings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full
			};
			string value = PlayerPrefs.GetString("state_InventoryState_data_unit_items");
			inventoryContext.Items = JsonConvert.DeserializeObject<Dictionary<string, GameItem>>(value, settings);
			PlayerPrefs.DeleteKey("state_InventoryState_data_unit_items");
		}
		if (PlayerPrefs.HasKey("state_InventoryState_data_unit_isDefaultItemsAdded"))
		{
			JsonSerializerSettings settings2 = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.Auto,
				TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple
			};
			string value2 = PlayerPrefs.GetString("state_InventoryState_data_unit_isDefaultItemsAdded");
			inventoryContext.IsDefaultItemsAdded = JsonConvert.DeserializeObject<bool>(value2, settings2);
			PlayerPrefs.DeleteKey("state_InventoryState_data_unit_isDefaultItemsAdded");
		}
	}

	private void MigrateTasks(TasksContext tasksContext)
	{
		for (int i = 1; i <= 4; i++)
		{
			if (PlayerPrefs.HasKey($"state_TasksState_{i}_data_unit_claimedTasks"))
			{
				JsonSerializerSettings settings = new JsonSerializerSettings
				{
					TypeNameHandling = TypeNameHandling.Auto,
					TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple
				};
				string value = PlayerPrefs.GetString($"state_TasksState_{i}_data_unit_claimedTasks");
				tasksContext.SetOtherTavernClaimedTasks(i, JsonConvert.DeserializeObject<List<int>>(value, settings));
				PlayerPrefs.DeleteKey($"state_TasksState_{i}_data_unit_claimedTasks");
			}
		}
	}

	private void MigrateTavern(TavernContext tavernContext)
	{
		for (int i = 1; i <= 4; i++)
		{
			if (!PlayerPrefs.HasKey($"state_TavernState_{i}_data_unit_rooms"))
			{
				continue;
			}
			JsonSerializerSettings settings = new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.All,
				TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full
			};
			Dictionary<string, ITavernRoomSave> dictionary = JsonConvert.DeserializeObject<Dictionary<string, ITavernRoomSave>>(PlayerPrefs.GetString($"state_TavernState_{i}_data_unit_rooms").Replace("ITavernRoomSave", "Migration01+ITavernRoomSave").Replace("AxeThrowingRoomSave", "Migration01+AxeThrowingRoomSave")
				.Replace("BarRoomSave", "Migration01+BarRoomSave")
				.Replace("BedRoomSave", "Migration01+BedRoomSave")
				.Replace("DiningRoomSave", "Migration01+DiningRoomSave")
				.Replace("DoctorRoomSave", "Migration01+DoctorRoomSave")
				.Replace("QuestRoomSave", "Migration01+QuestRoomSave"), settings);
			Dictionary<string, IRoomSave> dictionary2 = new Dictionary<string, IRoomSave>();
			foreach (string key in dictionary.Keys)
			{
				ITavernRoomSave tavernRoomSave = dictionary[key];
				IRoomSave roomSave;
				if (!(tavernRoomSave is AxeThrowingRoomSave axeThrowingRoomSave))
				{
					if (!(tavernRoomSave is BarRoomSave barRoomSave))
					{
						if (!(tavernRoomSave is BedRoomSave bedRoomSave))
						{
							if (!(tavernRoomSave is DiningRoomSave diningRoomSave))
							{
								if (!(tavernRoomSave is DoctorRoomSave doctorRoomSave))
								{
									if (!(tavernRoomSave is QuestRoomSave questRoomSave))
									{
										throw new ArgumentOutOfRangeException();
									}
									roomSave = new RoomSaveQuest
									{
										SpeedUpgrades = questRoomSave.speedUpgrades,
										QueuePlaceUpgrade = questRoomSave.queuePlaceUpgrade,
										IsRoomBlocked = questRoomSave.isRoomBlocked,
										IsBuyingBlocked = questRoomSave.isBuyingBlocked
									};
								}
								else
								{
									roomSave = new RoomSaveDoctor
									{
										MixtureUpgrades = doctorRoomSave.mixtureUpgrades,
										SpeedUpgrades = doctorRoomSave.speedUpgrades,
										QueuePlaceUpgrade = doctorRoomSave.queuePlaceUpgrade,
										IsRoomBlocked = doctorRoomSave.isRoomBlocked,
										IsBuyingBlocked = doctorRoomSave.isBuyingBlocked
									};
								}
							}
							else
							{
								roomSave = new RoomSaveDinning
								{
									FoodUpgrades = diningRoomSave.foodUpgrades,
									PlaceUpgrade = diningRoomSave.placeUpgrade,
									SpeedUpgrade = diningRoomSave.speedUpgrade,
									QueuePlaceUpgrade = diningRoomSave.queuePlaceUpgrade,
									IsRoomBlocked = diningRoomSave.isRoomBlocked,
									IsBuyingBlocked = diningRoomSave.isBuyingBlocked
								};
							}
						}
						else
						{
							roomSave = new RoomSaveBed
							{
								FurnitureUpgrades = bedRoomSave.furnitureUpgrades,
								PlaceUpgrade = bedRoomSave.placeUpgrade,
								SpeedUpgrade = bedRoomSave.speedUpgrade,
								QueuePlaceUpgrade = bedRoomSave.queuePlaceUpgrade,
								IsRoomBlocked = bedRoomSave.isRoomBlocked,
								IsBuyingBlocked = bedRoomSave.isBuyingBlocked
							};
						}
					}
					else
					{
						roomSave = new RoomSaveBar
						{
							DrinkUpgrades = barRoomSave.drinkUpgrades,
							PlaceUpgrade = barRoomSave.placeUpgrade,
							SpeedUpgrade = barRoomSave.speedUpgrade,
							QueuePlaceUpgrade = barRoomSave.queuePlaceUpgrade,
							IsRoomBlocked = barRoomSave.isRoomBlocked,
							IsBuyingBlocked = barRoomSave.isBuyingBlocked
						};
					}
				}
				else
				{
					roomSave = new RoomSaveAxeThrowing
					{
						PriceUpgrade = axeThrowingRoomSave.priceUpgrade,
						SpeedUpgrades = axeThrowingRoomSave.speedUpgrades,
						QueuePlaceUpgrade = axeThrowingRoomSave.queuePlaceUpgrade,
						IsRoomBlocked = axeThrowingRoomSave.isRoomBlocked,
						IsBuyingBlocked = axeThrowingRoomSave.isBuyingBlocked
					};
				}
				IRoomSave value = roomSave;
				dictionary2.Add(key, value);
			}
			tavernContext.SetOtherTavernRooms(i, dictionary2);
			PlayerPrefs.DeleteKey($"state_TavernState_{i}_data_unit_rooms");
		}
	}

	private void MigrateTutorial(TutorialContext tutorialContext)
	{
		for (int i = 1; i <= 4; i++)
		{
			if (PlayerPrefs.HasKey($"state_TutorialState_{i}_data_unit_tutorialStage"))
			{
				JsonSerializerSettings settings = new JsonSerializerSettings
				{
					TypeNameHandling = TypeNameHandling.Auto,
					TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple
				};
				string value = PlayerPrefs.GetString($"state_TutorialState_{i}_data_unit_tutorialStage");
				tutorialContext.SetOtherTavernTutorialStage(i, JsonConvert.DeserializeObject<int>(value, settings));
				PlayerPrefs.DeleteKey($"state_TutorialState_{i}_data_unit_tutorialStage");
			}
			if (PlayerPrefs.HasKey($"state_TutorialState_{i}_data_unit_startedTutorialStages"))
			{
				JsonSerializerSettings settings2 = new JsonSerializerSettings
				{
					TypeNameHandling = TypeNameHandling.Auto,
					TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple
				};
				string value2 = PlayerPrefs.GetString($"state_TutorialState_{i}_data_unit_startedTutorialStages");
				tutorialContext.SetOtherTavernStartedTutorialStages(i, JsonConvert.DeserializeObject<HashSet<int>>(value2, settings2));
				PlayerPrefs.DeleteKey($"state_TutorialState_{i}_data_unit_startedTutorialStages");
			}
		}
	}

	private void MigrateOtherThings(GameSave gameSave)
	{
		SimpleValuesContext simpleValues = gameSave.SimpleValues;
		for (int i = 1; i <= 4; i++)
		{
			if (PlayerPrefs.HasKey($"simple_value_focus_lost_time_{i}"))
			{
				DateTime time = JsonConvert.DeserializeObject<DateTime>(PlayerPrefs.GetString($"simple_value_focus_lost_time_{i}"));
				simpleValues.SetFocusLostTime(i, time);
				PlayerPrefs.DeleteKey($"simple_value_focus_lost_time_{i}");
			}
			if (PlayerPrefs.HasKey($"simple_value_{i}_is_new_tavern"))
			{
				bool value = JsonConvert.DeserializeObject<bool>(PlayerPrefs.GetString($"simple_value_{i}_is_new_tavern"));
				simpleValues.SetIsNewTavern(i, value);
				PlayerPrefs.DeleteKey($"simple_value_{i}_is_new_tavern");
			}
		}
		if (PlayerPrefs.HasKey("simple_value_energy_restore_pause_time"))
		{
			DateTime energyRestorePauseTime = JsonConvert.DeserializeObject<DateTime>(PlayerPrefs.GetString("simple_value_energy_restore_pause_time"));
			simpleValues.SetEnergyRestorePauseTime(energyRestorePauseTime);
			PlayerPrefs.DeleteKey("simple_value_energy_restore_pause_time");
		}
		if (PlayerPrefs.HasKey("simple_value_is_cheats_enabled"))
		{
			bool cheatsEnabled = JsonConvert.DeserializeObject<bool>(PlayerPrefs.GetString("simple_value_is_cheats_enabled"));
			simpleValues.CheatsEnabled = cheatsEnabled;
			PlayerPrefs.DeleteKey("simple_value_is_cheats_enabled");
		}
		if (PlayerPrefs.HasKey("simple_value_gameplay_time"))
		{
			float gameplayTime = JsonConvert.DeserializeObject<float>(PlayerPrefs.GetString("simple_value_gameplay_time"));
			simpleValues.GameplayTime = gameplayTime;
			PlayerPrefs.DeleteKey("simple_value_gameplay_time");
		}
		if (PlayerPrefs.HasKey("simple_value_last_tracked_minute"))
		{
			int lastTrackedMinute = JsonConvert.DeserializeObject<int>(PlayerPrefs.GetString("simple_value_last_tracked_minute"));
			simpleValues.LastTrackedMinute = lastTrackedMinute;
			PlayerPrefs.DeleteKey("simple_value_last_tracked_minute");
		}
		if (PlayerPrefs.HasKey("simple_value_tavern_number"))
		{
			int tavernNumber = JsonConvert.DeserializeObject<int>(PlayerPrefs.GetString("simple_value_tavern_number"));
			simpleValues.TavernNumber = tavernNumber;
			PlayerPrefs.DeleteKey("simple_value_tavern_number");
		}
		if (PlayerPrefs.HasKey("simple_value_max_tavern_number"))
		{
			int maxTavernNumber = JsonConvert.DeserializeObject<int>(PlayerPrefs.GetString("simple_value_max_tavern_number"));
			simpleValues.MaxTavernNumber = maxTavernNumber;
			PlayerPrefs.DeleteKey("simple_value_max_tavern_number");
		}
		if (PlayerPrefs.HasKey("simple_value_max_tavern_number_event"))
		{
			int maxTavernNumberEvent = JsonConvert.DeserializeObject<int>(PlayerPrefs.GetString("simple_value_max_tavern_number_event"));
			simpleValues.MaxTavernNumberEvent = maxTavernNumberEvent;
			PlayerPrefs.DeleteKey("simple_value_max_tavern_number_event");
		}
		foreach (PurchaseManager.RealGoods item in new List<PurchaseManager.RealGoods>
		{
			PurchaseManager.RealGoods.ManagerCaretaker,
			PurchaseManager.RealGoods.ManagerSecretary,
			PurchaseManager.RealGoods.ManagerFinancier,
			PurchaseManager.RealGoods.ManagerCommandor
		})
		{
			string key = item switch
			{
				PurchaseManager.RealGoods.ManagerCaretaker => "manager01", 
				PurchaseManager.RealGoods.ManagerSecretary => "manager02", 
				PurchaseManager.RealGoods.ManagerFinancier => "manager03", 
				PurchaseManager.RealGoods.ManagerCommandor => "manager04", 
				_ => throw new NotImplementedException(), 
			};
			if (PlayerPrefs.HasKey(key))
			{
				bool value2 = JsonConvert.DeserializeObject<bool>(PlayerPrefs.GetString(key));
				simpleValues.SetPurchaseState(item, value2);
				PlayerPrefs.DeleteKey(key);
			}
		}
	}
}
