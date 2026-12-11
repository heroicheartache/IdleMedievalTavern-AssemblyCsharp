using UnityEngine;

public class HeroObject : CustomerObject
{
	[SerializeField]
	private HeroCharacteristics characteristics;

	public override CustomerCharacteristics Characteristics => characteristics;

	public virtual HeroCharacteristics HeroCharacteristics => characteristics;

	public override void SetCharacteristics(CustomerCharacteristics newCharacteristics)
	{
		characteristics = (HeroCharacteristics)newCharacteristics;
	}

	public override void SetCustomerLevel(int level)
	{
		characteristics.level = level;
	}
}
