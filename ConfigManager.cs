using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class ConfigManager
{
	private const int CountTaverns = 4;

	private const string TavernConfigPath = "Tavern{0:00}/Tavern";

	private const string DiningRoomConfigPath = "Tavern{0:00}/DiningRoom_{1}";

	private const string BedroomConfigPath = "Tavern{0:00}/Bedroom_{1}";

	private const string DoctorRoomConfigPath = "Tavern{0:00}/DoctorRoom_{1}";

	private const string WizardRoomConfigPath = "Tavern{0:00}/WizardRoom_{1}";

	private const string AxThrowingRoomConfigPath = "Tavern{0:00}/AxThrowingRoom_{1}";

	private const string BarRoomConfigPath = "Tavern{0:00}/BarRoom_{1}";

	private const string QuestRoomConfigPath = "Tavern{0:00}/QuestRoom_{1}";

	private const string TavernQuestsConfigPath = "Tavern{0:00}/TavernQuests";

	private const string MetaQuestsConfigPath = "Tavern{0:00}/TavernMetaQuests";

	private const string TavernTasksConfigPath = "Tavern{0:00}/TavernTasks";

	private const string FemaleNamesConfigPath = "Heroes/FemaleNames";

	private const string MaleNamesConfigPath = "Heroes/MaleNames";

	private const string HeroSkillsConfigPath = "Heroes/Skills";

	private const string ItemsArtefactsConfigPath = "Items/Artefacts";

	private const string ItemsRangerConfigPath = "Items/Ranger";

	private const string ItemsWarriorConfigPath = "Items/Warrior";

	private const string ItemsSaboteurConfigPath = "Items/Saboteur";

	private const string DailyTaskConfigPath = "_DailyTasks";

	private ResourceLoader _resourceLoader;

	private Dictionary<int, TavernConfig> _tavernConfigs = new Dictionary<int, TavernConfig>();

	private MetaGameConfig _metaGameConfig;

	private HeroesConfig _heroesConfig;

	private ItemsConfig _itemsConfig;

	private DailyTaskConfig[] _dailyTasks;

	private int rewardMultiplier = 1;

	[Inject]
	public ConfigManager(ResourceLoader resourceLoader)
	{
		_resourceLoader = resourceLoader;
		LoadConfigs();
	}

	public TavernConfig GetTavernConfig(int number)
	{
		return _tavernConfigs[number];
	}

	public MetaGameConfig GetMetaConfig()
	{
		return _metaGameConfig;
	}

	public HeroesConfig GetHeroesConfig()
	{
		return _heroesConfig;
	}

	public ItemsConfig GetItemsConfig()
	{
		return _itemsConfig;
	}

	public void LoadConfigs(int _rewardMultiplier = 1)
	{
		rewardMultiplier = _rewardMultiplier;
		LoadTavernConfigs();
		LoadHeroesConfig();
		LoadItemsConfig();
		LoadMetaGameConfig();
		LoadDailyTasksConfig();
	}

	private void LoadDailyTasksConfig()
	{
		string path = $"_DailyTasks";
		string[,] array = CsvParser.SplitCsvGrid(_resourceLoader.GetConfigFile(path).text);
		List<DailyTaskConfig> list = new List<DailyTaskConfig>();
		for (int i = 1; i < array.GetLength(1); i++)
		{
			if (!string.IsNullOrEmpty(array[1, i]))
			{
				string taskType = array[1, i];
				int minValue = int.Parse(array[2, i], CultureInfo.InvariantCulture);
				int maxValue = int.Parse(array[3, i], CultureInfo.InvariantCulture);
				list.Add(new DailyTaskConfig
				{
					TaskType = taskType,
					MinValue = minValue,
					MaxValue = maxValue
				});
			}
		}
		_dailyTasks = list.ToArray();
	}

	public DailyTaskConfig[] GetDailyTasksConfig()
	{
		return _dailyTasks;
	}

	private void LoadTavernConfigs()
	{
		_tavernConfigs.Clear();
		for (int i = 0; i < 4; i++)
		{
			int num = i + 1;
			TavernConfig tavernConfig = new TavernConfig();
			tavernConfig.Number = num;
			tavernConfig.DiningRoom = TryLoadDiningRoomConfig(num);
			tavernConfig.Bedroom = TryLoadBedroomConfig(num, 1);
			tavernConfig.Bedroom_2 = TryLoadBedroomConfig(num, 2);
			tavernConfig.DoctorRoom = TryLoadDoctorRoomConfig(num, "Tavern{0:00}/DoctorRoom_{1}");
			tavernConfig.WizardRoom = TryLoadDoctorRoomConfig(num, "Tavern{0:00}/WizardRoom_{1}");
			tavernConfig.AxeThrowingRoom = TryLoadAxThrowingRoomConfig(num, 1);
			tavernConfig.AxeThrowingRoom_2 = TryLoadAxThrowingRoomConfig(num, 2);
			tavernConfig.AxeThrowingRoom_3 = TryLoadAxThrowingRoomConfig(num, 3);
			tavernConfig.AxeThrowingRoom_4 = TryLoadAxThrowingRoomConfig(num, 4);
			tavernConfig.BarRoom = TryLoadBarRoomConfig(num);
			tavernConfig.QuestRoom = TryLoadQuestRoomConfig(num);
			tavernConfig.TavernQuestsConfig = LoadTavernQuestsConfig(num);
			tavernConfig.TavernMetaQuestsConfig = LoadTavernMetaQuestsConfig(num);
			tavernConfig.TavernTasksConfig = LoadTavernTasksConfig(num);
			LoadTavernConfig(tavernConfig);
			_tavernConfigs.Add(num, tavernConfig);
		}
		Debug.Log("Tavern configs were loaded");
	}

	private void LoadTavernConfig(TavernConfig tavernConfig)
	{
		string path = $"Tavern{tavernConfig.Number:00}/Tavern";
		TextAsset configFile = _resourceLoader.GetConfigFile(path);
		if (configFile == null)
		{
			return;
		}
		string[,] array = CsvParser.SplitCsvGrid(configFile.text);
		for (int i = 1; i < array.GetLength(1) && !string.IsNullOrEmpty(array[0, i]); i++)
		{
			string text = array[0, i];
			BigInteger ratingNeed = BigInteger.Parse(array[1, i], CultureInfo.InvariantCulture);
			BigInteger coinsNeed = BigInteger.Parse(array[2, i], CultureInfo.InvariantCulture);
			BigInteger ratingAdd = BigInteger.Parse(array[3, i], CultureInfo.InvariantCulture);
			switch (text)
			{
			case "dining_room":
				if (tavernConfig.DiningRoom != null)
				{
					tavernConfig.DiningRoom.RatingNeed = ratingNeed;
					tavernConfig.DiningRoom.CoinsNeed = coinsNeed;
					tavernConfig.DiningRoom.RatingAdd = ratingAdd;
				}
				break;
			case "doctor_room":
				if (tavernConfig.DoctorRoom != null)
				{
					tavernConfig.DoctorRoom.RatingNeed = ratingNeed;
					tavernConfig.DoctorRoom.CoinsNeed = coinsNeed;
					tavernConfig.DoctorRoom.RatingAdd = ratingAdd;
				}
				break;
			case "axe_throwing_room":
				if (tavernConfig.AxeThrowingRoom != null)
				{
					tavernConfig.AxeThrowingRoom.RatingNeed = ratingNeed;
					tavernConfig.AxeThrowingRoom.CoinsNeed = coinsNeed;
					tavernConfig.AxeThrowingRoom.RatingAdd = ratingAdd;
				}
				break;
			case "axe_throwing_room_2":
				if (tavernConfig.AxeThrowingRoom_2 != null)
				{
					tavernConfig.AxeThrowingRoom_2.RatingNeed = ratingNeed;
					tavernConfig.AxeThrowingRoom_2.CoinsNeed = coinsNeed;
					tavernConfig.AxeThrowingRoom_2.RatingAdd = ratingAdd;
				}
				break;
			case "axe_throwing_room_3":
				if (tavernConfig.AxeThrowingRoom_3 != null)
				{
					tavernConfig.AxeThrowingRoom_3.RatingNeed = ratingNeed;
					tavernConfig.AxeThrowingRoom_3.CoinsNeed = coinsNeed;
					tavernConfig.AxeThrowingRoom_3.RatingAdd = ratingAdd;
				}
				break;
			case "axe_throwing_room_4":
				if (tavernConfig.AxeThrowingRoom_4 != null)
				{
					tavernConfig.AxeThrowingRoom_4.RatingNeed = ratingNeed;
					tavernConfig.AxeThrowingRoom_4.CoinsNeed = coinsNeed;
					tavernConfig.AxeThrowingRoom_4.RatingAdd = ratingAdd;
				}
				break;
			case "bed_room":
				if (tavernConfig.Bedroom != null)
				{
					tavernConfig.Bedroom.RatingNeed = ratingNeed;
					tavernConfig.Bedroom.CoinsNeed = coinsNeed;
					tavernConfig.Bedroom.RatingAdd = ratingAdd;
				}
				break;
			case "bed_room_2":
				if (tavernConfig.Bedroom_2 != null)
				{
					tavernConfig.Bedroom_2.RatingNeed = ratingNeed;
					tavernConfig.Bedroom_2.CoinsNeed = coinsNeed;
					tavernConfig.Bedroom_2.RatingAdd = ratingAdd;
				}
				break;
			case "wizard_room":
				if (tavernConfig.WizardRoom != null)
				{
					tavernConfig.WizardRoom.RatingNeed = ratingNeed;
					tavernConfig.WizardRoom.CoinsNeed = coinsNeed;
					tavernConfig.WizardRoom.RatingAdd = ratingAdd;
				}
				break;
			}
		}
	}

	private void LoadHeroesConfig()
	{
		TextAsset configFile = _resourceLoader.GetConfigFile("Heroes/FemaleNames");
		TextAsset configFile2 = _resourceLoader.GetConfigFile("Heroes/MaleNames");
		string[,] array = CsvParser.SplitCsvGrid(configFile.text);
		string[,] array2 = CsvParser.SplitCsvGrid(configFile2.text);
		Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
		Dictionary<string, string[]> dictionary2 = new Dictionary<string, string[]>();
		for (int i = 0; i < array.GetLength(0); i++)
		{
			string text = array[i, 0];
			if (string.IsNullOrEmpty(text))
			{
				break;
			}
			List<string> list = new List<string>();
			for (int j = 1; j < array.GetLength(1); j++)
			{
				string text2 = array[i, j];
				if (string.IsNullOrEmpty(text2))
				{
					break;
				}
				list.Add(text2);
			}
			dictionary.Add(text, list.ToArray());
		}
		for (int k = 0; k < array2.GetLength(0); k++)
		{
			string text3 = array2[k, 0];
			if (string.IsNullOrEmpty(text3))
			{
				break;
			}
			List<string> list2 = new List<string>();
			for (int l = 1; l < array2.GetLength(1); l++)
			{
				string text4 = array2[k, l];
				if (string.IsNullOrEmpty(text4))
				{
					break;
				}
				list2.Add(text4);
			}
			dictionary2.Add(text3, list2.ToArray());
		}
		string[,] array3 = CsvParser.SplitCsvGrid(_resourceLoader.GetConfigFile("Heroes/Skills").text);
		Dictionary<string, HeroAbilityInfo> dictionary3 = new Dictionary<string, HeroAbilityInfo>();
		for (int m = 1; m < array3.GetLength(1); m++)
		{
			if (!string.IsNullOrEmpty(array3[0, m]))
			{
				string s = array3[0, m];
				string text5 = array3[1, m];
				string image = array3[2, m];
				string title = array3[3, m];
				string text6 = array3[4, m];
				string text7 = array3[5, m];
				string value = array3[6, m];
				HeroAbilityInfo heroAbilityInfo = new HeroAbilityInfo();
				heroAbilityInfo.Type = int.Parse(s);
				heroAbilityInfo.Id = text5;
				heroAbilityInfo.Image = image;
				heroAbilityInfo.Title = title;
				heroAbilityInfo.Text = text6;
				HeroAbilityInfo heroAbilityInfo2 = heroAbilityInfo;
				heroAbilityInfo2.HeroClass = text7 switch
				{
					"warrior" => HeroAbilityHeroClass.Knight, 
					"ranger" => HeroAbilityHeroClass.Ranger, 
					"saboteur" => HeroAbilityHeroClass.Saboteur, 
					"any" => HeroAbilityHeroClass.Any, 
					_ => throw new NotImplementedException(), 
				};
				heroAbilityInfo.Rarity = (HeroAbilityRarityType)Enum.Parse(typeof(HeroAbilityRarityType), value, ignoreCase: true);
				HeroAbilityInfo value2 = heroAbilityInfo;
				dictionary3.Add(text5, value2);
			}
		}
		_heroesConfig = new HeroesConfig
		{
			FemaleNames = dictionary,
			MaleNames = dictionary2,
			HeroAbilityInfos = dictionary3
		};
	}

	private void LoadItemsConfig()
	{
		Dictionary<string, GameItemInfo> dictionary = ParseItems("Items/Artefacts", typeIncluded: true);
		Dictionary<string, GameItemInfo> dictionary2 = ParseItems("Items/Warrior", typeIncluded: false);
		Dictionary<string, GameItemInfo> dictionary3 = ParseItems("Items/Ranger", typeIncluded: false);
		Dictionary<string, GameItemInfo> dictionary4 = ParseItems("Items/Saboteur", typeIncluded: false);
		Dictionary<string, GameItemInfo> equipmentItemInfos = new Dictionary<string, GameItemInfo>();
		dictionary2.ToList().ForEach((KeyValuePair<string, GameItemInfo> x) =>
		{
			equipmentItemInfos.Add(x.Key, x.Value);
		});
		dictionary3.ToList().ForEach((KeyValuePair<string, GameItemInfo> x) =>
		{
			equipmentItemInfos.Add(x.Key, x.Value);
		});
		dictionary4.ToList().ForEach((KeyValuePair<string, GameItemInfo> x) =>
		{
			equipmentItemInfos.Add(x.Key, x.Value);
		});
		Dictionary<string, GameItemInfo> allInfos = new Dictionary<string, GameItemInfo>();
		dictionary.ToList().ForEach((KeyValuePair<string, GameItemInfo> x) =>
		{
			allInfos.Add(x.Key, x.Value);
		});
		equipmentItemInfos.ToList().ForEach((KeyValuePair<string, GameItemInfo> x) =>
		{
			allInfos.Add(x.Key, x.Value);
		});
		_itemsConfig = new ItemsConfig
		{
			AllItemInfos = allInfos,
			ArtefactItemInfos = dictionary,
			EquipmentItemInfos = equipmentItemInfos,
			WarriorEquipmentItemInfos = dictionary2,
			RangerEquipmentItemInfos = dictionary3,
			SaboteurEquipmentItemInfos = dictionary4
		};
		Dictionary<string, GameItemInfo> ParseItems(string path, bool typeIncluded)
		{
			string[,] array = CsvParser.SplitCsvGrid(_resourceLoader.GetConfigFile(path).text);
			Dictionary<string, GameItemInfo> dictionary5 = new Dictionary<string, GameItemInfo>();
			for (int i = 1; i < array.GetLength(1); i++)
			{
				if (!string.IsNullOrEmpty(array[0, i]))
				{
					int num = 0;
					string s = "0";
					if (typeIncluded)
					{
						s = array[0, i];
						num = 1;
					}
					string text = array[num, i];
					if (!text.Contains("legs") && !text.Contains("hands"))
					{
						string image = array[num + 1, i];
						string title = array[num + 2, i];
						string text2 = array[num + 3, i];
						string text3 = array[num + 4, i];
						string value = array[num + 5, i];
						string s2 = array[num + 6, i];
						string s3 = array[num + 7, i];
						string value2 = array[num + 8, i];
						string text4 = array[num + 9, i];
						string text5 = array[num + 10, i];
						string text6 = array[num + 11, i];
						string text7 = array[num + 12, i];
						GameItemInfo gameItemInfo = new GameItemInfo
						{
							Type = int.Parse(s),
							Id = text,
							Image = image,
							Title = title,
							Text = text2
						};
						GameItemInfo gameItemInfo2 = gameItemInfo;
						gameItemInfo2.HeroClass = text3 switch
						{
							"warrior" => GameItemHeroClass.Knight, 
							"ranger" => GameItemHeroClass.Ranger, 
							"saboteur" => GameItemHeroClass.Saboteur, 
							"any" => GameItemHeroClass.Any, 
							_ => throw new NotImplementedException(), 
						};
						gameItemInfo.PartId = (GameItemPartId)Enum.Parse(typeof(GameItemPartId), value, ignoreCase: true);
						gameItemInfo.Level = int.Parse(s2);
						gameItemInfo.SubLevel = int.Parse(s3);
						gameItemInfo.Rarity = (GameItemRarity)Enum.Parse(typeof(GameItemRarity), value2, ignoreCase: true);
						gameItemInfo.Power = ((!string.IsNullOrEmpty(text4)) ? int.Parse(text4) : 0);
						gameItemInfo.SkillsCommon = ((!string.IsNullOrEmpty(text5)) ? int.Parse(text5) : 0);
						gameItemInfo.SkillsRare = ((!string.IsNullOrEmpty(text6)) ? int.Parse(text6) : 0);
						gameItemInfo.SkillsLegendary = ((!string.IsNullOrEmpty(text7)) ? int.Parse(text7) : 0);
						GameItemInfo value3 = gameItemInfo;
						dictionary5.Add(text, value3);
					}
				}
			}
			return dictionary5;
		}
	}

	private void LoadMetaGameConfig()
	{
		_metaGameConfig = new MetaGameConfig();
	}

	private DiningRoomConfig TryLoadDiningRoomConfig(int tavernNumber)
	{
		string path = string.Format("Tavern{0:00}/DiningRoom_{1}", tavernNumber, "Foods");
		string path2 = string.Format("Tavern{0:00}/DiningRoom_{1}", tavernNumber, "Speed");
		string path3 = string.Format("Tavern{0:00}/DiningRoom_{1}", tavernNumber, "Place");
		string path4 = string.Format("Tavern{0:00}/DiningRoom_{1}", tavernNumber, "Queue");
		TextAsset configFile = _resourceLoader.GetConfigFile(path);
		TextAsset configFile2 = _resourceLoader.GetConfigFile(path2);
		TextAsset configFile3 = _resourceLoader.GetConfigFile(path3);
		TextAsset configFile4 = _resourceLoader.GetConfigFile(path4);
		if (configFile == null || configFile2 == null || configFile3 == null || configFile4 == null)
		{
			return null;
		}
		string[,] array = CsvParser.SplitCsvGrid(configFile.text);
		string[,] array2 = CsvParser.SplitCsvGrid(configFile2.text);
		string[,] array3 = CsvParser.SplitCsvGrid(configFile3.text);
		string[,] array4 = CsvParser.SplitCsvGrid(configFile4.text);
		List<DiningRoomConfig.Food> list = new List<DiningRoomConfig.Food>();
		List<DiningRoomConfig.Speed> list2 = new List<DiningRoomConfig.Speed>();
		List<DiningRoomConfig.Place> list3 = new List<DiningRoomConfig.Place>();
		List<DiningRoomConfig.QueuePlace> list4 = new List<DiningRoomConfig.QueuePlace>();
		for (int i = 1; i < array.GetLength(1); i++)
		{
			if (!string.IsNullOrEmpty(array[0, i]))
			{
				string id = array[0, i];
				int length = id.LastIndexOf("_");
				id = id.Substring(0, length);
				DiningRoomConfig.Food food = list.FirstOrDefault((DiningRoomConfig.Food x) => x.Id == id);
				if (food == null)
				{
					food = new DiningRoomConfig.Food();
					food.Id = id;
					food.RatingNeed = new List<BigInteger>();
					food.CoinsNeed = new List<BigInteger>();
					food.RatingAdd = new List<BigInteger>();
					food.Profit = new List<BigInteger>();
					list.Add(food);
				}
				BigInteger item = BigInteger.Parse(array[1, i], CultureInfo.InvariantCulture);
				BigInteger item2 = BigInteger.Parse(array[2, i], CultureInfo.InvariantCulture);
				BigInteger item3 = BigInteger.Parse(array[3, i], CultureInfo.InvariantCulture);
				BigInteger item4 = rewardMultiplier * BigInteger.Parse(array[4, i], CultureInfo.InvariantCulture);
				food.RatingNeed.Add(item);
				food.CoinsNeed.Add(item2);
				food.RatingAdd.Add(item3);
				food.Profit.Add(item4);
			}
		}
		for (int num = 1; num < array2.GetLength(1) && !string.IsNullOrEmpty(array2[0, num]); num++)
		{
			int level = int.Parse(array2[0, num], CultureInfo.InvariantCulture);
			BigInteger ratingNeed = BigInteger.Parse(array2[1, num], CultureInfo.InvariantCulture);
			BigInteger coinsNeed = BigInteger.Parse(array2[2, num], CultureInfo.InvariantCulture);
			BigInteger ratingAdd = BigInteger.Parse(array2[3, num], CultureInfo.InvariantCulture);
			float sec = float.Parse(array2[4, num], CultureInfo.InvariantCulture);
			DiningRoomConfig.Speed speed = new DiningRoomConfig.Speed();
			speed.Level = level;
			speed.RatingNeed = ratingNeed;
			speed.CoinsNeed = coinsNeed;
			speed.RatingAdd = ratingAdd;
			speed.Sec = sec;
			list2.Add(speed);
		}
		for (int num2 = 1; num2 < array3.GetLength(1) && !string.IsNullOrEmpty(array3[0, num2]); num2++)
		{
			int chair = int.Parse(array3[0, num2], CultureInfo.InvariantCulture);
			BigInteger ratingNeed2 = BigInteger.Parse(array3[1, num2], CultureInfo.InvariantCulture);
			BigInteger coinsNeed2 = BigInteger.Parse(array3[2, num2], CultureInfo.InvariantCulture);
			BigInteger ratingAdd2 = BigInteger.Parse(array3[3, num2], CultureInfo.InvariantCulture);
			DiningRoomConfig.Place place = new DiningRoomConfig.Place();
			place.Chair = chair;
			place.RatingNeed = ratingNeed2;
			place.CoinsNeed = coinsNeed2;
			place.RatingAdd = ratingAdd2;
			list3.Add(place);
		}
		for (int num3 = 1; num3 < array4.GetLength(1) && !string.IsNullOrEmpty(array4[0, num3]); num3++)
		{
			int place2 = int.Parse(array4[0, num3], CultureInfo.InvariantCulture);
			BigInteger ratingNeed3 = BigInteger.Parse(array4[1, num3], CultureInfo.InvariantCulture);
			BigInteger coinsNeed3 = BigInteger.Parse(array4[2, num3], CultureInfo.InvariantCulture);
			BigInteger ratingAdd3 = BigInteger.Parse(array4[3, num3], CultureInfo.InvariantCulture);
			DiningRoomConfig.QueuePlace queuePlace = new DiningRoomConfig.QueuePlace();
			queuePlace.Place = place2;
			queuePlace.RatingNeed = ratingNeed3;
			queuePlace.CoinsNeed = coinsNeed3;
			queuePlace.RatingAdd = ratingAdd3;
			list4.Add(queuePlace);
		}
		return new DiningRoomConfig(list, list2, list3, list4);
	}

	private BedroomConfig TryLoadBedroomConfig(int tavernNumber, int roomNumber)
	{
		string text = string.Format("Tavern{0:00}/Bedroom_{1}", tavernNumber, "Furniture");
		string text2 = string.Format("Tavern{0:00}/Bedroom_{1}", tavernNumber, "Speed");
		string text3 = string.Format("Tavern{0:00}/Bedroom_{1}", tavernNumber, "Place");
		string text4 = string.Format("Tavern{0:00}/Bedroom_{1}", tavernNumber, "Queue");
		if (roomNumber > 1)
		{
			text = text + "_" + roomNumber;
			text2 = text2 + "_" + roomNumber;
			text3 = text3 + "_" + roomNumber;
			text4 = text4 + "_" + roomNumber;
		}
		TextAsset configFile = _resourceLoader.GetConfigFile(text);
		TextAsset configFile2 = _resourceLoader.GetConfigFile(text2);
		TextAsset configFile3 = _resourceLoader.GetConfigFile(text3);
		TextAsset configFile4 = _resourceLoader.GetConfigFile(text4);
		if (configFile == null || configFile2 == null || configFile3 == null || configFile4 == null)
		{
			return null;
		}
		string[,] array = CsvParser.SplitCsvGrid(configFile.text);
		string[,] array2 = CsvParser.SplitCsvGrid(configFile2.text);
		string[,] array3 = CsvParser.SplitCsvGrid(configFile3.text);
		string[,] array4 = CsvParser.SplitCsvGrid(configFile4.text);
		List<BedroomConfig.Furniture> list = new List<BedroomConfig.Furniture>();
		List<BedroomConfig.Speed> list2 = new List<BedroomConfig.Speed>();
		List<BedroomConfig.Place> list3 = new List<BedroomConfig.Place>();
		List<BedroomConfig.QueuePlace> list4 = new List<BedroomConfig.QueuePlace>();
		for (int i = 1; i < array.GetLength(1); i++)
		{
			if (!string.IsNullOrEmpty(array[0, i]))
			{
				string id = array[0, i];
				int length = id.LastIndexOf("_");
				id = id.Substring(0, length);
				BedroomConfig.Furniture furniture = list.FirstOrDefault((BedroomConfig.Furniture x) => x.Id == id);
				if (furniture == null)
				{
					furniture = new BedroomConfig.Furniture();
					furniture.Id = id;
					furniture.RatingNeed = new List<BigInteger>();
					furniture.CoinsNeed = new List<BigInteger>();
					furniture.RatingAdd = new List<BigInteger>();
					furniture.Profit = new List<BigInteger>();
					list.Add(furniture);
				}
				BigInteger item = BigInteger.Parse(array[1, i], CultureInfo.InvariantCulture);
				BigInteger item2 = BigInteger.Parse(array[2, i], CultureInfo.InvariantCulture);
				BigInteger item3 = BigInteger.Parse(array[3, i], CultureInfo.InvariantCulture);
				BigInteger item4 = rewardMultiplier * BigInteger.Parse(array[4, i], CultureInfo.InvariantCulture);
				furniture.RatingNeed.Add(item);
				furniture.CoinsNeed.Add(item2);
				furniture.RatingAdd.Add(item3);
				furniture.Profit.Add(item4);
			}
		}
		for (int num = 1; num < array2.GetLength(1) && !string.IsNullOrEmpty(array2[0, num]); num++)
		{
			int level = int.Parse(array2[0, num], CultureInfo.InvariantCulture);
			BigInteger ratingNeed = BigInteger.Parse(array2[1, num], CultureInfo.InvariantCulture);
			BigInteger coinsNeed = BigInteger.Parse(array2[2, num], CultureInfo.InvariantCulture);
			BigInteger ratingAdd = BigInteger.Parse(array2[3, num], CultureInfo.InvariantCulture);
			float sec = float.Parse(array2[4, num], CultureInfo.InvariantCulture);
			BedroomConfig.Speed speed = new BedroomConfig.Speed();
			speed.Level = level;
			speed.RatingNeed = ratingNeed;
			speed.CoinsNeed = coinsNeed;
			speed.RatingAdd = ratingAdd;
			speed.Sec = sec;
			list2.Add(speed);
		}
		for (int num2 = 1; num2 < array3.GetLength(1) && !string.IsNullOrEmpty(array3[0, num2]); num2++)
		{
			int chair = int.Parse(array3[0, num2], CultureInfo.InvariantCulture);
			BigInteger ratingNeed2 = BigInteger.Parse(array3[1, num2], CultureInfo.InvariantCulture);
			BigInteger coinsNeed2 = BigInteger.Parse(array3[2, num2], CultureInfo.InvariantCulture);
			BigInteger ratingAdd2 = BigInteger.Parse(array3[3, num2], CultureInfo.InvariantCulture);
			BedroomConfig.Place place = new BedroomConfig.Place();
			place.Chair = chair;
			place.RatingNeed = ratingNeed2;
			place.CoinsNeed = coinsNeed2;
			place.RatingAdd = ratingAdd2;
			list3.Add(place);
		}
		for (int num3 = 1; num3 < array4.GetLength(1) && !string.IsNullOrEmpty(array4[0, num3]); num3++)
		{
			int place2 = int.Parse(array4[0, num3], CultureInfo.InvariantCulture);
			BigInteger ratingNeed3 = BigInteger.Parse(array4[1, num3], CultureInfo.InvariantCulture);
			BigInteger coinsNeed3 = BigInteger.Parse(array4[2, num3], CultureInfo.InvariantCulture);
			BigInteger ratingAdd3 = BigInteger.Parse(array4[3, num3], CultureInfo.InvariantCulture);
			BedroomConfig.QueuePlace queuePlace = new BedroomConfig.QueuePlace();
			queuePlace.Place = place2;
			queuePlace.RatingNeed = ratingNeed3;
			queuePlace.CoinsNeed = coinsNeed3;
			queuePlace.RatingAdd = ratingAdd3;
			list4.Add(queuePlace);
		}
		return new BedroomConfig(list, list2, list3, list4);
	}

	private DoctorRoomConfig TryLoadDoctorRoomConfig(int tavernNumber, string path)
	{
		string path2 = string.Format(path, tavernNumber, "Mixtures");
		string path3 = string.Format(path, tavernNumber, "Speed");
		string path4 = string.Format(path, tavernNumber, "Place");
		string path5 = string.Format(path, tavernNumber, "Queue");
		TextAsset configFile = _resourceLoader.GetConfigFile(path2);
		TextAsset configFile2 = _resourceLoader.GetConfigFile(path3);
		TextAsset configFile3 = _resourceLoader.GetConfigFile(path4);
		TextAsset configFile4 = _resourceLoader.GetConfigFile(path5);
		if (configFile == null || configFile2 == null || configFile3 == null || configFile4 == null)
		{
			return null;
		}
		string[,] array = CsvParser.SplitCsvGrid(configFile.text);
		string[,] array2 = CsvParser.SplitCsvGrid(configFile2.text);
		string[,] array3 = CsvParser.SplitCsvGrid(configFile3.text);
		string[,] array4 = CsvParser.SplitCsvGrid(configFile4.text);
		List<DoctorRoomConfig.Mixture> list = new List<DoctorRoomConfig.Mixture>();
		List<DoctorRoomConfig.Speed> list2 = new List<DoctorRoomConfig.Speed>();
		List<DoctorRoomConfig.Place> list3 = new List<DoctorRoomConfig.Place>();
		List<DoctorRoomConfig.QueuePlace> list4 = new List<DoctorRoomConfig.QueuePlace>();
		for (int i = 1; i < array.GetLength(1); i++)
		{
			if (!string.IsNullOrEmpty(array[0, i]))
			{
				string id = array[0, i];
				int length = id.LastIndexOf("_");
				id = id.Substring(0, length);
				DoctorRoomConfig.Mixture mixture = list.FirstOrDefault((DoctorRoomConfig.Mixture x) => x.Id == id);
				if (mixture == null)
				{
					mixture = new DoctorRoomConfig.Mixture();
					mixture.Id = id;
					mixture.RatingNeed = new List<BigInteger>();
					mixture.CoinsNeed = new List<BigInteger>();
					mixture.RatingAdd = new List<BigInteger>();
					mixture.Profit = new List<BigInteger>();
					list.Add(mixture);
				}
				BigInteger item = BigInteger.Parse(array[1, i], CultureInfo.InvariantCulture);
				BigInteger item2 = BigInteger.Parse(array[2, i], CultureInfo.InvariantCulture);
				BigInteger item3 = BigInteger.Parse(array[3, i], CultureInfo.InvariantCulture);
				BigInteger item4 = rewardMultiplier * BigInteger.Parse(array[4, i], CultureInfo.InvariantCulture);
				mixture.RatingNeed.Add(item);
				mixture.CoinsNeed.Add(item2);
				mixture.RatingAdd.Add(item3);
				mixture.Profit.Add(item4);
			}
		}
		for (int num = 1; num < array2.GetLength(1) && !string.IsNullOrEmpty(array2[0, num]); num++)
		{
			int level = int.Parse(array2[0, num], CultureInfo.InvariantCulture);
			BigInteger ratingNeed = BigInteger.Parse(array2[1, num], CultureInfo.InvariantCulture);
			BigInteger coinsNeed = BigInteger.Parse(array2[2, num], CultureInfo.InvariantCulture);
			BigInteger ratingAdd = BigInteger.Parse(array2[3, num], CultureInfo.InvariantCulture);
			float sec = float.Parse(array2[4, num], CultureInfo.InvariantCulture);
			DoctorRoomConfig.Speed speed = new DoctorRoomConfig.Speed();
			speed.Level = level;
			speed.RatingNeed = ratingNeed;
			speed.CoinsNeed = coinsNeed;
			speed.RatingAdd = ratingAdd;
			speed.Sec = sec;
			list2.Add(speed);
		}
		for (int num2 = 1; num2 < array3.GetLength(1) && !string.IsNullOrEmpty(array3[0, num2]); num2++)
		{
			int chair = int.Parse(array3[0, num2], CultureInfo.InvariantCulture);
			BigInteger ratingNeed2 = BigInteger.Parse(array3[1, num2], CultureInfo.InvariantCulture);
			BigInteger coinsNeed2 = BigInteger.Parse(array3[2, num2], CultureInfo.InvariantCulture);
			BigInteger ratingAdd2 = BigInteger.Parse(array3[3, num2], CultureInfo.InvariantCulture);
			DoctorRoomConfig.Place place = new DoctorRoomConfig.Place();
			place.Chair = chair;
			place.RatingNeed = ratingNeed2;
			place.CoinsNeed = coinsNeed2;
			place.RatingAdd = ratingAdd2;
			list3.Add(place);
		}
		for (int num3 = 1; num3 < array4.GetLength(1) && !string.IsNullOrEmpty(array4[0, num3]); num3++)
		{
			int place2 = int.Parse(array4[0, num3], CultureInfo.InvariantCulture);
			BigInteger ratingNeed3 = BigInteger.Parse(array4[1, num3], CultureInfo.InvariantCulture);
			BigInteger coinsNeed3 = BigInteger.Parse(array4[2, num3], CultureInfo.InvariantCulture);
			BigInteger ratingAdd3 = BigInteger.Parse(array4[3, num3], CultureInfo.InvariantCulture);
			DoctorRoomConfig.QueuePlace queuePlace = new DoctorRoomConfig.QueuePlace();
			queuePlace.Place = place2;
			queuePlace.RatingNeed = ratingNeed3;
			queuePlace.CoinsNeed = coinsNeed3;
			queuePlace.RatingAdd = ratingAdd3;
			list4.Add(queuePlace);
		}
		return new DoctorRoomConfig(list, list2, list3, list4);
	}

	private AxeThrowingRoomConfig TryLoadAxThrowingRoomConfig(int tavernNumber, int roomNumber)
	{
		string text = string.Format("Tavern{0:00}/AxThrowingRoom_{1}", tavernNumber, "Price");
		string text2 = string.Format("Tavern{0:00}/AxThrowingRoom_{1}", tavernNumber, "Speed");
		string text3 = string.Format("Tavern{0:00}/AxThrowingRoom_{1}", tavernNumber, "Place");
		string text4 = string.Format("Tavern{0:00}/AxThrowingRoom_{1}", tavernNumber, "Queue");
		if (roomNumber > 1)
		{
			text = text + "_" + roomNumber;
			text2 = text2 + "_" + roomNumber;
			text3 = text3 + "_" + roomNumber;
			text4 = text4 + "_" + roomNumber;
		}
		TextAsset configFile = _resourceLoader.GetConfigFile(text);
		TextAsset configFile2 = _resourceLoader.GetConfigFile(text2);
		TextAsset configFile3 = _resourceLoader.GetConfigFile(text3);
		TextAsset configFile4 = _resourceLoader.GetConfigFile(text4);
		if (configFile == null || configFile2 == null || configFile3 == null || configFile4 == null)
		{
			return null;
		}
		string[,] array = CsvParser.SplitCsvGrid(configFile.text);
		string[,] array2 = CsvParser.SplitCsvGrid(configFile2.text);
		string[,] array3 = CsvParser.SplitCsvGrid(configFile3.text);
		string[,] array4 = CsvParser.SplitCsvGrid(configFile4.text);
		List<AxeThrowingRoomConfig.Price> list = new List<AxeThrowingRoomConfig.Price>();
		List<AxeThrowingRoomConfig.Speed> list2 = new List<AxeThrowingRoomConfig.Speed>();
		List<AxeThrowingRoomConfig.Place> list3 = new List<AxeThrowingRoomConfig.Place>();
		List<AxeThrowingRoomConfig.QueuePlace> list4 = new List<AxeThrowingRoomConfig.QueuePlace>();
		for (int i = 1; i < array.GetLength(1) && !string.IsNullOrEmpty(array[0, i]); i++)
		{
			int level = int.Parse(array[0, i], CultureInfo.InvariantCulture);
			BigInteger ratingNeed = BigInteger.Parse(array[1, i], CultureInfo.InvariantCulture);
			BigInteger coinsNeed = BigInteger.Parse(array[2, i], CultureInfo.InvariantCulture);
			BigInteger ratingAdd = BigInteger.Parse(array[3, i], CultureInfo.InvariantCulture);
			BigInteger profit = rewardMultiplier * BigInteger.Parse(array[4, i], CultureInfo.InvariantCulture);
			AxeThrowingRoomConfig.Price price = new AxeThrowingRoomConfig.Price();
			price.Level = level;
			price.RatingNeed = ratingNeed;
			price.CoinsNeed = coinsNeed;
			price.RatingAdd = ratingAdd;
			price.Profit = profit;
			list.Add(price);
		}
		for (int j = 1; j < array2.GetLength(1) && !string.IsNullOrEmpty(array2[0, j]); j++)
		{
			int level2 = int.Parse(array2[0, j], CultureInfo.InvariantCulture);
			BigInteger ratingNeed2 = BigInteger.Parse(array2[1, j], CultureInfo.InvariantCulture);
			BigInteger coinsNeed2 = BigInteger.Parse(array2[2, j], CultureInfo.InvariantCulture);
			BigInteger ratingAdd2 = BigInteger.Parse(array2[3, j], CultureInfo.InvariantCulture);
			float sec = float.Parse(array2[4, j], CultureInfo.InvariantCulture);
			AxeThrowingRoomConfig.Speed speed = new AxeThrowingRoomConfig.Speed();
			speed.Level = level2;
			speed.RatingNeed = ratingNeed2;
			speed.CoinsNeed = coinsNeed2;
			speed.RatingAdd = ratingAdd2;
			speed.Sec = sec;
			list2.Add(speed);
		}
		for (int k = 1; k < array3.GetLength(1) && !string.IsNullOrEmpty(array3[0, k]); k++)
		{
			int chair = int.Parse(array3[0, k], CultureInfo.InvariantCulture);
			BigInteger ratingNeed3 = BigInteger.Parse(array3[1, k], CultureInfo.InvariantCulture);
			BigInteger coinsNeed3 = BigInteger.Parse(array3[2, k], CultureInfo.InvariantCulture);
			BigInteger ratingAdd3 = BigInteger.Parse(array3[3, k], CultureInfo.InvariantCulture);
			AxeThrowingRoomConfig.Place place = new AxeThrowingRoomConfig.Place();
			place.Chair = chair;
			place.RatingNeed = ratingNeed3;
			place.CoinsNeed = coinsNeed3;
			place.RatingAdd = ratingAdd3;
			list3.Add(place);
		}
		for (int l = 1; l < array4.GetLength(1) && !string.IsNullOrEmpty(array4[0, l]); l++)
		{
			int place2 = int.Parse(array4[0, l], CultureInfo.InvariantCulture);
			BigInteger ratingNeed4 = BigInteger.Parse(array4[1, l], CultureInfo.InvariantCulture);
			BigInteger coinsNeed4 = BigInteger.Parse(array4[2, l], CultureInfo.InvariantCulture);
			BigInteger ratingAdd4 = BigInteger.Parse(array4[3, l], CultureInfo.InvariantCulture);
			AxeThrowingRoomConfig.QueuePlace queuePlace = new AxeThrowingRoomConfig.QueuePlace();
			queuePlace.Place = place2;
			queuePlace.RatingNeed = ratingNeed4;
			queuePlace.CoinsNeed = coinsNeed4;
			queuePlace.RatingAdd = ratingAdd4;
			list4.Add(queuePlace);
		}
		return new AxeThrowingRoomConfig(list, list2, list3, list4);
	}

	private BarRoomConfig TryLoadBarRoomConfig(int tavernNumber)
	{
		string path = string.Format("Tavern{0:00}/BarRoom_{1}", tavernNumber, "Drinks");
		string path2 = string.Format("Tavern{0:00}/BarRoom_{1}", tavernNumber, "Speed");
		string path3 = string.Format("Tavern{0:00}/BarRoom_{1}", tavernNumber, "Place");
		string path4 = string.Format("Tavern{0:00}/BarRoom_{1}", tavernNumber, "Queue");
		TextAsset configFile = _resourceLoader.GetConfigFile(path);
		TextAsset configFile2 = _resourceLoader.GetConfigFile(path2);
		TextAsset configFile3 = _resourceLoader.GetConfigFile(path3);
		TextAsset configFile4 = _resourceLoader.GetConfigFile(path4);
		if (configFile == null || configFile2 == null || configFile3 == null || configFile4 == null)
		{
			return null;
		}
		string[,] array = CsvParser.SplitCsvGrid(configFile.text);
		string[,] array2 = CsvParser.SplitCsvGrid(configFile2.text);
		string[,] array3 = CsvParser.SplitCsvGrid(configFile3.text);
		string[,] array4 = CsvParser.SplitCsvGrid(configFile4.text);
		List<BarRoomConfig.Drink> list = new List<BarRoomConfig.Drink>();
		List<BarRoomConfig.Speed> list2 = new List<BarRoomConfig.Speed>();
		List<BarRoomConfig.Place> list3 = new List<BarRoomConfig.Place>();
		List<BarRoomConfig.QueuePlace> list4 = new List<BarRoomConfig.QueuePlace>();
		for (int i = 1; i < array.GetLength(1); i++)
		{
			if (!string.IsNullOrEmpty(array[0, i]))
			{
				string id = array[0, i];
				int length = id.LastIndexOf("_");
				id = id.Substring(0, length);
				BarRoomConfig.Drink drink = list.FirstOrDefault((BarRoomConfig.Drink x) => x.Id == id);
				if (drink == null)
				{
					drink = new BarRoomConfig.Drink();
					drink.Id = id;
					drink.RatingNeed = new List<BigInteger>();
					drink.CoinsNeed = new List<BigInteger>();
					drink.RatingAdd = new List<BigInteger>();
					drink.Profit = new List<BigInteger>();
					list.Add(drink);
				}
				BigInteger item = BigInteger.Parse(array[1, i], CultureInfo.InvariantCulture);
				BigInteger item2 = BigInteger.Parse(array[2, i], CultureInfo.InvariantCulture);
				BigInteger item3 = BigInteger.Parse(array[3, i], CultureInfo.InvariantCulture);
				BigInteger item4 = rewardMultiplier * BigInteger.Parse(array[4, i], CultureInfo.InvariantCulture);
				drink.RatingNeed.Add(item);
				drink.CoinsNeed.Add(item2);
				drink.RatingAdd.Add(item3);
				drink.Profit.Add(item4);
			}
		}
		for (int num = 1; num < array2.GetLength(1) && !string.IsNullOrEmpty(array2[0, num]); num++)
		{
			int level = int.Parse(array2[0, num], CultureInfo.InvariantCulture);
			BigInteger ratingNeed = BigInteger.Parse(array2[1, num], CultureInfo.InvariantCulture);
			BigInteger coinsNeed = BigInteger.Parse(array2[2, num], CultureInfo.InvariantCulture);
			BigInteger ratingAdd = BigInteger.Parse(array2[3, num], CultureInfo.InvariantCulture);
			float sec = float.Parse(array2[4, num], CultureInfo.InvariantCulture);
			BarRoomConfig.Speed speed = new BarRoomConfig.Speed();
			speed.Level = level;
			speed.RatingNeed = ratingNeed;
			speed.CoinsNeed = coinsNeed;
			speed.RatingAdd = ratingAdd;
			speed.Sec = sec;
			list2.Add(speed);
		}
		for (int num2 = 1; num2 < array3.GetLength(1) && !string.IsNullOrEmpty(array3[0, num2]); num2++)
		{
			int chair = int.Parse(array3[0, num2], CultureInfo.InvariantCulture);
			BigInteger ratingNeed2 = BigInteger.Parse(array3[1, num2], CultureInfo.InvariantCulture);
			BigInteger coinsNeed2 = BigInteger.Parse(array3[2, num2], CultureInfo.InvariantCulture);
			BigInteger ratingAdd2 = BigInteger.Parse(array3[3, num2], CultureInfo.InvariantCulture);
			BarRoomConfig.Place place = new BarRoomConfig.Place();
			place.Chair = chair;
			place.RatingNeed = ratingNeed2;
			place.CoinsNeed = coinsNeed2;
			place.RatingAdd = ratingAdd2;
			list3.Add(place);
		}
		for (int num3 = 1; num3 < array4.GetLength(1) && !string.IsNullOrEmpty(array4[0, num3]); num3++)
		{
			int place2 = int.Parse(array4[0, num3], CultureInfo.InvariantCulture);
			BigInteger ratingNeed3 = BigInteger.Parse(array4[1, num3], CultureInfo.InvariantCulture);
			BigInteger coinsNeed3 = BigInteger.Parse(array4[2, num3], CultureInfo.InvariantCulture);
			BigInteger ratingAdd3 = BigInteger.Parse(array4[3, num3], CultureInfo.InvariantCulture);
			BarRoomConfig.QueuePlace queuePlace = new BarRoomConfig.QueuePlace();
			queuePlace.Place = place2;
			queuePlace.RatingNeed = ratingNeed3;
			queuePlace.CoinsNeed = coinsNeed3;
			queuePlace.RatingAdd = ratingAdd3;
			list4.Add(queuePlace);
		}
		return new BarRoomConfig(list, list2, list3, list4);
	}

	private QuestRoomConfig TryLoadQuestRoomConfig(int tavernNumber)
	{
		string path = string.Format("Tavern{0:00}/QuestRoom_{1}", tavernNumber, "Speed");
		string path2 = string.Format("Tavern{0:00}/QuestRoom_{1}", tavernNumber, "Place");
		string path3 = string.Format("Tavern{0:00}/QuestRoom_{1}", tavernNumber, "Queue");
		TextAsset configFile = _resourceLoader.GetConfigFile(path);
		TextAsset configFile2 = _resourceLoader.GetConfigFile(path2);
		TextAsset configFile3 = _resourceLoader.GetConfigFile(path3);
		if (configFile == null || configFile2 == null || configFile3 == null)
		{
			return null;
		}
		string[,] array = CsvParser.SplitCsvGrid(configFile.text);
		string[,] array2 = CsvParser.SplitCsvGrid(configFile2.text);
		string[,] array3 = CsvParser.SplitCsvGrid(configFile3.text);
		List<QuestRoomConfig.Speed> list = new List<QuestRoomConfig.Speed>();
		List<QuestRoomConfig.Place> list2 = new List<QuestRoomConfig.Place>();
		List<QuestRoomConfig.QueuePlace> list3 = new List<QuestRoomConfig.QueuePlace>();
		for (int i = 1; i < array.GetLength(1) && !string.IsNullOrEmpty(array[0, i]); i++)
		{
			int level = int.Parse(array[0, i], CultureInfo.InvariantCulture);
			BigInteger ratingNeed = BigInteger.Parse(array[1, i], CultureInfo.InvariantCulture);
			BigInteger coinsNeed = BigInteger.Parse(array[2, i], CultureInfo.InvariantCulture);
			BigInteger ratingAdd = BigInteger.Parse(array[3, i], CultureInfo.InvariantCulture);
			float sec = float.Parse(array[4, i], CultureInfo.InvariantCulture);
			QuestRoomConfig.Speed speed = new QuestRoomConfig.Speed();
			speed.Level = level;
			speed.RatingNeed = ratingNeed;
			speed.CoinsNeed = coinsNeed;
			speed.RatingAdd = ratingAdd;
			speed.Sec = sec;
			list.Add(speed);
		}
		for (int j = 1; j < array2.GetLength(1) && !string.IsNullOrEmpty(array2[0, j]); j++)
		{
			int chair = int.Parse(array2[0, j], CultureInfo.InvariantCulture);
			BigInteger ratingNeed2 = BigInteger.Parse(array2[1, j], CultureInfo.InvariantCulture);
			BigInteger coinsNeed2 = BigInteger.Parse(array2[2, j], CultureInfo.InvariantCulture);
			BigInteger ratingAdd2 = BigInteger.Parse(array2[3, j], CultureInfo.InvariantCulture);
			QuestRoomConfig.Place place = new QuestRoomConfig.Place();
			place.Chair = chair;
			place.RatingNeed = ratingNeed2;
			place.CoinsNeed = coinsNeed2;
			place.RatingAdd = ratingAdd2;
			list2.Add(place);
		}
		for (int k = 1; k < array3.GetLength(1) && !string.IsNullOrEmpty(array3[0, k]); k++)
		{
			int place2 = int.Parse(array3[0, k], CultureInfo.InvariantCulture);
			BigInteger ratingNeed3 = BigInteger.Parse(array3[1, k], CultureInfo.InvariantCulture);
			BigInteger coinsNeed3 = BigInteger.Parse(array3[2, k], CultureInfo.InvariantCulture);
			BigInteger ratingAdd3 = BigInteger.Parse(array3[3, k], CultureInfo.InvariantCulture);
			QuestRoomConfig.QueuePlace queuePlace = new QuestRoomConfig.QueuePlace();
			queuePlace.Place = place2;
			queuePlace.RatingNeed = ratingNeed3;
			queuePlace.CoinsNeed = coinsNeed3;
			queuePlace.RatingAdd = ratingAdd3;
			list3.Add(queuePlace);
		}
		return new QuestRoomConfig(list, list2, list3);
	}

	private TavernQuestsConfig LoadTavernQuestsConfig(int tavernNumber)
	{
		string path = $"Tavern{tavernNumber:00}/TavernQuests";
		string[,] array = CsvParser.SplitCsvGrid(_resourceLoader.GetConfigFile(path).text);
		List<QuestConfig> list = new List<QuestConfig>();
		for (int i = 1; i < array.GetLength(1); i++)
		{
			if (!string.IsNullOrEmpty(array[0, i]))
			{
				string image = array[0, i];
				string title = array[1, i];
				string text = array[2, i];
				string text2 = array[3, i];
				int difficulty = int.Parse(array[4, i], CultureInfo.InvariantCulture);
				list.Add(new QuestConfig
				{
					Image = image,
					Title = title,
					Text = text,
					Class = ConvertClass(text2),
					Difficulty = difficulty
				});
			}
		}
		return new TavernQuestsConfig
		{
			Quests = list.ToArray()
		};
		static QuestHeroClass ConvertClass(string @class)
		{
			return @class.ToLower().Trim() switch
			{
				"warrior" => QuestHeroClass.Knight, 
				"ranger" => QuestHeroClass.Ranger, 
				"saboteur" => QuestHeroClass.Saboteur, 
				"any" => QuestHeroClass.All, 
				_ => throw new ArgumentOutOfRangeException("QuestHeroClass", @class.ToLower().Trim(), null), 
			};
		}
	}

	private TavernMetaQuestsConfig LoadTavernMetaQuestsConfig(int tavernNumber)
	{
		string path = $"Tavern{tavernNumber:00}/TavernMetaQuests";
		string[,] array = CsvParser.SplitCsvGrid(_resourceLoader.GetConfigFile(path).text);
		Dictionary<string, MetaQuestConfig> dictionary = new Dictionary<string, MetaQuestConfig>();
		for (int i = 1; i < array.GetLength(1); i++)
		{
			if (!string.IsNullOrEmpty(array[0, i]))
			{
				string s = array[0, i];
				string text = array[1, i];
				string image = array[2, i];
				string title = array[3, i];
				string text2 = array[4, i];
				string text3 = array[5, i];
				string s2 = array[6, i];
				string artefact = array[7, i];
				string skillCommon = array[8, i];
				string skillRare = array[9, i];
				string skillLegendary = array[10, i];
				MetaQuestConfig metaQuestConfig = new MetaQuestConfig();
				metaQuestConfig.Type = int.Parse(s);
				metaQuestConfig.Id = text;
				metaQuestConfig.Image = image;
				metaQuestConfig.Title = title;
				metaQuestConfig.Text = text2;
				MetaQuestConfig metaQuestConfig2 = metaQuestConfig;
				metaQuestConfig2.HeroClass = text3 switch
				{
					"warrior" => QuestHeroClass.Knight, 
					"ranger" => QuestHeroClass.Ranger, 
					"saboteur" => QuestHeroClass.Saboteur, 
					"any" => QuestHeroClass.All, 
					_ => throw new NotImplementedException(), 
				};
				metaQuestConfig.Difficulty = int.Parse(s2);
				metaQuestConfig.Artefact = artefact;
				metaQuestConfig.SkillCommon = skillCommon;
				metaQuestConfig.SkillRare = skillRare;
				metaQuestConfig.SkillLegendary = skillLegendary;
				MetaQuestConfig value = metaQuestConfig;
				dictionary.Add(text, value);
			}
		}
		return new TavernMetaQuestsConfig
		{
			MetaQuests = dictionary
		};
	}

	private TavernTasksConfig LoadTavernTasksConfig(int tavernNumber)
	{
		string path = $"Tavern{tavernNumber:00}/TavernTasks";
		string[,] array = CsvParser.SplitCsvGrid(_resourceLoader.GetConfigFile(path).text);
		List<TaskConfig> list = new List<TaskConfig>();
		for (int i = 1; i < array.GetLength(1); i++)
		{
			if (!string.IsNullOrEmpty(array[1, i]))
			{
				string room = array[1, i];
				string param = array[2, i];
				int itemIndex = int.Parse(array[3, i], CultureInfo.InvariantCulture);
				int itemValue = int.Parse(array[4, i], CultureInfo.InvariantCulture);
				BigInteger rewardCoins = BigInteger.Parse(array[5, i]);
				BigInteger rewardGems = BigInteger.Parse(array[6, i]);
				list.Add(new TaskConfig
				{
					Room = room,
					Param = param,
					ItemIndex = itemIndex,
					ItemValue = itemValue,
					RewardCoins = rewardCoins,
					RewardGems = rewardGems
				});
			}
		}
		return new TavernTasksConfig
		{
			Tasks = list.ToArray()
		};
	}
}
