using System;
using System.Numerics;

[Serializable]
public class GameItem : ICloneable
{
	public string uuid;

	public string itemId;

	public BigInteger quantity;

	public GameItem()
	{
	}

	public GameItem(string itemId, BigInteger quantity)
	{
		this.itemId = itemId;
		this.quantity = quantity;
	}

	public GameItem(string uuid, string itemId, BigInteger quantity)
	{
		this.uuid = uuid;
		this.itemId = itemId;
		this.quantity = quantity;
	}

	public virtual object Clone()
	{
		return new GameItem(uuid, itemId, quantity);
	}
}
