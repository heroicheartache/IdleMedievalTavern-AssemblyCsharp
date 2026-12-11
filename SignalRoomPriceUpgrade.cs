public class SignalRoomPriceUpgrade
{
	public BaseRoomObject Room { get; }

	public int PriceUpgrade { get; }

	public string UpgradeID => "price";

	public SignalRoomPriceUpgrade(BaseRoomObject room, int priceUpgrade)
	{
		Room = room;
		PriceUpgrade = priceUpgrade;
	}
}
