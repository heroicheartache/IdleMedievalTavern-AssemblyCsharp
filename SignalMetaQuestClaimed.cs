using System.Collections.Generic;
using System.Numerics;

public class SignalMetaQuestClaimed
{
	public MetaQuestInProgress Quest;

	public List<(CurrencyType, BigInteger)> Rewards;

	public SignalMetaQuestClaimed(MetaQuestInProgress quest, List<(CurrencyType, BigInteger)> rewards)
	{
		Quest = quest;
		Rewards = rewards;
	}
}
