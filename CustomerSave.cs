using System.Collections.Generic;
using UnityEngine;

public struct CustomerSave
{
	public string UniqueId;

	public CustomerType CustomerType;

	public int Level;

	public HeroClassType HeroClassType;

	public QuestConfig QuestConfig;

	public List<CustomerNeeds> Needs;

	public List<bool> ServedNeeds;

	public int CurrentNeedsIndex;

	public CustomerRoomState RoomState;

	public Vector3 Position;

	public float Rotation;
}
