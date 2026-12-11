using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class QuestGiverPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI questTitle;

	[SerializeField]
	private Image questImage;

	[SerializeField]
	private TextMeshProUGUI questDescription;

	[SerializeField]
	private TextMeshProUGUI takeQuestValue;

	[SerializeField]
	private TextMeshProUGUI[] increaseGemsCostValue;

	[SerializeField]
	private TextMeshProUGUI[] convinceGemsHeroValue;

	[SerializeField]
	private TextMeshProUGUI[] increaseCostValue;

	[SerializeField]
	private TextMeshProUGUI[] convinceHeroValue;

	[SerializeField]
	private TextMeshProUGUI energyRewardValue;

	[SerializeField]
	private Image questClassImage;

	[SerializeField]
	private TextMeshProUGUI questClassValue;

	[SerializeField]
	private TextMeshProUGUI questLevelValue;

	[SerializeField]
	private Image heroClassImage;

	[SerializeField]
	private TextMeshProUGUI heroClassValue;

	[SerializeField]
	private TextMeshProUGUI heroLevelValue;

	[SerializeField]
	private GameObject increaseGemsCostButton;

	[SerializeField]
	private GameObject increaseCostButton;

	[SerializeField]
	private GameObject increaseCostButtonCostContainer;

	[SerializeField]
	private GameObject increaseCostButtonRewardIcon;

	[SerializeField]
	private GameObject convinceGemsButton;

	[SerializeField]
	private GameObject convinceButton;

	[SerializeField]
	private GameObject convinceButtonCostContainer;

	[SerializeField]
	private GameObject convinceButtonRewardIcon;

	[SerializeField]
	private GameObject takeQuestButton;

	[SerializeField]
	private GameObject rejectQuestButton;

	[SerializeField]
	private Color matchColor;

	[SerializeField]
	private Color notMatchColor;

	[SerializeField]
	private Sprite warriorImage;

	[SerializeField]
	private Sprite rangerImage;

	[SerializeField]
	private Sprite saboteurImage;

	private LocalizationManager _localizationManager;

	private ResourceLoader _resourceLoader;

	private MetaGameHelper _metaGameHelper;

	private GameBonusService _gameBonusService;

	private SignalBus _signalBus;

	private PopCurrencySpawner _popCurrencySpawner;

	private DailyTaskService _dailyTaskService;

	private SteamAchievments _steamAchievments;

	private QuestGiverObject _questGiverObject;

	private HeroObject _heroObject;

	private GameSave _gameSave;

	private PurchaseManager _purchaseManager;

	private AdvertisementService _advertisementService;

	private AnalyticsService _analytics;

	private int _convinceLevelDifference = 1;

	private int _questFeeMultiplier = 1;

	private bool _isCanIncreaseCost = true;

	private bool _isQuestTook;

	public bool IsQuestTook => _isQuestTook;

	[Inject]
	public void Construct(UIService uiService, LocalizationManager localizationManager, ResourceLoader resourceLoader, SignalBus signalBus, MetaGameHelper metaGameHelper, GameBonusService gameBonusService, GameSave gameSave, PurchaseManager purchaseManager, AdvertisementService advertisementService, AnalyticsService analytics, PopCurrencySpawner popCurrencySpawner, SteamAchievments steamAchievments, DailyTaskService dailyTaskService)
	{
		_uiService = uiService;
		_localizationManager = localizationManager;
		_resourceLoader = resourceLoader;
		_signalBus = signalBus;
		_metaGameHelper = metaGameHelper;
		_gameBonusService = gameBonusService;
		_gameSave = gameSave;
		_purchaseManager = purchaseManager;
		_advertisementService = advertisementService;
		_analytics = analytics;
		_popCurrencySpawner = popCurrencySpawner;
		_steamAchievments = steamAchievments;
		_dailyTaskService = dailyTaskService;
		_signalBus.Subscribe<ISignalEnergyChanged>(OnEnergyChanged);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalOpenQuestGiverPanel>();
	}

	public void Init(QuestGiverObject questGiverObject, HeroObject heroObject)
	{
		HeroCharacteristics heroCharacteristics = heroObject.HeroCharacteristics;
		increaseCostButtonCostContainer.SetActive(value: true);
		increaseCostButtonRewardIcon.SetActive(value: false);
		convinceButtonCostContainer.SetActive(value: true);
		convinceButtonRewardIcon.SetActive(value: false);
		if (_gameSave.Tutorial.TutorialStage == 3)
		{
			QuestConfig questConfig = questGiverObject.QuestConfig;
			questConfig.Class = QuestHeroClass.All;
			questGiverObject.QuestConfig = questConfig;
			questGiverObject.SetCustomerLevel(heroObject.Level);
		}
		_isQuestTook = false;
		_questFeeMultiplier = ((!_gameSave.SimpleValues.GetPurchaseState(PurchaseManager.RealGoods.ManagerCommandor)) ? 1 : 2);
		_questGiverObject = questGiverObject;
		_heroObject = heroObject;
		questTitle.text = _localizationManager.GetText(questGiverObject.QuestConfig.Title);
		questImage.sprite = _resourceLoader.GetQuestSprite(questGiverObject.QuestConfig.Image);
		questDescription.text = _localizationManager.GetText(questGiverObject.QuestConfig.Text);
		takeQuestValue.text = (_questGiverObject.QuestFee * _questFeeMultiplier).Format();
		TextMeshProUGUI[] array = increaseCostValue;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = questGiverObject.IncreaseQuestFeeCost.ToString();
		}
		array = convinceHeroValue;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = questGiverObject.ConvinceCost.ToString();
		}
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.QuestRewardX2, ref price);
		array = increaseGemsCostValue;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = price[CurrencyType.Gems].Format();
		}
		price.Clear();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.QuestConvince, ref price);
		array = convinceGemsHeroValue;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = price[CurrencyType.Gems].Format();
		}
		energyRewardValue.text = "+" + questGiverObject.TakeQuestEnergyReward;
		if (questGiverObject.QuestConfig.Class == QuestHeroClass.Saboteur)
		{
			questClassImage.sprite = saboteurImage;
		}
		else if (questGiverObject.QuestConfig.Class == QuestHeroClass.Ranger)
		{
			questClassImage.sprite = rangerImage;
		}
		else
		{
			questClassImage.sprite = warriorImage;
		}
		if (heroCharacteristics.heroClass == HeroClassType.Saboteur)
		{
			heroClassImage.sprite = saboteurImage;
		}
		else if (heroCharacteristics.heroClass == HeroClassType.Ranger)
		{
			heroClassImage.sprite = rangerImage;
		}
		else
		{
			heroClassImage.sprite = warriorImage;
		}
		questClassValue.text = _localizationManager.GetText(GetQuestHeroClassKey(questGiverObject.QuestConfig.Class));
		questLevelValue.text = questGiverObject.RequiredHeroLevel.ToString();
		heroClassValue.text = _localizationManager.GetText(GetHeroClassKey(heroCharacteristics.heroClass));
		heroClassValue.color = ((((uint)questGiverObject.QuestConfig.Class & (uint)heroCharacteristics.heroClass) == (uint)heroCharacteristics.heroClass) ? matchColor : notMatchColor);
		heroLevelValue.text = heroObject.Level.ToString();
		heroLevelValue.color = ((questGiverObject.RequiredHeroLevel <= heroObject.Level) ? matchColor : notMatchColor);
		_ = questGiverObject.QuestConfig;
		_ = heroCharacteristics.heroClass;
		_ = heroCharacteristics.heroClass;
		_ = questGiverObject.RequiredHeroLevel;
		_ = heroObject.Level;
		bool flag = ((uint)questGiverObject.QuestConfig.Class & (uint)heroCharacteristics.heroClass) != (uint)heroCharacteristics.heroClass || questGiverObject.RequiredHeroLevel > heroObject.Level;
		bool flag2 = flag;
		convinceGemsButton.SetActive(flag2);
		convinceButton.SetActive(flag2);
		convinceButton.GetComponent<Button>().interactable = _metaGameHelper.GetEnergy() >= questGiverObject.ConvinceCost;
		increaseGemsCostButton.SetActive(!flag && _isCanIncreaseCost);
		increaseCostButton.SetActive(!flag && _isCanIncreaseCost);
		increaseCostButton.GetComponent<Button>().interactable = _metaGameHelper.GetEnergy() >= questGiverObject.IncreaseQuestFeeCost;
		takeQuestButton.SetActive(!flag);
		rejectQuestButton.SetActive(flag);
		if (_gameSave.Tutorial.TutorialStage == 3 && _isCanIncreaseCost)
		{
			takeQuestButton.SetActive(value: false);
		}
		if (flag2)
		{
			_signalBus.Fire<SignalQuestReadyToConvince>();
		}
	}

	private void OnButtonConvinceGemsClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.QuestConvince, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnConvinceCostByGemsFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.QuestConvince);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnConvinceCostByGemsFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.QuestConvince)
		{
			return;
		}
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnConvinceCostByGemsFinished;
		await Task.Delay(500);
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			ConvinceFinish();
		}
	}

	public void OnButtonConvinceClick()
	{
		if (_metaGameHelper.GetEnergy() >= _questGiverObject.ConvinceCost)
		{
			_signalBus.Unsubscribe<ISignalEnergyChanged>(OnEnergyChanged);
			_metaGameHelper.RemoveEnergy(_questGiverObject.ConvinceCost);
			_signalBus.Subscribe<ISignalEnergyChanged>(OnEnergyChanged);
			ConvinceFinish();
		}
	}

	private void ConvinceByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= ConvinceByAdsSuccess;
		if (isSuccess)
		{
			ConvinceFinish();
		}
	}

	private void ConvinceFinish()
	{
		HeroCharacteristics heroCharacteristics = _heroObject.HeroCharacteristics;
		heroCharacteristics.level = _questGiverObject.RequiredHeroLevel;
		_heroObject.SetCharacteristics(heroCharacteristics);
		QuestConfig questConfig = _questGiverObject.QuestConfig;
		questConfig.Class = (QuestHeroClass)heroCharacteristics.heroClass;
		_questGiverObject.QuestConfig = questConfig;
		_isCanIncreaseCost = false;
		Init(_questGiverObject, _heroObject);
	}

	private void OnButtonIncreaseGemsCostClick()
	{
		Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
		PricesAndRewards.GetPrice(PurchaseManager.VirtualGoods.QuestRewardX2, ref price);
		if (_metaGameHelper.GetGems() >= price[CurrencyType.Gems])
		{
			_uiService.OpenPanelBypassStack<SpinnerPanel>();
			_purchaseManager.OnPurchasingVirtualGoodsFinished += OnIncreaseCostByGemsFinished;
			_purchaseManager.Purchase(PurchaseManager.VirtualGoods.QuestRewardX2);
		}
		else
		{
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
		}
	}

	private async void OnIncreaseCostByGemsFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		if (value != PurchaseManager.VirtualGoods.QuestRewardX2)
		{
			return;
		}
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnIncreaseCostByGemsFinished;
		await Task.Delay(500);
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> price = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetPrice(value, ref price);
			_metaGameHelper.RemoveCurrencies(price.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			IncreaseCostFinish();
		}
	}

	public void OnButtonIncreaseCostClick()
	{
		if (_metaGameHelper.GetEnergy() >= _questGiverObject.IncreaseQuestFeeCost)
		{
			_signalBus.Unsubscribe<ISignalEnergyChanged>(OnEnergyChanged);
			_metaGameHelper.RemoveEnergy(_questGiverObject.IncreaseQuestFeeCost);
			_signalBus.Subscribe<ISignalEnergyChanged>(OnEnergyChanged);
			IncreaseCostFinish();
		}
	}

	private void IncreaseCostByAdsSuccess(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= IncreaseCostByAdsSuccess;
		if (isSuccess)
		{
			IncreaseCostFinish();
		}
	}

	private void IncreaseCostFinish()
	{
		_questFeeMultiplier *= 2;
		takeQuestValue.text = (_questGiverObject.QuestFee * _questFeeMultiplier).Format();
		increaseGemsCostButton.SetActive(value: false);
		increaseCostButton.SetActive(value: false);
		if (_gameSave.Tutorial.TutorialStage == 3)
		{
			takeQuestButton.SetActive(value: true);
		}
		_signalBus.Fire<SignalQuestIncreaseCost>();
	}

	public void OnButtonTakeQuestClick()
	{
		_metaGameHelper.AddCoinsFromCustomer(_questGiverObject.transform.position, _questGiverObject.QuestFee * _questFeeMultiplier * ((!_gameBonusService.IsActive(GameBonusType.GoldBonus)) ? 1 : 2));
		_metaGameHelper.AddEnergy(_questGiverObject.TakeQuestEnergyReward);
		_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
		_popCurrencySpawner.CreateEffect(CurrencyType.Energy);
		_isCanIncreaseCost = true;
		_isQuestTook = true;
		_dailyTaskService.AddTaskValue(DailyTaskType.Quest);
		_uiService.PopPanel();
		_signalBus.Fire<SignalQuestAccept>();
		_steamAchievments.UpdateAchievment("award_quests", 1);
		_analytics.SendQuestStatusEvent("complete", "core", _gameSave.Currencies.Rating.ToString());
	}

	public void OnButtonRejectQuest()
	{
		_isCanIncreaseCost = true;
		_uiService.PopPanel();
		_analytics.SendQuestStatusEvent("rejected", "core", _gameSave.Currencies.Rating.ToString());
	}

	public override void OnButtonCloseClicked()
	{
	}

	private void OnEnergyChanged()
	{
		if (_questGiverObject != null && _heroObject != null)
		{
			Init(_questGiverObject, _heroObject);
		}
	}

	private string GetQuestHeroClassKey(QuestHeroClass questHeroClass)
	{
		return questHeroClass switch
		{
			QuestHeroClass.Knight => "class_warrior", 
			QuestHeroClass.Ranger => "class_ranger", 
			QuestHeroClass.Saboteur => "class_saboteur", 
			QuestHeroClass.All => "class_any", 
			_ => throw new ArgumentOutOfRangeException("QuestHeroClass", questHeroClass, null), 
		};
	}

	private string GetHeroClassKey(HeroClassType heroClass)
	{
		return heroClass switch
		{
			HeroClassType.Knight => "class_warrior", 
			HeroClassType.Ranger => "class_ranger", 
			HeroClassType.Saboteur => "class_saboteur", 
			_ => throw new ArgumentOutOfRangeException("HeroClassType", heroClass, null), 
		};
	}
}
