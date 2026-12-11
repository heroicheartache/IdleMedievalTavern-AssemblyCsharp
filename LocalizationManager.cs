using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Zenject;

public class LocalizationManager
{
	public delegate void LocalizationLoadDelegate(string language);

	private const string LocalizationFilesPath = "/Localization_{0}/localization.csv";

	private readonly GlobalAsyncProcessor _globalAsyncProcessor;

	private readonly Dictionary<string, string> _localization = new Dictionary<string, string>();

	private bool _localizationLoading;

	private string _language;

	public string CurrentLanguage => _language;

	public event LocalizationLoadDelegate OnLocalizationLoad;

	[Inject]
	public LocalizationManager(GlobalAsyncProcessor globalAsyncProcessor)
	{
		_globalAsyncProcessor = globalAsyncProcessor;
		_language = PlayerPrefs.GetString("language", "");
		if (string.IsNullOrEmpty(_language))
		{
			switch (Application.systemLanguage)
			{
			case SystemLanguage.Russian:
				_language = "ru";
				break;
			case SystemLanguage.Portuguese:
				_language = "br";
				break;
			case SystemLanguage.Italian:
				_language = "it";
				break;
			case SystemLanguage.Spanish:
				_language = "es";
				break;
			case SystemLanguage.French:
				_language = "fr";
				break;
			case SystemLanguage.German:
				_language = "de";
				break;
			case SystemLanguage.Chinese:
			case SystemLanguage.ChineseSimplified:
			case SystemLanguage.ChineseTraditional:
				_language = "zh";
				break;
			default:
				_language = "en";
				break;
			}
		}
		LoadLocalization(_language);
	}

	public string GetText(string id)
	{
		if (!_localization.ContainsKey(id))
		{
			return id;
		}
		return _localization[id];
	}

	public void LoadLocalization(string language)
	{
		if (!_localizationLoading)
		{
			_localizationLoading = true;
			_language = language;
			PlayerPrefs.SetString("language", _language);
			_globalAsyncProcessor.StartCoroutine(IELoadLocalization(language));
		}
	}

	private IEnumerator IELoadLocalization(string language)
	{
		_localization.Clear();
		string text = Application.streamingAssetsPath + $"/Localization_{language}/localization.csv";
		if (!text.StartsWith("file://") && !text.StartsWith("jar:file://"))
		{
			text = "file://" + text;
		}
		UnityWebRequest request = UnityWebRequest.Get(text);
		yield return request.SendWebRequest();
		string text2 = request.downloadHandler.text;
		while (text2.Length > 0)
		{
			int num = text2.IndexOf("\n", StringComparison.Ordinal);
			string text3;
			if (num != -1)
			{
				text3 = text2.Substring(0, num);
				text2 = text2.Remove(0, num + 1);
			}
			else
			{
				text3 = text2;
				text2 = text2.Remove(0);
			}
			num = text3.IndexOf(",", StringComparison.Ordinal);
			if (num == -1 || num == 0)
			{
				continue;
			}
			string key = text3.Substring(0, num);
			text3 = text3.Remove(0, num + 1);
			num = text3.IndexOf("\r", StringComparison.Ordinal);
			if (num != -1)
			{
				text3 = text3.Remove(num, 1);
			}
			num = text3.IndexOf("\"", StringComparison.Ordinal);
			if (num != -1)
			{
				text3 = text3.Remove(0, num + 1);
				if (text3.Length > 0)
				{
					text3 = text3.Remove(text3.Length - 1);
				}
			}
			text3 = text3.Replace("\"\"", "\"");
			text3 = text3.Replace("<br>", "\n");
			if (!_localization.ContainsKey(key))
			{
				_localization.Add(key, text3);
			}
		}
		_localizationLoading = false;
		OnLocalizationLoad?.Invoke(language);
	}
}
