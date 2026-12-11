using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SkillInfoPanel : UIPanel
{
	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private Image[] iconImages;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private TextMeshProUGUI levelNextText;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI descriptionText;

	[SerializeField]
	private Button upgradeButton;

	[SerializeField]
	private TextMeshProUGUI upgradeCoinsCostTextEnough;

	[SerializeField]
	private TextMeshProUGUI upgradeCoinsCostTextNotEnough;

	[SerializeField]
	private TextMeshProUGUI upgradeScrollsCostTextEnough;

	[SerializeField]
	private TextMeshProUGUI upgradeScrollsCostTextNotEnough;

	[SerializeField]
	private Button buyButton;

	[SerializeField]
	private TextMeshProUGUI buyCoinsCostTextEnough;

	[SerializeField]
	private TextMeshProUGUI buyCoinsCostTextNotEnough;

	[SerializeField]
	private TextMeshProUGUI buyScrollsCostTextEnough;

	[SerializeField]
	private TextMeshProUGUI buyScrollsCostTextNotEnough;

	[SerializeField]
	private GameObject upgradeBuyPanel;

	[SerializeField]
	private GameObject newLevelPanel;

	private SignalBus _signalBus;

	private LocalizationManager _localizationManager;

	private HeroAbilityService _heroAbilityService;

	private MetaGameHelper _metaGameHelper;

	private CustomHeroService _customHeroService;

	private CustomHero _selectedHero;

	private HeroAbilitySlot _selectedSlot;

	private HeroAbility _selectedAbility;

	private int _upgradeDelta;

	private bool _justForInfo;

	[Inject]
	public void Construct(SignalBus signalBus, LocalizationManager localizationManager, HeroAbilityService heroAbilityService, MetaGameHelper metaGameHelper, CustomHeroService customHeroService)
	{
		_signalBus = signalBus;
		_localizationManager = localizationManager;
		_heroAbilityService = heroAbilityService;
		_metaGameHelper = metaGameHelper;
		_customHeroService = customHeroService;
	}

	private void Start()
	{
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		upgradeButton.onClick.AddListener(OnButtonUpgradeClick);
		buyButton.onClick.AddListener(OnButtonBuyClick);
		_signalBus.Subscribe<ISignalCurrencyChanged>(UpdateUpgradeAndBuyButtons);
		_signalBus.Subscribe<SignalHeroAbilityUpgraded>(UpdateAbilityLevel);
		_signalBus.Subscribe<SignalHeroAbilityUpgraded>(UpdateUpgradeAndBuyButtons);
		_signalBus.Subscribe<SignalHeroAbilityBought>(UpdateUpgradeAndBuyButtons);
	}

	public override void Show()
	{
		base.Show();
		UpdateView();
		_signalBus.Fire<SignalOpenSkillInfoPanel>();
	}

	public override void Hide()
	{
		base.Hide();
		SetData(null, null, null, 1, justForInfo: false);
		_signalBus.Fire<SignalCloseSkillInfoPanel>();
	}

	public void SetData(CustomHero hero, HeroAbilitySlot slot, HeroAbility ability, int upgradeDelta, bool justForInfo)
	{
		_selectedHero = hero;
		_selectedSlot = slot;
		_selectedAbility = ability;
		_upgradeDelta = upgradeDelta;
		_justForInfo = justForInfo;
	}

	private void UpdateView()
	{
		Image[] array = iconImages;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sprite = _heroAbilityService.GetIconSprite(_selectedAbility.id);
		}
		UpdateAbilityLevel();
		nameText.text = _heroAbilityService.GetLocalizedName(_selectedAbility.id);
		descriptionText.text = _heroAbilityService.GetLocalizedDescription(_selectedAbility.id);
		UpdateUpgradeAndBuyButtons();
	}

	private void OnButtonUpgradeClick()
	{
		if (_heroAbilityService.IsReadyToUpgrade(_selectedAbility.level, _upgradeDelta))
		{
			_heroAbilityService.UpgradeAbility(_selectedHero, _selectedAbility, _upgradeDelta);
		}
	}

	private void OnButtonBuyClick()
	{
		if (_heroAbilityService.IsReadyToBuy(_upgradeDelta))
		{
			_heroAbilityService.BuyAbility(_selectedHero, _selectedSlot, _selectedAbility, _upgradeDelta);
			_uiService.HidePanelBypassStack<SkillAddingPanel>();
			_uiService.PopPanel();
		}
	}

	private void UpdateAbilityLevel()
	{
		if (_selectedAbility != null)
		{
			HeroAbilityRarityType rarity = _heroAbilityService.GetInfo(_selectedAbility.id).Rarity;
			if (_selectedSlot.ability == null)
			{
				levelText.text = string.Format(_localizationManager.GetText("level"), _upgradeDelta);
				return;
			}
			int finalHeroAbilityLevel = _customHeroService.GetFinalHeroAbilityLevel(_selectedHero.characteristics, rarity, _selectedAbility.level);
			levelText.text = string.Format(_localizationManager.GetText("level"), finalHeroAbilityLevel);
			levelNextText.text = string.Format(_localizationManager.GetText("level"), finalHeroAbilityLevel + _upgradeDelta);
		}
	}

	private void UpdateUpgradeAndBuyButtons()
	{
		upgradeBuyPanel.SetActive(!_justForInfo);
		newLevelPanel.SetActive(!_justForInfo);
		if (_selectedAbility == null)
		{
			return;
		}
		if (_selectedSlot.ability == null)
		{
			upgradeButton.gameObject.SetActive(value: false);
			buyButton.gameObject.SetActive(value: true);
			newLevelPanel.SetActive(value: false);
			List<(CurrencyType, BigInteger)> upgradeCost = _heroAbilityService.GetUpgradeCost(0, _upgradeDelta);
			buyCoinsCostTextEnough.gameObject.SetActive(_metaGameHelper.GetCoins() >= upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2);
			buyCoinsCostTextNotEnough.gameObject.SetActive(_metaGameHelper.GetCoins() < upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2);
			buyScrollsCostTextEnough.gameObject.SetActive(_metaGameHelper.GetSkillScrolls() >= upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.SkillScrolls).Item2);
			buyScrollsCostTextNotEnough.gameObject.SetActive(_metaGameHelper.GetSkillScrolls() < upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.SkillScrolls).Item2);
			buyCoinsCostTextEnough.text = upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2.Format();
			buyCoinsCostTextNotEnough.text = upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2.Format();
			buyScrollsCostTextEnough.text = upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.SkillScrolls).Item2.Format();
			buyScrollsCostTextNotEnough.text = upgradeCost.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.SkillScrolls).Item2.Format();
			buyButton.interactable = _heroAbilityService.IsReadyToBuy(_upgradeDelta);
		}
		else
		{
			upgradeButton.gameObject.SetActive(value: true);
			buyButton.gameObject.SetActive(value: false);
			newLevelPanel.SetActive(value: true);
			List<(CurrencyType, BigInteger)> upgradeCost2 = _heroAbilityService.GetUpgradeCost(_selectedAbility.level, _upgradeDelta);
			upgradeCoinsCostTextEnough.gameObject.SetActive(_metaGameHelper.GetCoins() >= upgradeCost2.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2);
			upgradeCoinsCostTextNotEnough.gameObject.SetActive(_metaGameHelper.GetCoins() < upgradeCost2.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2);
			upgradeScrollsCostTextEnough.gameObject.SetActive(_metaGameHelper.GetSkillScrolls() >= upgradeCost2.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.SkillScrolls).Item2);
			upgradeScrollsCostTextNotEnough.gameObject.SetActive(_metaGameHelper.GetSkillScrolls() < upgradeCost2.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.SkillScrolls).Item2);
			upgradeCoinsCostTextEnough.text = upgradeCost2.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2.Format();
			upgradeCoinsCostTextNotEnough.text = upgradeCost2.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2.Format();
			upgradeScrollsCostTextEnough.text = upgradeCost2.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.SkillScrolls).Item2.Format();
			upgradeScrollsCostTextNotEnough.text = upgradeCost2.First(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.SkillScrolls).Item2.Format();
			upgradeButton.interactable = _heroAbilityService.IsReadyToUpgrade(_selectedAbility.level, _upgradeDelta);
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
