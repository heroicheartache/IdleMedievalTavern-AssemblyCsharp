using System;
using System.Numerics;
using UnityEngine;
using Zenject;

public class PassiveIncome : MonoBehaviour
{
	[SerializeField]
	private UIEffectsLayer ttt;

	[SerializeField]
	private Transform target;

	private GameSave _gameSave;

	private RoomsHolder _roomsHolder;

	private PopCurrencyParticles.MemoryPool _popCurrencyParticlesPool;

	private UIService _uiService;

	private int _tavernNumber;

	[Inject]
	public void Construct(GameSave gameSave, RoomsHolder roomsHolder, PopCurrencyParticles.MemoryPool popCurrencyParticlesPool, UIService uiService)
	{
		_gameSave = gameSave;
		_roomsHolder = roomsHolder;
		_popCurrencyParticlesPool = popCurrencyParticlesPool;
		_uiService = uiService;
	}

	private void Start()
	{
		_tavernNumber = _gameSave.SimpleValues.TavernNumber;
		Load();
	}

	private void OnDisable()
	{
		Save();
	}

	private void OnApplicationQuit()
	{
		Save();
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			Save();
		}
		else
		{
			Load();
		}
	}

	private void Load()
	{
		DateTime focusLostTime = _gameSave.SimpleValues.GetFocusLostTime(_tavernNumber);
		TimeSpan timeSpan = DateTime.UtcNow - focusLostTime;
		BigInteger profit = GetProfit(_roomsHolder.GetProfitFromAllRooms(), timeSpan);
		if (profit > 0L)
		{
			_uiService.GetPanel<OfflinePanel>().Init(profit, timeSpan);
			_uiService.PushPanel<OfflinePanel>();
		}
	}

	private void Save()
	{
		_gameSave.SimpleValues.SetFocusLostTime(_tavernNumber, DateTime.UtcNow);
	}

	private BigInteger GetProfit(BigInteger baseProfit, TimeSpan timeDiff)
	{
		int num = (_gameSave.SimpleValues.GetPurchaseState(PurchaseManager.RealGoods.ManagerCaretaker) ? 600 : 120);
		int num2 = (int)((timeDiff.TotalMinutes >= (double)num) ? ((double)num) : timeDiff.TotalMinutes);
		if (num2 <= 1)
		{
			return 0;
		}
		return baseProfit * num2 / 2;
	}
}
