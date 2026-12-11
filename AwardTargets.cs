using System;
using System.Collections.Generic;
using System.Linq;

public static class AwardTargets
{
	private static Dictionary<string, int[]> Targets = new Dictionary<string, int[]>
	{
		{
			"award_hints",
			new int[2] { 1, 2 }
		},
		{
			"award_quests",
			new int[4] { 10, 100, 1000, 10000 }
		},
		{
			"award_meta_quests",
			new int[4] { 10, 100, 1000, 10000 }
		},
		{
			"award_hire_hero",
			new int[4] { 2, 5, 10, 20 }
		},
		{
			"award_change_equip",
			new int[4] { 10, 100, 1000, 10000 }
		},
		{
			"award_caravan",
			new int[4] { 10, 100, 1000, 10000 }
		},
		{
			"award_dinner",
			new int[4] { 100, 1000, 10000, 100000 }
		},
		{
			"award_bar",
			new int[4] { 100, 1000, 10000, 100000 }
		},
		{
			"award_doctor",
			new int[4] { 100, 1000, 10000, 100000 }
		},
		{
			"award_entertainment",
			new int[4] { 100, 1000, 10000, 100000 }
		},
		{
			"award_amulet",
			new int[4] { 100, 1000, 10000, 100000 }
		},
		{
			"award_tavern",
			new int[3] { 1, 2, 3 }
		},
		{
			"award_upgrade",
			new int[4] { 1, 2, 3, 4 }
		}
	};

	public static int[] GetTargets(string key)
	{
		if (Targets.ContainsKey(key))
		{
			return Targets[key];
		}
		throw new ArgumentNullException("unknow target, key: " + key);
	}

	public static string[] GetTargetKeys()
	{
		return Targets.Keys.ToArray();
	}
}
