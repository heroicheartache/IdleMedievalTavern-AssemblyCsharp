using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BonusContainer : MonoBehaviour
{
	[SerializeField]
	private Button customerBonusButton;

	[SerializeField]
	private Image customerBonusProgressBar;

	[SerializeField]
	private Button energyBonusButton;

	[SerializeField]
	private Image energyBonusProgressBar;

	[SerializeField]
	private Button caravan01Button;

	[SerializeField]
	private Image caravan01ProgressBar;

	[SerializeField]
	private Button caravan02Button;

	[SerializeField]
	private Image caravan02ProgressBar;

	[SerializeField]
	private Button goldBonusButton;

	[SerializeField]
	private Image goldBonusProgressBar;

	[SerializeField]
	private TextMeshProUGUI goldBonusDurationText;

	[SerializeField]
	private GameObject goldBonusCurrent;

	[SerializeField]
	private TextMeshProUGUI goldBonusCurrentText;

	[SerializeField]
	private UITweener customerBonusTweener;

	[SerializeField]
	private UITweener energyBonusTweener;

	[SerializeField]
	private UITweener goldBonusTweener;

	[SerializeField]
	private UITweener caravan01Tweener;

	[SerializeField]
	private UITweener caravan02Tweener;

	private UIService _uiService;

	private SignalBus _signalBus;

	private GameBonusService _gameBonusService;

	private LocalizationManager _localizationManager;

	private AnalyticsService _analytics;

	private float _lastUpdateBonusesTime;

	private bool _isCustomerBonusAnim = true;

	private bool _isEnergyBonusAnim = true;

	private bool _isGoldBonusAnim = true;

	private bool _isCaravan01Anim = true;

	private bool _isCaravan02Anim = true;

	private bool _isFirstSignalCaravan01 = true;

	private bool _isFirstSignalCaravan02 = true;

	[Inject]
	public void Construct(UIService uiService, GameBonusService gameBonusService, SignalBus signalBus, LocalizationManager localizationManager, AnalyticsService analytics)
	{
		_signalBus = signalBus;
		_uiService = uiService;
		_gameBonusService = gameBonusService;
		_localizationManager = localizationManager;
		_analytics = analytics;
		signalBus.Subscribe<SignalGameBonusCooldownChanged>(UpdateBonuses);
		signalBus.Subscribe<SignalGameBonusTimeLimitChanged>(UpdateBonuses);
		signalBus.Subscribe<SignalGameBonusActiveChanged>(UpdateBonuses);
	}

	private void Start()
	{
		UpdateBonuses();
		customerBonusButton.onClick.AddListener(GetCustomerBonusButtonClick);
		energyBonusButton.onClick.AddListener(GetEnergyBonusButtonClick);
		goldBonusButton.onClick.AddListener(GetGoldBonusButtonClick);
		caravan01Button.onClick.AddListener(Caravan01ButtonClick);
		caravan02Button.onClick.AddListener(Caravan02ButtonClick);
	}

	private void Update()
	{
		if (Time.time - _lastUpdateBonusesTime >= 1f)
		{
			UpdateBonuses();
		}
	}

	private void GetCustomerBonusButtonClick()
	{
		_uiService.OpenPanel<AdsInviteGuestsPanel>();
		_gameBonusService.AddCooldown(GameBonusType.CustomerBonus);
		_isCustomerBonusAnim = true;
	}

	private void GetEnergyBonusButtonClick()
	{
		_uiService.OpenPanel<AdsFillEnergyPanel>();
		_gameBonusService.AddCooldown(GameBonusType.EnergyBonus);
		_isEnergyBonusAnim = true;
	}

	private void GetGoldBonusButtonClick()
	{
		_uiService.OpenPanel<AdsIncreaseProfitPanel>();
		_gameBonusService.AddCooldown(GameBonusType.GoldBonus);
		_isEnergyBonusAnim = true;
	}

	private void Caravan01ButtonClick()
	{
		_uiService.OpenPanel<CaravanPanel>();
		_gameBonusService.AddCooldown(GameBonusType.Caravan01);
		_isCaravan01Anim = true;
	}

	private void Caravan02ButtonClick()
	{
		_uiService.OpenPanel<CaravanPanel>();
		_gameBonusService.AddCooldown(GameBonusType.Caravan02);
		_isCaravan02Anim = true;
	}

	private void UpdateBonuses()
	{
		customerBonusButton.gameObject.SetActive(!_gameBonusService.IsCooldown(GameBonusType.CustomerBonus) && _analytics.IsCanShowAds());
		customerBonusProgressBar.fillAmount = _gameBonusService.GetTimeLimit(GameBonusType.CustomerBonus) / 120f;
		if (customerBonusButton.gameObject.activeSelf && _isCustomerBonusAnim)
		{
			_isCustomerBonusAnim = false;
			customerBonusTweener.PlayForward();
		}
		energyBonusButton.gameObject.SetActive(!_gameBonusService.IsCooldown(GameBonusType.EnergyBonus) && _analytics.IsCanShowAds());
		energyBonusProgressBar.fillAmount = _gameBonusService.GetTimeLimit(GameBonusType.EnergyBonus) / 120f;
		if (energyBonusButton.gameObject.activeSelf && _isEnergyBonusAnim)
		{
			_isEnergyBonusAnim = false;
			energyBonusTweener.PlayForward();
		}
		goldBonusButton.gameObject.SetActive(!_gameBonusService.IsCooldown(GameBonusType.GoldBonus) && !_gameBonusService.IsActive(GameBonusType.GoldBonus));
		goldBonusProgressBar.fillAmount = _gameBonusService.GetTimeLimit(GameBonusType.GoldBonus) / 120f;
		TimeSpan timeSpan = TimeSpan.FromSeconds(1800.0);
		goldBonusDurationText.text = string.Format("{0}{1}", (int)timeSpan.TotalMinutes, _localizationManager.GetText("min"));
		if (goldBonusButton.gameObject.activeSelf && _isGoldBonusAnim)
		{
			_isGoldBonusAnim = false;
			goldBonusTweener.PlayForward();
		}
		goldBonusCurrent.SetActive(_gameBonusService.IsActive(GameBonusType.GoldBonus));
		TimeSpan timeSpan2 = TimeSpan.FromSeconds(_gameBonusService.GetActiveBonusRemainingTime(GameBonusType.GoldBonus));
		goldBonusCurrentText.text = timeSpan2.ToString("mm\\:ss");
		caravan01Button.gameObject.SetActive(!_gameBonusService.IsCooldown(GameBonusType.Caravan01));
		caravan01ProgressBar.fillAmount = _gameBonusService.GetTimeLimit(GameBonusType.Caravan01) / 120f;
		if (caravan01Button.gameObject.activeSelf && _isCaravan01Anim)
		{
			_isCaravan01Anim = false;
			_isFirstSignalCaravan01 = true;
			_signalBus.Fire(new SignalCaravanAppear(0));
			caravan01Tweener.PlayForward();
		}
		else if (!caravan01Button.gameObject.activeSelf && _isFirstSignalCaravan01)
		{
			_isCaravan01Anim = true;
			_isFirstSignalCaravan01 = false;
			_signalBus.Fire(new SignalCaravanDisappear(0));
		}
		caravan02Button.gameObject.SetActive(!_gameBonusService.IsCooldown(GameBonusType.Caravan02));
		caravan02ProgressBar.fillAmount = _gameBonusService.GetTimeLimit(GameBonusType.Caravan02) / 120f;
		if (caravan02Button.gameObject.activeSelf && _isCaravan02Anim)
		{
			_isCaravan02Anim = false;
			_isFirstSignalCaravan02 = true;
			_signalBus.Fire(new SignalCaravanAppear(1));
			caravan02Tweener.PlayForward();
		}
		else if (!caravan02Button.gameObject.activeSelf && _isFirstSignalCaravan02)
		{
			_isCaravan02Anim = true;
			_isFirstSignalCaravan02 = false;
			_signalBus.Fire(new SignalCaravanDisappear(1));
		}
		_lastUpdateBonusesTime = Time.time;
	}
}
