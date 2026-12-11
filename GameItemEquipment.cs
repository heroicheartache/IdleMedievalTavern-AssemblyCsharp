using System;
using System.Numerics;

[Serializable]
public class GameItemEquipment : GameItem
{
	public GameItemEquipment()
	{
	}

	public GameItemEquipment(string itemId, BigInteger quantity)
		: base(itemId, quantity)
	{
		uuid = itemId;
	}

	public GameItemEquipment(string uuid, string itemId, BigInteger quantity)
		: base(uuid, itemId, quantity)
	{
	}

	public override object Clone()
	{
		return new GameItemEquipment(uuid, itemId, quantity);
	}
}
