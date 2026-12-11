using System;

[Serializable]
public class HeroEquipmentSlot : ICloneable
{
	public GameItemPartId partId;

	public string itemUUID;

	public HeroEquipmentSlot(GameItemPartId partId)
	{
		this.partId = partId;
		itemUUID = string.Empty;
	}

	public object Clone()
	{
		return new HeroEquipmentSlot(partId)
		{
			itemUUID = itemUUID
		};
	}
}
