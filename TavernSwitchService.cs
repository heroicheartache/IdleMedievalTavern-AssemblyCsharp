using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TavernSwitchService
{
	private readonly GameSave _gameSave;

	private readonly Dictionary<int, string> _tavernSceneNames = new Dictionary<int, string>
	{
		{ 1, "TestLevel" },
		{ 2, "Tavern_02" },
		{ 3, "Tavern_03" },
		{ 4, "Tavern_04" }
	};

	private const string SplashSceneName = "Splash";

	public TavernSwitchService(GameSave gameSave)
	{
		_gameSave = gameSave;
	}

	public void SwitchTavern(int tavernNumber)
	{
		_gameSave.SimpleValues.TavernNumber = tavernNumber;
		SceneManager.LoadScene("Splash");
	}

	public IEnumerator SwitchTavernScene(Action<float> switchProgressCallback)
	{
		int tavernNumber = _gameSave.SimpleValues.TavernNumber;
		if (!_tavernSceneNames.ContainsKey(tavernNumber))
		{
			throw new ArgumentOutOfRangeException("tavernNumber", "Tavern scene with provided number doesn't found");
		}
		string sceneName = _tavernSceneNames[tavernNumber];
		AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
		float lastProgress = -1f;
		while (!asyncOperation.isDone)
		{
			if (asyncOperation.progress > lastProgress)
			{
				switchProgressCallback?.Invoke(asyncOperation.progress);
			}
			yield return null;
		}
	}
}
