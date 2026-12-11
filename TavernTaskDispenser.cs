using ModestTree;
using Zenject;

public class TavernTaskDispenser
{
	private readonly GameSave _gameSave;

	private readonly ConfigManager _configManager;

	[Inject]
	public TavernTaskDispenser(GameSave gameSave, ConfigManager configManager)
	{
		_gameSave = gameSave;
		_configManager = configManager;
	}

	public TaskConfig Get(int number)
	{
		int tavernNumber = _gameSave.SimpleValues.TavernNumber;
		TavernTasksConfig tavernTasksConfig = _configManager.GetTavernConfig(tavernNumber).TavernTasksConfig;
		if (number < 0 || number >= tavernTasksConfig.Tasks.Length)
		{
			return null;
		}
		return tavernTasksConfig.Tasks[number];
	}

	public int GetNumber(TaskConfig task)
	{
		int tavernNumber = _gameSave.SimpleValues.TavernNumber;
		return MiscExtensions.IndexOf(_configManager.GetTavernConfig(tavernNumber).TavernTasksConfig.Tasks, task);
	}
}
