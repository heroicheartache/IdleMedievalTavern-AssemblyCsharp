public class SignalRoomQueuePlaceUpgrade
{
	public BaseRoomObject Room { get; }

	public int QueuePlaceUpgrade { get; }

	public string UpgradeID => "queue";

	public SignalRoomQueuePlaceUpgrade(BaseRoomObject room, int queuePlaceUpgrade)
	{
		Room = room;
		QueuePlaceUpgrade = queuePlaceUpgrade;
	}
}
