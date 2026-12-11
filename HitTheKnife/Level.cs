using System;
using System.Collections.Generic;
using UnityEngine;

namespace HitTheKnife;

[Serializable]
public class Level
{
	[SerializeField]
	private int level;

	private List<Target> saveTargets = new List<Target>();

	[field: SerializeField]
	public List<Target> Targets { get; private set; }

	public bool levelСompleted { get; private set; }

	public void SaveTarget(Target target)
	{
		Targets.Remove(target);
		saveTargets.Add(target);
	}

	public void ResetLevel()
	{
		for (int i = 0; i < saveTargets.Count; i++)
		{
			Targets.Add(saveTargets[i]);
		}
		saveTargets.Clear();
		levelСompleted = false;
	}

	public void End()
	{
		levelСompleted = true;
	}
}
