using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class RoulettePanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI[] slotValues;

	[SerializeField]
	private RectTransform roulleteRect;

	[SerializeField]
	private RouletteButtonContainer _rouletteButtonContainer;

	[SerializeField]
	private Button _closedButton;

	private GameSave _gameSave;

	private RoomsHolder _roomsHolder;

	private MetaGameHelper _metaGameHelper;

	private LocalizationManager _localizationManager;

	private PopCurrencySpawner _popCurrencySpawner;

	private PurchaseManager _purchaseManager;

	private AdvertisementService _advertisement;

	private SignalBus _signalBus;

	private RouletteService _rouletteService;

	private AnalyticsService _analyticsService;

	private List<BigInteger> rewards = new List<BigInteger>();

	[Inject]
	public void Construct(GameSave gameSavingSystem, MetaGameHelper metaGameHelper, RoomsHolder roomsHolder, LocalizationManager localizationManager, PopCurrencySpawner popCurrencySpawner, SignalBus signalBus, RouletteService rouletteService, PurchaseManager purchaseManager, AdvertisementService advertisement, AnalyticsService analyticsService)
	{
		_gameSave = gameSavingSystem;
		_metaGameHelper = metaGameHelper;
		_roomsHolder = roomsHolder;
		_localizationManager = localizationManager;
		_popCurrencySpawner = popCurrencySpawner;
		_signalBus = signalBus;
		_rouletteService = rouletteService;
		_purchaseManager = purchaseManager;
		_advertisement = advertisement;
		_analyticsService = analyticsService;
	}

	public override void Show()
	{
		base.Show();
		ChangeCurrentActiveButton();
		SubscribeButtons();
		RewardCalculation();
		if (_gameSave.Roulette.TryCount > 0)
		{
			if (_gameSave.Roulette.RouletteRewards.Count == 0)
			{
				_gameSave.Roulette.RouletteRewards = rewards;
			}
			else
			{
				rewards = _gameSave.Roulette.RouletteRewards;
			}
			for (int i = 0; i < slotValues.Length; i++)
			{
				slotValues[i].text = rewards[i].Format();
			}
		}
		else
		{
			for (int j = 0; j < slotValues.Length; j++)
			{
				slotValues[j].text = rewards[j].Format();
			}
		}
	}

	public override void Hide()
	{
		base.Hide();
		UnsubscribeButtons();
	}

	private void RewardCalculation()
	{
		rewards = new List<BigInteger>();
		rewards.Add(UnityEngine.Random.Range(1, 4));
		rewards.Add(_roomsHolder.GetProfitFromAllRooms() * 20);
		rewards.Add(UnityEngine.Random.Range(3, 6));
		rewards.Add(_roomsHolder.GetProfitFromAllRooms() * 30);
		rewards.Add(UnityEngine.Random.Range(6, 9));
		rewards.Add(_roomsHolder.GetProfitFromAllRooms() * 40);
	}

	private void ByGemsClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.RefreshRoulette, ref price);
		if (_metaGameHelper.GetGems() >= price.First().Value)
		{
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnCompleteByGemsPurchaseFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.RefreshRoulette);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private void OnCompleteByGemsPurchaseFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.RefreshRoulette)
		{
			return;
		}
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnCompleteByGemsPurchaseFinished;
		if (isSuccess)
		{
			UnsubscribeButtons();
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_gameSave.Roulette.TryCount = 5;
			_gameSave.Roulette.IsUseFreeSpin = false;
			_gameSave.Roulette.LastReloadTimeRoulette = DateTime.Now;
			_signalBus.Fire(new SignalEnableNotificationDot(state: true, NotificationDotType.RouletteButton));
			Show();
		}
	}

	private void AdsClick()
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnPurchasingAdsGoodsFinished;
		_advertisement.ShowRewardedVideo(PurchaseManager.AdsGoods.RouletteSpin, _uiService);
	}

	private void OnPurchasingAdsGoodsFinished(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= OnPurchasingAdsGoodsFinished;
		if (isSuccess)
		{
			_rouletteButtonContainer.ActiveButton(RouletteButtonType.None);
			_gameSave.Roulette.TryCount = _gameSave.Roulette.TryCount - 1;
			if (_gameSave.Roulette.TryCount == 0)
			{
				_signalBus.Fire(new SignalEnableNotificationDot(state: false, NotificationDotType.RouletteButton));
			}
			StartCoroutine(IE_Spin());
		}
	}

	private void FreeClick()
	{
		_rouletteButtonContainer.ActiveButton(RouletteButtonType.None);
		_gameSave.Roulette.IsUseFreeSpin = true;
		_analyticsService.SendRouletteFreeSpin();
		StartCoroutine(IE_Spin());
	}

	private IEnumerator IE_Spin()
	{
		float spinTime = UnityEngine.Random.Range(2f, 5f);
		float currentSpinTime = 0f;
		float speed = UnityEngine.Random.Range(1000f, 3000f);
		float currentSpeed = speed;
		UnityEngine.Vector3 eulers = UnityEngine.Vector3.zero;
		while (currentSpinTime < spinTime)
		{
			roulleteRect.Rotate(eulers);
			eulers.z = -1f * Time.deltaTime * currentSpeed;
			currentSpinTime += Time.deltaTime;
			currentSpeed = Mathf.Lerp(speed, 3f, currentSpinTime / spinTime);
			yield return null;
		}
		float num = roulleteRect.eulerAngles.z % 60f;
		while (num > 25f && num < 35f)
		{
			eulers.z = -1f * Time.deltaTime * currentSpeed;
			roulleteRect.Rotate(eulers);
			num = roulleteRect.eulerAngles.z % 60f;
		}
		CheckResult(roulleteRect.eulerAngles.z);
		_audioWrapper.PlaySfx("wheel_reward", is3D: false);
		yield return new WaitForSeconds(1f);
		rewards.Clear();
		_gameSave.Roulette.RouletteRewards = rewards;
		UnsubscribeButtons();
		Show();
	}

	private void CheckResult(float angle)
	{
		if (angle > 330f || angle < 30f)
		{
			_metaGameHelper.AddCoins(rewards[1]);
			_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
		}
		if (angle > 30f && angle < 90f)
		{
			_metaGameHelper.AddGems(rewards[0]);
			_popCurrencySpawner.CreateEffect(CurrencyType.Gems);
		}
		if (angle > 90f && angle < 150f)
		{
			_metaGameHelper.AddCoins(rewards[3]);
			_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
		}
		if (angle > 150f && angle < 210f)
		{
			_metaGameHelper.AddGems(rewards[2]);
			_popCurrencySpawner.CreateEffect(CurrencyType.Gems);
		}
		if (angle > 210f && angle < 270f)
		{
			_metaGameHelper.AddCoins(rewards[5]);
			_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
		}
		if (angle > 270f && angle < 330f)
		{
			_metaGameHelper.AddGems(rewards[4]);
			_popCurrencySpawner.CreateEffect(CurrencyType.Gems);
		}
	}

	private void ChangeCurrentActiveButton()
	{
		if (!_gameSave.Roulette.IsUseFreeSpin)
		{
			string buttonLocaleText = _localizationManager.GetText("btn_roulette_spin") ?? "";
			_rouletteButtonContainer.ActiveButton(RouletteButtonType.FreeSpinButton, buttonLocaleText);
		}
		else if (_gameSave.Roulette.TryCount > 0)
		{
			string buttonLocaleText2 = string.Format("{0} ({1}/5)", _localizationManager.GetText("btn_roulette_spin"), _gameSave.Roulette.TryCount);
			_rouletteButtonContainer.ActiveButton(RouletteButtonType.AdsButton, buttonLocaleText2);
		}
		else
		{
			string buttonLocaleText3 = _localizationManager.GetText("btn_roulette_refresh") ?? "";
			_rouletteButtonContainer.ActiveButton(RouletteButtonType.CompleteByGemsButton, buttonLocaleText3);
		}
	}

	private void SubscribeButtons()
	{
		_closedButton.onClick.AddListener(Hide);
		_rouletteButtonContainer.GetButtonItem(RouletteButtonType.CompleteByGemsButton).Button.onClick.AddListener(ByGemsClick);
		_rouletteButtonContainer.GetButtonItem(RouletteButtonType.FreeSpinButton).Button.onClick.AddListener(FreeClick);
		_rouletteButtonContainer.GetButtonItem(RouletteButtonType.AdsButton).Button.onClick.AddListener(AdsClick);
	}

	private void UnsubscribeButtons()
	{
		_closedButton.onClick.RemoveAllListeners();
		_rouletteButtonContainer.UnsubscribeAllButtons();
	}
}
