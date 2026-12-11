using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class QuestFactory
{
	private ConfigManager _configManager;

	private GameSave _gameSave;

	[Inject]
	public QuestFactory(ConfigManager configManager, GameSave gameSave)
	{
		_configManager = configManager;
		_gameSave = gameSave;
	}

	public QuestConfig GetQuest()
	{
		int num = int.MaxValue;
		int num2 = int.MinValue;
		TavernQuestsConfig tavernQuestsConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).TavernQuestsConfig;
		QuestConfig[] quests = tavernQuestsConfig.Quests;
		for (int i = 0; i < quests.Length; i++)
		{
			QuestConfig questConfig = quests[i];
			if (num > questConfig.Difficulty)
			{
				num = questConfig.Difficulty;
			}
			if (num2 < questConfig.Difficulty)
			{
				num2 = questConfig.Difficulty;
			}
		}
		int randomDifficulty = Random.Range(num, num2 + 1);
		HashSet<QuestHeroClass> hashSet = new HashSet<QuestHeroClass>();
		foreach (QuestConfig item in tavernQuestsConfig.Quests.Where((QuestConfig x) => x.Difficulty == randomDifficulty))
		{
			hashSet.Add(item.Class);
		}
		QuestHeroClass randomClass = hashSet.ElementAt(Random.Range(0, hashSet.Count));
		List<QuestConfig> list = tavernQuestsConfig.Quests.Where((QuestConfig x) => x.Difficulty == randomDifficulty && x.Class == randomClass).ToList();
		return list[Random.Range(0, list.Count)];
	}
}
