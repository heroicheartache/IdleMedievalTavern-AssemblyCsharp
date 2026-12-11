using System.Collections;
using System.Numerics;
using GameAnalyticsSDK;
using UnityEngine;
using Zenject;

public class AnalyticsService : MonoBehaviour
{
	private GameSave _gameSave;

	private SignalBus _signalBus;

	[Inject]
	public void Construct(GameSave gameSave, SignalBus signalBus)
	{
		_gameSave = gameSave;
		_signalBus = signalBus;
	}

	private void Start()
	{
		StartCoroutine(CountMinutes());
		_signalBus.Subscribe<SignalTavernTaskClaimed>(SignalTavernTaskClaimed);
		_signalBus.Subscribe<SignalRoomBought>(SignalRoomBought);
		_signalBus.Subscribe<SignalRoomPriceUpgrade>(SignalRoomPriceUpgrade);
		_signalBus.Subscribe<SignalRoomQueuePlaceUpgrade>(SignalRoomQueuePlaceUpgrade);
		_signalBus.Subscribe<SignalRoomItemUpgrade>(SignalRoomItemUpgrade);
		_signalBus.Subscribe<SignalRoomPlaceUpgrade>(SignalRoomPlaceUpgrade);
		_signalBus.Subscribe<SignalRoomSpeedUpgrade>(SignalRoomSpeedUpgrade);
	}

	private IEnumerator CountMinutes()
	{
		while (true)
		{
			yield return new WaitForSecondsRealtime(1f);
			PlayerPrefs.SetInt("total_play_minutes", PlayerPrefs.GetInt("total_play_minutes", 0) + 1);
			PlayerPrefs.Save();
		}
	}

	private void SignalTavernTaskClaimed(SignalTavernTaskClaimed signal)
	{
		SendTaskFinishEvent(_gameSave.SimpleValues.TavernNumber, signal.TaskNumber + 1);
	}

	private void SignalRoomBought(SignalRoomBought signal)
	{
		SendOpenRoomEvent(signal.Room.RoomNumber, signal.Room.RoomID);
	}

	private void SignalRoomPriceUpgrade(SignalRoomPriceUpgrade signal)
	{
		SendChangeRoomItemEvent(signal.Room.RoomNumber, signal.Room.RoomID, signal.Room.RoomUpgradeLevel, signal.UpgradeID, signal.PriceUpgrade);
	}

	private void SignalRoomQueuePlaceUpgrade(SignalRoomQueuePlaceUpgrade signal)
	{
		SendChangeRoomItemEvent(signal.Room.RoomNumber, signal.Room.RoomID, signal.Room.RoomUpgradeLevel, signal.UpgradeID, signal.QueuePlaceUpgrade);
	}

	private void SignalRoomItemUpgrade(SignalRoomItemUpgrade signal)
	{
		SendChangeRoomItemEvent(signal.Room.RoomNumber, signal.Room.RoomID, signal.Room.RoomUpgradeLevel, signal.UpgradeID + "_" + signal.ItemIndex, signal.ItemUpgrade);
	}

	private void SignalRoomPlaceUpgrade(SignalRoomPlaceUpgrade signal)
	{
		SendChangeRoomItemEvent(signal.Room.RoomNumber, signal.Room.RoomID, signal.Room.RoomUpgradeLevel, signal.UpgradeID, signal.PlaceUpgrade);
	}

	private void SignalRoomSpeedUpgrade(SignalRoomSpeedUpgrade signal)
	{
		SendChangeRoomItemEvent(signal.Room.RoomNumber, signal.Room.RoomID, signal.Room.RoomUpgradeLevel, signal.UpgradeID, signal.SpeedUpgrade);
	}

	public void SendTutorialStep(int step)
	{
		GameAnalytics.NewDesignEvent("tutorial_step_" + step);
		GameAnalytics.NewDesignEvent("tutorial_step", step);
	}

	public void SendTutorialFinishEvent()
	{
	}

	public void SendSoftTutorialStep(string tutorialName, string step_name, int step)
	{
	}

	public void SendTaskFinishEvent(int tavern, int task)
	{
	}

	public void SendExchangeFinishEvent()
	{
	}

	public void SendPurchaseEvent(string currency, int amount, string productId, string transactionId)
	{
		GameAnalytics.NewBusinessEvent(currency, amount, "real_item", productId, "cart_type");
	}

	public void SendPurchaseVirtualGoodsEvent(PurchaseManager.VirtualGoods goods)
	{
	}

	public void SendRewardedVideoEvent(PurchaseManager.AdsGoods value)
	{
	}

	public void SendRewardedVideoNoAdsEvent(PurchaseManager.AdsGoods value)
	{
	}

	public void SendRouletteFreeSpin()
	{
	}

	public void SendCaravanSell()
	{
	}

	public void SendHireHero(HeroClassType heroClassType, int count)
	{
	}

	public void SendRateUsEvent(int stars)
	{
	}

	public void SendOpenTavernEvent(int number)
	{
		GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "tavern_finished_" + number);
	}

	public void SendOpenRoomEvent(int number, string name)
	{
		GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "tavern_" + _gameSave.SimpleValues.TavernNumber, name);
		if (name.Contains("bed"))
		{
			PlayerPrefs.SetInt("bed_room_bought", 1);
		}
	}

	public void SendChangeRoomItemEvent(int roomNumber, string roomName, int roomLevel, string itemName, int itemLevel)
	{
	}

	public void SendQuestStatusEvent(string status, string type, string tavernRating)
	{
		if (status.Contains("complete"))
		{
			GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "quest", type);
		}
		else
		{
			GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, "quest", type);
		}
	}

	public void SendMinigameEnteringEvent(int eventNumber, int tavernNumber, BigInteger tavernRating)
	{
	}

	public void SendMinigameGameWinrate(int eventNumber, int lastLevel, int extraLive, int tavernNumber, BigInteger tavernRating)
	{
	}

	public bool IsCanShowAds()
	{
		int num = PlayerPrefs.GetInt("total_play_minutes", 0);
		int num2 = PlayerPrefs.GetInt("bed_room_bought", 0);
		if (num > 30)
		{
			return num2 > 0;
		}
		return false;
	}
}
