using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class DefaultUserItemsService : MonoBehaviour
{
	private GameSave _gameSave;

	private ITavernLogic _tavernLogic;

	private ConfigManager _configManager;

	private MetaGameHelper _metaGameHelper;

	[Inject]
	public void Construct(GameSave gameSave, ITavernLogic tavernLogic, ConfigManager configManager, MetaGameHelper metaGameHelper)
	{
		_gameSave = gameSave;
		_tavernLogic = tavernLogic;
		_configManager = configManager;
		_metaGameHelper = metaGameHelper;
	}

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(1f);
		CheckDefaultItems();
	}

	private void CheckDefaultItems()
	{
		if (_gameSave.Inventory.IsDefaultItemsAdded)
		{
			return;
		}
		List<(string, BigInteger)> list = new List<(string, BigInteger)>
		{
			("warrior_head_1_2", 2),
			("warrior_body_1_2", 2),
			("warrior_feet_1_2", 2),
			("warrior_right_hand_1_2", 2),
			("warrior_left_hand_1_2", 2),
			("ranger_head_1_2", 2),
			("ranger_body_1_2", 2),
			("ranger_feet_1_2", 2),
			("ranger_right_hand_1_2", 2),
			("ranger_left_hand_1_2", 2),
			("saboteur_head_1_2", 2),
			("saboteur_body_1_2", 2),
			("saboteur_feet_1_2", 2),
			("saboteur_right_hand_1_2", 2),
			("saboteur_left_hand_1_2", 2)
		};
		Dictionary<string, BigInteger> dictionary = new Dictionary<string, BigInteger>();
		Dictionary<string, GameItemInfo> artefactItemInfos = _configManager.GetItemsConfig().ArtefactItemInfos;
		foreach (string key in artefactItemInfos.Keys)
		{
			GameItemInfo gameItemInfo = artefactItemInfos[key];
			if (_tavernLogic.AvailableMetaArtefacts().Contains(gameItemInfo.Type))
			{
				dictionary.Add(key, 1);
			}
		}
		foreach (var item in list)
		{
			for (int i = 0; i < item.Item2; i++)
			{
				_metaGameHelper.AddEquipmentItem(item.Item1);
			}
		}
		_metaGameHelper.AddSimpleItems(dictionary);
		_gameSave.Inventory.IsDefaultItemsAdded = true;
	}
}
