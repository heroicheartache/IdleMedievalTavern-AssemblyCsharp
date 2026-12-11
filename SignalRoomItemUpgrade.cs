public class SignalRoomItemUpgrade
{
	public BaseRoomObject Room { get; }

	public int ItemIndex { get; }

	public int ItemUpgrade { get; }

	public string UpgradeID => "item";

	public SignalRoomItemUpgrade(BaseRoomObject room, int itemIndex, int itemUpgrade)
	{
		Room = room;
		ItemIndex = itemIndex;
		ItemUpgrade = itemUpgrade;
	}
}
