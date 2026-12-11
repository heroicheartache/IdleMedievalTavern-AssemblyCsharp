using System.Numerics;
using UnityEngine;

public class QuestGiverObject : CustomerObject
{
	[SerializeField]
	private CustomerCharacteristics characteristics;

	private QuestConfig _questConfig;

	public override CustomerCharacteristics Characteristics => characteristics;

	public QuestConfig QuestConfig
	{
		get
		{
			return _questConfig;
		}
		set
		{
			_questConfig = value;
		}
	}

	public int RequiredHeroLevel => Level;

	public BigInteger QuestFee => Level * Level * _questConfig.Difficulty * 1000;

	public int IncreaseQuestFeeCost => 10;

	public int ConvinceCost => 25;

	public int TakeQuestEnergyReward => 5;

	public bool LeaveIfQuestRejected => false;

	public override void SetCharacteristics(CustomerCharacteristics newCharacteristics)
	{
		characteristics = newCharacteristics;
	}

	public override void SetCustomerLevel(int level)
	{
		characteristics.level = level;
	}

	public void SetQuestInfo(QuestConfig questConfig)
	{
		_questConfig = questConfig;
	}
}
