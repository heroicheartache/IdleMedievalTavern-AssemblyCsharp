using System;
using System.Collections.Generic;
using Newtonsoft.Json.Utilities;
using UnityEngine;
using Zenject;

public class GameSave
{
	private readonly ConfigManager _configManager;

	public const string Version = "0.0.1";

	public const string RootKey = "game_save";

	private readonly List<IContext> _contexts = new List<IContext>();

	private readonly List<IMigration> _migrations = new List<IMigration>
	{
		new Migration01()
	};

	public CurrenciesContext Currencies { get; private set; }

	public CustomersContext Customers { get; private set; }

	public CustomHeroesContext CustomHeroes { get; private set; }

	public CustomHeroShopContext CustomHeroShop { get; private set; }

	public GameBonusesContext GameBonuses { get; private set; }

	public InventoryContext Inventory { get; private set; }

	public MetaQuestsContext MetaQuests { get; private set; }

	public DailyTaskContext DailyTask { get; private set; }

	public MinigameContext Minigame { get; private set; }

	public RouletteContext Roulette { get; private set; }

	public SettingsContext Settings { get; private set; }

	public TavernContext Tavern { get; private set; }

	public TasksContext Tasks { get; private set; }

	public TraderContext Trader { get; private set; }

	public TutorialContext Tutorial { get; private set; }

	public SteamContext Steam { get; private set; }

	public ShopContext ShopContext { get; private set; }

	public SimpleValuesContext SimpleValues { get; } = new SimpleValuesContext();

	public bool SavesLoaded { get; private set; }

	public event Action OnSavesLoaded;

	[Inject]
	public GameSave(ConfigManager configManager)
	{
		_configManager = configManager;
		FixAOT();
		CheckVersioning();
	}

	public void Initialize()
	{
		int tavernNumber = SimpleValues.TavernNumber;
		Currencies = new CurrenciesContext(_configManager, tavernNumber);
		Customers = new CustomersContext(tavernNumber);
		CustomHeroes = new CustomHeroesContext();
		CustomHeroShop = new CustomHeroShopContext();
		GameBonuses = new GameBonusesContext();
		Inventory = new InventoryContext();
		MetaQuests = new MetaQuestsContext(tavernNumber);
		Minigame = new MinigameContext();
		Roulette = new RouletteContext();
		DailyTask = new DailyTaskContext();
		Settings = new SettingsContext();
		Tasks = new TasksContext(tavernNumber);
		Tavern = new TavernContext(tavernNumber);
		Trader = new TraderContext(_configManager);
		Tutorial = new TutorialContext(tavernNumber);
		ShopContext = new ShopContext();
		Steam = new SteamContext();
		_contexts.Clear();
		_contexts.Add(Currencies);
		_contexts.Add(Customers);
		_contexts.Add(CustomHeroes);
		_contexts.Add(CustomHeroShop);
		_contexts.Add(GameBonuses);
		_contexts.Add(Inventory);
		_contexts.Add(MetaQuests);
		_contexts.Add(Minigame);
		_contexts.Add(Roulette);
		_contexts.Add(DailyTask);
		_contexts.Add(Settings);
		_contexts.Add(Tasks);
		_contexts.Add(Tavern);
		_contexts.Add(Trader);
		_contexts.Add(Tutorial);
		_contexts.Add(ShopContext);
		_contexts.Add(Steam);
		CheckMigrations();
		SavesLoaded = true;
		OnSavesLoaded?.Invoke();
	}

	private void FixAOT()
	{
		AotHelper.EnsureList<int>();
		AotHelper.EnsureList<HeroShopGoods>();
		AotHelper.EnsureList<MetaQuest>();
		AotHelper.EnsureList<MetaQuestInProgress>();
		AotHelper.EnsureType<HashSet<int>>();
		AotHelper.EnsureDictionary<string, GameItem>();
	}

	private void CheckVersioning()
	{
		if (PlayerPrefs.HasKey("game_save_version"))
		{
			int[] actual = ParseVersion("0.0.1");
			int[] current = ParseVersion(PlayerPrefs.GetString("game_save_version"));
			if (IsActualVersionNewer(actual, current))
			{
				ClearAll();
			}
			SimpleValues.SaveVersion = "0.0.1";
		}
		static bool IsActualVersionNewer(int[] array, int[] array2)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] > array2[i])
				{
					return true;
				}
			}
			return false;
		}
		static int[] ParseVersion(string stringVersion)
		{
			int[] array = new int[3];
			try
			{
				string[] array2 = stringVersion.Split('.');
				for (int i = 0; i < array2.Length; i++)
				{
					int num = int.Parse(array2[i]);
					array[i] = num;
				}
			}
			catch
			{
			}
			return array;
		}
	}

	private void CheckMigrations()
	{
		foreach (IMigration migration in _migrations)
		{
			migration.CheckMigration(this);
		}
	}

	public void LoadFromDisk()
	{
		foreach (IContext context in _contexts)
		{
			context.LoadFromDisk();
		}
	}

	public void ClearAll()
	{
		foreach (IContext context in _contexts)
		{
			context.ClearAll();
		}
	}

	public void ClearTavern(int tavernNumber)
	{
		foreach (IContext context in _contexts)
		{
			context.ClearTavern(tavernNumber);
		}
	}

	public void MakeBackup(string name)
	{
		foreach (IContext context in _contexts)
		{
			string key = "game_save_backup_" + name + "_" + context.GetType().ToString().ToLower();
			string value = context.Backup();
			PlayerPrefs.SetString(key, value);
		}
		PlayerPrefs.Save();
	}

	public bool HasBackup(string name)
	{
		foreach (IContext context in _contexts)
		{
			if (!PlayerPrefs.HasKey("game_save_backup_" + name + "_" + context.GetType().ToString().ToLower()))
			{
				return false;
			}
		}
		return true;
	}

	public void RestoreBackup(string name)
	{
		foreach (IContext context in _contexts)
		{
			string stringBackup = PlayerPrefs.GetString("game_save_backup_" + name + "_" + context.GetType().ToString().ToLower());
			context.Restore(stringBackup);
		}
	}

	public void DeleteBackup(string name)
	{
		foreach (IContext context in _contexts)
		{
			PlayerPrefs.DeleteKey("game_save_backup_" + name + "_" + context.GetType().ToString().ToLower());
		}
	}
}
