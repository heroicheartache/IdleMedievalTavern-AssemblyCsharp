using System;
using Zenject;

public class ShopService : ITickable
{
	private GameSave _gameSave;

	private SignalBus _signalBus;

	private bool _isFirstSignal = true;

	private const double gemsRefreshHours = 4.0;

	[Inject]
	public void Construct(GameSave gameSave, SignalBus signalBus)
	{
		_gameSave = gameSave;
		_signalBus = signalBus;
		_signalBus.Subscribe<SignalClaimFreeGemes>(ReloadTimer);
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
		return _gameSave.ShopContext.LastReloadTimeFreeGemButton.AddHours(4.0) - now;
	}

	private void CheckReloadTime()
	{
		if (GetRefreshTimeSpan() <= TimeSpan.Zero && _isFirstSignal)
		{
			_isFirstSignal = false;
			_gameSave.ShopContext.TimePanelIsOpened = true;
			_signalBus.Fire(new SignalClaimFreeGemes());
			_signalBus.Fire(new SignalEnableNotificationDot(state: true, NotificationDotType.ShopButton));
		}
	}

	private void ReloadTimer()
	{
		if (!_gameSave.ShopContext.TimePanelIsOpened)
		{
			_gameSave.ShopContext.LastReloadTimeFreeGemButton = DateTime.Now;
			_isFirstSignal = true;
		}
	}
}
