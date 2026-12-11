using System;
using Matryoshka.AdCommon.Init;
using Matryoshka.AdCommon.UI;
using Matryoshka.MercuryAdNetwork;
using Matryoshka.MercuryAdNetwork.Init;
using Steamworks;
using UnityEngine;
using Zenject;

public class SteamADSManager : MonoBehaviour
{
	public AdLoader AdLoader;

	public LogCallback LogCallback;

	public LogFormatCallback LogFormatCallback;

	public LogExceptionCallback LogExceptionCallback;

	private AudioManager _audioManager;

	private float savedVolume = 1f;

	public IAdNetwork AdNetwork { get; private set; }

	public static void NoLog(LogType logType, string message)
	{
	}

	public static void NoLog(LogType logType, string message, params object[] args)
	{
	}

	public static void NoLog(Exception exception)
	{
	}

	[Inject]
	public void Construct(AudioManager audioManager)
	{
		_audioManager = audioManager;
		LogCallback = NoLog;
		LogFormatCallback = NoLog;
		LogExceptionCallback = NoLog;
	}

	private void Start()
	{
		AdNetwork = AdNetworkFactory.Create((bool isMuted) =>
		{
			if (isMuted)
			{
				savedVolume = _audioManager.Volume;
				_audioManager.Volume = 0f;
			}
			else
			{
				_audioManager.Volume = savedVolume;
			}
		}, "Steam", LogCallback, LogFormatCallback, LogExceptionCallback, () => true, null, null, null, null, null, null, null, () => SteamUser.GetSteamID().ToString());
	}
}
