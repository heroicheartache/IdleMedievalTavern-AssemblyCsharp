using System;

public static class UUIDUtils
{
	public static string GetUUID()
	{
		return Guid.NewGuid().ToString();
	}
}
