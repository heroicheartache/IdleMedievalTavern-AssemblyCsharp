using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TopPanel : UIPanel
{
	private SignalBus _signalBus;

	private ConfigManager _configManager;

	private MetaGameHelper _metaGameHelper;

	private EnergyRestorer _energyRestorer;

	private bool scrollsShowed;

	private bool scrollsShowedPrev;

	[SerializeField]
	private TextMeshProUGUI ratingText;

	[SerializeField]
	private TextMeshProUGUI energyText;

	[SerializeField]
	private TextMeshProUGUI coinsText;

	[SerializeField]
	private TextMeshProUGUI gemsText;

	[SerializeField]
	private TextMeshProUGUI heroScrollsText;

	[SerializeField]
	private TextMeshProUGUI skillsScrollsText;

	[SerializeField]
	private TextMeshProUGUI energyRestoreTime;

	[SerializeField]
	private GameObject energyRestoreObject;

	[SerializeField]
	private Image energyProgress;

	[SerializeField]
	private GameObject heroScrollPanel;

	[SerializeField]
	private GameObject skillsScrollPanel;

	[Inject]
	public void Construct(SignalBus signalBus, UIService uiService, ConfigManager configManager, MetaGameHelper metaGameHelper, EnergyRestorer energyRestorer)
	{
		_signalBus = signalBus;
		_uiService = uiService;
		_configManager = configManager;
		_metaGameHelper = metaGameHelper;
		_energyRestorer = energyRestorer;
		_signalBus.Subscribe<SignalScrollsCurrenciesShow>(ShowScrollsCurrencies);
		_signalBus.Subscribe<SignalScrollsCurrenciesHide>(HideScrollsCurrencies);
		_signalBus.Subscribe<SignalScrollsCurrenciesRestore>(RestoreScrollsCurrencies);
		_signalBus.Subscribe<ISignalCoinsChanged>(UpdateCoins);
		_signalBus.Subscribe<ISignalGemsChanged>(UpdateGems);
		_signalBus.Subscribe<ISignalRatingChanged>(UpdateRating);
		_signalBus.Subscribe<ISignalEnergyChanged>(UpdateEnergy);
		_signalBus.Subscribe<ISignalHeroScrollsChanged>(UpdateHeroScrolls);
		_signalBus.Subscribe<ISignalSkillScrollsChanged>(UpdateSkillsScrolls);
		HideScrollsCurrencies(null);
		UpdateRating(null);
		UpdateEnergy(null);
		UpdateCoins(null);
		UpdateGems(null);
		UpdateHeroScrolls(null);
		UpdateSkillsScrolls(null);
	}

	public void UpdateAll()
	{
		UpdateRating(null);
		UpdateEnergy(null);
		UpdateCoins(null);
		UpdateGems(null);
		UpdateHeroScrolls(null);
		UpdateSkillsScrolls(null);
	}

	private void ShowScrollsCurrencies(SignalScrollsCurrenciesShow signal)
	{
		heroScrollPanel.SetActive(value: true);
		skillsScrollPanel.SetActive(value: true);
		scrollsShowedPrev = scrollsShowed;
		scrollsShowed = true;
	}

	private void HideScrollsCurrencies(SignalScrollsCurrenciesHide signal)
	{
		heroScrollPanel.SetActive(value: false);
		skillsScrollPanel.SetActive(value: false);
		scrollsShowedPrev = scrollsShowed;
		scrollsShowed = false;
	}

	private void RestoreScrollsCurrencies(SignalScrollsCurrenciesRestore signal)
	{
		heroScrollPanel.SetActive(scrollsShowedPrev);
		skillsScrollPanel.SetActive(scrollsShowedPrev);
		bool flag = scrollsShowedPrev;
		scrollsShowedPrev = scrollsShowed;
		scrollsShowed = flag;
	}

	private void UpdateRating(ISignalRatingChanged signalRatingChanged)
	{
		ratingText.text = _metaGameHelper.GetRating().ToString();
	}

	private void UpdateEnergy(ISignalEnergyChanged signalEnergyChanged)
	{
		energyText.text = $"{_metaGameHelper.GetEnergy()}/{_configManager.GetMetaConfig().MaxEnergy}";
		energyProgress.fillAmount = (float)_metaGameHelper.GetEnergy().Divide(_configManager.GetMetaConfig().MaxEnergy);
	}

	private void UpdateCoins(ISignalCoinsChanged signalCoinsChanged)
	{
		coinsText.text = _metaGameHelper.GetCoins().Format();
	}

	private void UpdateGems(ISignalGemsChanged signalGemsChanged)
	{
		gemsText.text = _metaGameHelper.GetGems().ToString();
	}

	private void UpdateHeroScrolls(ISignalHeroScrollsChanged signalScrollsChanged)
	{
		heroScrollsText.text = _metaGameHelper.GetHeroScrolls().Format();
	}

	private void UpdateSkillsScrolls(ISignalSkillScrollsChanged signalScrollsChanged)
	{
		skillsScrollsText.text = _metaGameHelper.GetSkillScrolls().Format();
	}

	private void Update()
	{
		energyRestoreObject.gameObject.SetActive(_metaGameHelper.GetEnergy() < _configManager.GetMetaConfig().MaxEnergy);
		int num = (int)(_energyRestorer.RestoreTimeDown / 60f);
		int num2 = (int)(_energyRestorer.RestoreTimeDown - (float)num * 60f);
		energyRestoreTime.text = num.ToString("00") + ":" + num2.ToString("00");
	}

	public void OnCoinsClick()
	{
		if (!_uiService.GetPanel<ShopPanel>().gameObject.activeSelf)
		{
			_uiService.GetPanel<ShopPanel>().TabIndex = 0;
			_uiService.OpenPanel<ShopPanel>();
		}
		else
		{
			_uiService.GetPanel<ShopPanel>().OnTabChanged(0);
		}
	}

	public void OnGemsClick()
	{
		if (!_uiService.GetPanel<ShopPanel>().gameObject.activeSelf)
		{
			_uiService.GetPanel<ShopPanel>().TabIndex = 0;
			_uiService.OpenPanel<ShopPanel>();
		}
		else
		{
			_uiService.GetPanel<ShopPanel>().OnTabChanged(0);
		}
	}

	public void OnScrollsClick()
	{
		if (!_uiService.GetPanel<ShopPanel>().gameObject.activeSelf)
		{
			_uiService.GetPanel<ShopPanel>().TabIndex = 1;
			_uiService.OpenPanel<ShopPanel>();
		}
		else
		{
			_uiService.GetPanel<ShopPanel>().OnTabChanged(1);
		}
	}
}
