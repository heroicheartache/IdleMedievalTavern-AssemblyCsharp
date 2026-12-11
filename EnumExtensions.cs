using System;
using System.Collections.Generic;
using System.Linq;

public static class EnumExtensions
{
	public static List<T> GetList<T>() where T : Enum
	{
		return Enum.GetValues(typeof(T)).Cast<T>().ToList();
	}

	public static T Random<T>(params T[] exclude) where T : Enum
	{
		List<T> list = GetList<T>();
		if (exclude != null)
		{
			list.RemoveAll(exclude.Contains);
		}
		if (list.Count == 0)
		{
			return default;
		}
		Random random = new Random();
		return list[random.Next(0, list.Count)];
	}
}
