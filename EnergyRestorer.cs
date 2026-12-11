using System;
using System.Collections;
using UnityEngine;
using Zenject;

public class EnergyRestorer : MonoBehaviour
{
	private GameSave _gameSave;

	private MetaGameHelper _metaGameHelper;

	private ConfigManager _configManager;

	private const float EnergyRestoreTimeMin = 2f;

	private const int EnergyRestoreTimeValue = 5;

	private IEnumerator _restoreCoroutine;

	private float _restoreTimeDown;

	public float RestoreTimeDown => _restoreTimeDown;

	[Inject]
	public void Construct(GameSave gameSave, MetaGameHelper metaGameHelper, ConfigManager configManager)
	{
		_gameSave = gameSave;
		_metaGameHelper = metaGameHelper;
		_configManager = configManager;
	}

	private IEnumerator Start()
	{
		while (!_gameSave.SavesLoaded)
		{
			yield return null;
		}
		if (_gameSave.SimpleValues.GetEnergyRestorePauseTime(out var pauseTime))
		{
			TimeSpan timeSpan = DateTime.UtcNow - pauseTime;
			int num = (int)(timeSpan.TotalMinutes / 2.0);
			int secondOffset = (int)(timeSpan.TotalSeconds - (double)((float)num * 2f * 60f));
			_metaGameHelper.AddEnergy(num);
			StartRuntimeWorker(secondOffset);
		}
		else
		{
			StartRuntimeWorker();
		}
	}

	private IEnumerator OnApplicationPause(bool pause)
	{
		while (!_gameSave.SavesLoaded)
		{
			yield return null;
		}
		DateTime pauseTime;
		if (pause)
		{
			StopRuntimeWorker();
			DateTime energyRestorePauseTime = DateTime.UtcNow.Subtract(new TimeSpan(0, 0, 0, (int)(120f - _restoreTimeDown)));
			_gameSave.SimpleValues.SetEnergyRestorePauseTime(energyRestorePauseTime);
		}
		else if (_gameSave.SimpleValues.GetEnergyRestorePauseTime(out pauseTime))
		{
			TimeSpan timeSpan = DateTime.UtcNow - pauseTime;
			int num = (int)(timeSpan.TotalMinutes / 2.0);
			int secondOffset = (int)(timeSpan.TotalSeconds - (double)((float)num * 2f * 60f));
			_metaGameHelper.AddEnergy(num);
			StartRuntimeWorker(secondOffset);
		}
	}

	private void OnApplicationQuit()
	{
		StopRuntimeWorker();
		DateTime energyRestorePauseTime = DateTime.UtcNow.Subtract(new TimeSpan(0, 0, 0, (int)(120f - _restoreTimeDown)));
		_gameSave.SimpleValues.SetEnergyRestorePauseTime(energyRestorePauseTime);
	}

	private void StartRuntimeWorker()
	{
		StopRuntimeWorker();
		_restoreTimeDown = 120f;
		_restoreCoroutine = RestoreCoroutine();
		StartCoroutine(_restoreCoroutine);
	}

	private void StartRuntimeWorker(int secondOffset)
	{
		StopRuntimeWorker();
		_restoreTimeDown = 120f - (float)secondOffset;
		_restoreCoroutine = RestoreCoroutine();
		StartCoroutine(_restoreCoroutine);
	}

	private void StopRuntimeWorker()
	{
		if (_restoreCoroutine != null)
		{
			StopCoroutine(_restoreCoroutine);
			_restoreCoroutine = null;
		}
	}

	private IEnumerator RestoreCoroutine()
	{
		while (gameObject.activeSelf)
		{
			_restoreTimeDown -= Time.deltaTime;
			if (_metaGameHelper.GetEnergy() >= _configManager.GetMetaConfig().MaxEnergy)
			{
				_restoreTimeDown = 120f;
			}
			if (_restoreTimeDown <= 0f)
			{
				while (_metaGameHelper.GetEnergy() >= _configManager.GetMetaConfig().MaxEnergy)
				{
					yield return null;
				}
				_restoreTimeDown = 120f;
				_metaGameHelper.AddEnergy(5);
			}
			yield return null;
		}
	}
}
