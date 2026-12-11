using UnityEngine;

public class GameTimeService
{
	private const float DefaultMasterDeltaTimeFactor = 1f;

	private const float DefaultRoomUseDeltaTimeFactor = 1f;

	private const float DefaultNavAgentMoveDeltaTimeFactor = 1f;

	private float _masterDeltaTimeFactor = 1f;

	private float _roomUseDeltaTimeFactor = 1f;

	private float _navAgentMoveDeltaTimeFactor = 1f;

	public float MasterDeltaTime => Time.deltaTime * _masterDeltaTimeFactor;

	public float RoomUseDeltaTime => MasterDeltaTime * _roomUseDeltaTimeFactor;

	public float NavAgentMoveDeltaTime => MasterDeltaTime * _navAgentMoveDeltaTimeFactor;

	public void ResetMasterDeltaTimeFactor()
	{
		_masterDeltaTimeFactor = 1f;
	}

	public void ResetRoomUseDeltaTimeFactor()
	{
		_roomUseDeltaTimeFactor = 1f;
	}

	public void ResetNavAgentMoveDeltaTimeFactor()
	{
		_navAgentMoveDeltaTimeFactor = 1f;
	}

	public void SetMasterDeltaTimeFactor(float value)
	{
		_masterDeltaTimeFactor = value;
	}

	public void SetRoomUseDeltaTimeFactor(float value)
	{
		_roomUseDeltaTimeFactor = value;
	}

	public void SetNavAgentMoveDeltaTimeFactor(float value)
	{
		_navAgentMoveDeltaTimeFactor = value;
	}
}
