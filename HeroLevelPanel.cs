using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class HeroLevelPanel : UIPanel
{
	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private TextMeshProUGUI heroNameText;

	[SerializeField]
	private Button upgradeButton;

	[SerializeField]
	private Image[] classImages;

	[SerializeField]
	private TextMeshProUGUI beforeLevelText;

	[SerializeField]
	private TextMeshProUGUI beforePowerText;

	[SerializeField]
	private TextMeshProUGUI afterLevelText;

	[SerializeField]
	private TextMeshProUGUI afterPowerText;

	[SerializeField]
	private TextMeshProUGUI upgradeCoinsCostTextEnough;

	[SerializeField]
	private TextMeshProUGUI upgradeCoinsCostTextNotEnough;

	[SerializeField]
	private TextMeshProUGUI upgradeScrollsCostTextEnough;

	[SerializeField]
	private TextMeshProUGUI upgradeScrollsCostTextNotEnough;

	private SignalBus _signalBus;

	private CustomHeroService _customHeroService;

	private HeroNamesService _heroNamesService;

	private MetaGameHelper _metaGameHelper;

	private ResourceLoader _resourceLoader;

	private CustomHero _selectedHero;

	private int _upgradeDelta;

	[Inject]
	public void Construct(SignalBus signalBus, CustomHeroService customHeroService, HeroNamesService heroNamesService, MetaGameHelper metaGameHelper, ResourceLoader resourceLoader)
	{
		_signalBus = signalBus;
		_customHeroService = customHeroService;
		_heroNamesService = heroNamesService;
		_metaGameHelper = metaGameHelper;
		_resourceLoader = resourceLoader;
	}

	private void Start()
	{
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		upgradeButton.onClick.AddListener(OnButtonUpgradeClick);
		_signalBus.Subscribe<ISignalCurrencyChanged>(UpdateUpgradeButton);
		_signalBus.Subscribe<SignalHeroUpgraded>(() =>
		{
			UpdateDescriptionView();
			UpdateUpgradeButton();
		});
	}

	public override void Show()
	{
		base.Show();
		UpdateView();
		_signalBus.Fire<SignalOpenHeroLevelPanel>();
	}

	public override void Hide()
	{
		base.Hide();
		SetData(null, 1);
		_signalBus.Fire<SignalCloseHeroLevelPanel>();
	}

	public void SetData(CustomHero hero, int upgradeDelta)
	{
		_selectedHero = hero;
		_upgradeDelta = upgradeDelta;
	}

	private void UpdateView()
	{
		if (_selectedHero != null)
		{
			CustomHeroCharacteristics characteristics = _selectedHero.characteristics;
			heroNameText.text = _heroNamesService.GetLocalizedHeroName(characteristics.nameIndex, characteristics.gender);
			UpdateDescriptionView();
			UpdateUpgradeButton();
		}
	}

	private void UpdateDescriptionView()
	{
		if (_selectedHero != null)
		{
			CustomHeroCharacteristics characteristics = _selectedHero.characteristics;
			Image[] array = classImages;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].sprite = _resourceLoader.GetHeroClassIconSprite(characteristics.heroClass);
			}
			int level = characteristics.level;
			int level2 = level + _upgradeDelta;
			beforeLevelText.text = level.ToString();
			beforePowerText.text = _customHeroService.GetFinalHeroPower(characteristics.equipmentSlots, characteristics.basePower, level).ToString();
			afterLevelText.text = level2.ToString();
			afterPowerText.text = _customHeroService.GetFinalHeroPower(characteristics.equipmentSlots, characteristics.basePower, level2).ToString();
		}
	}

	private void UpdateUpgradeButton()
	{
		if (_selectedHero != null)
		{
			List<(CurrencyType, BigInteger)> upgradeCost = _customHeroService.GetUpgradeCost(_selectedHero.characteristics.level, _upgradeDelta);
			upgradeCoinsCostTextEnough.gameObject.SetActive(_metaGameHelper.GetCoins() >= upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2);
			upgradeCoinsCostTextNotEnough.gameObject.SetActive(_metaGameHelper.GetCoins() < upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2);
			upgradeScrollsCostTextEnough.gameObject.SetActive(_metaGameHelper.GetHeroScrolls() >= upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.HeroScrolls).Item2);
			upgradeScrollsCostTextNotEnough.gameObject.SetActive(_metaGameHelper.GetHeroScrolls() < upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.HeroScrolls).Item2);
			upgradeCoinsCostTextEnough.text = upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2.Format();
			upgradeCoinsCostTextNotEnough.text = upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2.Format();
			upgradeScrollsCostTextEnough.text = upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.HeroScrolls).Item2.Format();
			upgradeScrollsCostTextNotEnough.text = upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.HeroScrolls).Item2.Format();
			upgradeButton.gameObject.SetActive(!_customHeroService.IsHeroMaxLevel(_selectedHero));
			upgradeButton.interactable = _customHeroService.IsEnoughCurrenciesToUpgradeHero(_selectedHero, _upgradeDelta);
		}
	}

	private void OnButtonUpgradeClick()
	{
		if (_customHeroService.IsEnoughCurrenciesToUpgradeHero(_selectedHero, _upgradeDelta))
		{
			_customHeroService.UpgradeHero(_selectedHero, _upgradeDelta);
		}
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}
}
