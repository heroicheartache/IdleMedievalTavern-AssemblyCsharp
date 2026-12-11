using System;
using System.Collections.Generic;
using System.Numerics;
using Zenject;

public class RouletteService : ITickable
{
	private GameSave _gameSave;

	private SignalBus _signalBus;

	private const double rouletteRefreshHours = 8.0;

	private const int rouletteAdsSpins = 5;

	[Inject]
	public void Construct(GameSave gameSave, SignalBus signalBus)
	{
		_gameSave = gameSave;
		_signalBus = signalBus;
	}

	public void Tick()
	{
		if (_gameSave.SavesLoaded)
		{
			CheckReloadTime();
		}
	}

	public string GetTimeToReload()
	{
		TimeSpan refreshTimeSpan = GetRefreshTimeSpan();
		return $"{(int)refreshTimeSpan.TotalHours:00}:{refreshTimeSpan.Minutes:00}:{refreshTimeSpan.Seconds:00}";
	}

	public TimeSpan GetRefreshTimeSpan()
	{
		DateTime now = DateTime.Now;
		return _gameSave.Roulette.LastReloadTimeRoulette.AddHours(8.0) - now;
	}

	private void CheckReloadTime()
	{
		if (GetRefreshTimeSpan() <= TimeSpan.Zero)
		{
			_gameSave.Roulette.LastReloadTimeRoulette = DateTime.Now;
			_gameSave.Roulette.RouletteRewards = new List<BigInteger>();
			_gameSave.Roulette.TryCount = 5;
			_gameSave.Roulette.IsUseFreeSpin = false;
			_signalBus.Fire(new SignalEnableNotificationDot(state: true, NotificationDotType.RouletteButton));
		}
	}
}
