using UnityEngine;

public class GuestObject : CustomerObject
{
	[SerializeField]
	private CustomerCharacteristics characteristics;

	public override CustomerCharacteristics Characteristics => characteristics;

	public override void SetCharacteristics(CustomerCharacteristics newCharacteristics)
	{
		characteristics = newCharacteristics;
	}

	public override void SetCustomerLevel(int level)
	{
		characteristics.level = level;
	}
}
