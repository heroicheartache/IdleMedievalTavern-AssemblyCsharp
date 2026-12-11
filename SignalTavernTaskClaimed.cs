using System.Numerics;

public class SignalTavernTaskClaimed
{
	public int TaskNumber;

	public BigInteger RewardCoins;

	public BigInteger RewardGems;

	public SignalTavernTaskClaimed(int taskNumber, BigInteger rewardCoins, BigInteger rewardGems)
	{
		TaskNumber = taskNumber;
		RewardCoins = rewardCoins;
		RewardGems = rewardGems;
	}
}
