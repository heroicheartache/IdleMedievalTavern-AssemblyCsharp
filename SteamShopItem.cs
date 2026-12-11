using System;

[Serializable]
public class SteamShopItem
{
	public readonly SteamPurchaseManager.SteamItems SteamItemType;

	public readonly string Currency;

	public readonly int Price;

	public SteamShopItem(int price, string currency, SteamPurchaseManager.SteamItems steamItemType)
	{
		SteamItemType = steamItemType;
		Currency = currency;
		Price = price;
	}
}
