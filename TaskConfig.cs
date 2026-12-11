using System;
using System.Numerics;

[Serializable]
public class TaskConfig : ICloneable
{
	public string Room;

	public string Param;

	public int ItemIndex;

	public int ItemValue;

	public BigInteger RewardCoins;

	public BigInteger RewardGems;

	public object Clone()
	{
		return new TaskConfig
		{
			Room = Room,
			Param = Param,
			ItemIndex = ItemIndex,
			ItemValue = ItemValue,
			RewardCoins = RewardCoins,
			RewardGems = RewardGems
		};
	}
}
