using System;

[Serializable]
public class CustomerCharacteristics : ICloneable
{
	public int level;

	public virtual object Clone()
	{
		return new CustomerCharacteristics
		{
			level = level
		};
	}
}
