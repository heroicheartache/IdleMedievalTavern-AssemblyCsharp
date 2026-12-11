public class SignalRoomPlaceUpgrade
{
	public BaseRoomObject Room { get; }

	public int PlaceUpgrade { get; }

	public string UpgradeID => "place";

	public SignalRoomPlaceUpgrade(BaseRoomObject room, int placeUpgrade)
	{
		Room = room;
		PlaceUpgrade = placeUpgrade;
	}
}
