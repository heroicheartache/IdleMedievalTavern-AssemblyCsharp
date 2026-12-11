using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace HitTheKnife;

public class ContinuePanel : UIPanel
{
	[SerializeField]
	private Button closseButton;

	[SerializeField]
	private Button continueForAds;

	private AdvertisementService advertisementService;

	private PurchaseManager purchaseManager;

	private GameManager gameManager;

	private UIService uiService;

	[Inject]
	public void Construct(AdvertisementService _advertisementService, PurchaseManager _purchaseManager, GameManager _gameManager, UIService _uiService)
	{
		advertisementService = _advertisementService;
		purchaseManager = _purchaseManager;
		gameManager = _gameManager;
		uiService = _uiService;
	}

	private void Start()
	{
		continueForAds.onClick.AddListener(OnButtonCompleteByAdsClick);
		closseButton.onClick.AddListener(CloseButton);
	}

	private void OnButtonCompleteByAdsClick()
	{
		purchaseManager.OnPurchasingAdsGoodsFinished += OnCompleteByAdsSuccess;
		advertisementService.ShowRewardedVideo(PurchaseManager.AdsGoods.ContinueMiniGame, _uiService);
	}

	private void OnCompleteByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		purchaseManager.OnPurchasingAdsGoodsFinished -= OnCompleteByAdsSuccess;
		gameManager.AddKnife();
		gameManager.ShowCurrentLevelPanel();
		gameManager.AddUsedExtraLive();
		Hide();
	}

	private void CloseButton()
	{
		uiService.GetPanel<LobbyPanel>().Show();
		Hide();
	}
}
