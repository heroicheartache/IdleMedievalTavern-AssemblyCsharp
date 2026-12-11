using System;
using System.Collections.Generic;

public class GameItemComparer : IComparer<GameItem>
{
	private readonly Dictionary<string, GameItemInfo> _itemInfos;

	public GameItemComparer(Dictionary<string, GameItemInfo> itemInfos)
	{
		_itemInfos = itemInfos;
	}

	public int Compare(GameItem x, GameItem y)
	{
		if (x == y)
		{
			return 0;
		}
		if (y == null)
		{
			return 1;
		}
		if (x == null)
		{
			return -1;
		}
		GameItemInfo gameItemInfo = (_itemInfos.ContainsKey(x.itemId) ? _itemInfos[x.itemId] : null);
		GameItemInfo gameItemInfo2 = (_itemInfos.ContainsKey(y.itemId) ? _itemInfos[y.itemId] : null);
		if (gameItemInfo != null && gameItemInfo2 != null)
		{
			int num = Comparer<GameItemPartId>.Default.Compare(gameItemInfo.PartId, gameItemInfo2.PartId);
			if (num != 0)
			{
				return num;
			}
			int num2 = gameItemInfo.Rarity.CompareTo(gameItemInfo2.Rarity);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = gameItemInfo.Level.CompareTo(gameItemInfo2.Level);
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = gameItemInfo.SubLevel.CompareTo(gameItemInfo2.SubLevel);
			if (num4 != 0)
			{
				return num4;
			}
			return string.Compare(x.itemId, y.itemId, StringComparison.Ordinal);
		}
		if (gameItemInfo == gameItemInfo2)
		{
			return 0;
		}
		if (gameItemInfo2 == null)
		{
			return -1;
		}
		return 1;
	}
}
