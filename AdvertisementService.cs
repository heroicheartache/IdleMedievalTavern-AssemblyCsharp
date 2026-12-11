using System;
using Matryoshka.AdCommon.UI;
using Matryoshka.MercuryAdNetwork;
using UnityEngine;
using Zenject;

public class AdvertisementService : MonoBehaviour
{
	private PurchaseManager _purchaseManager;

	private GameSave _gameSave;

	private AnalyticsService _analytics;

	private SteamADSManager _steamADSManager;

	private UIService _uiService;

	private LocalizationManager _localizationManager;

	private PurchaseManager.AdsGoods currentReward = PurchaseManager.AdsGoods.NumOfAdsGoods;

	private bool isRewardEarned;

	public bool IsForceShowingAds { get; set; }

	public event Action<PurchaseManager.AdsGoods> OnReceivedReward;

	[Inject]
	public void Construct(PurchaseManager purchaseManager, GameSave gameSave, AnalyticsService analytics, SteamADSManager steamADSManager, LocalizationManager localizationManager)
	{
		_purchaseManager = purchaseManager;
		_gameSave = gameSave;
		_analytics = analytics;
		_steamADSManager = steamADSManager;
		_localizationManager = localizationManager;
	}

	private void Update()
	{
		if (isRewardEarned)
		{
			isRewardEarned = false;
			_purchaseManager.Purchase(currentReward);
			_analytics.SendRewardedVideoEvent(currentReward);
			OnReceivedReward?.Invoke(currentReward);
		}
	}

	public bool IsRewardedAdReady()
	{
		return true;
	}

	public void ShowRewardedVideo(PurchaseManager.AdsGoods reward, UIService uiService)
	{
		_uiService = uiService;
		currentReward = PurchaseManager.AdsGoods.NumOfAdsGoods;
		if (_gameSave.SimpleValues.GetPurchaseState(PurchaseManager.RealGoods.ManagerSecretary) && !IsForceShowingAds)
		{
			currentReward = reward;
			_purchaseManager.Purchase(currentReward);
			_analytics.SendRewardedVideoNoAdsEvent(currentReward);
			OnReceivedReward?.Invoke(currentReward);
		}
		else
		{
			if (!IsRewardedAdReady())
			{
				return;
			}
			isRewardEarned = false;
			currentReward = reward;
			_steamADSManager.AdNetwork.ShowRewardedAd("", (CloseReason closeReason, AdData data) =>
			{
				switch (closeReason)
				{
				case CloseReason.Completed:
					isRewardEarned = true;
					break;
				default:
					_uiService.GetPanel<MessagePanel>().SetMessageText(_localizationManager.GetText("msg_error_ads"));
					_uiService.PushPanel<MessagePanel>();
					break;
				case CloseReason.Cancelled:
					break;
				}
			});
		}
	}
}
