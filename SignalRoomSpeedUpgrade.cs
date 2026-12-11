public class SignalRoomSpeedUpgrade
{
	public BaseRoomObject Room { get; }

	public int SpeedUpgrade { get; }

	public string UpgradeID => "speed";

	public SignalRoomSpeedUpgrade(BaseRoomObject room, int speedUpgrade)
	{
		Room = room;
		SpeedUpgrade = speedUpgrade;
	}
}
