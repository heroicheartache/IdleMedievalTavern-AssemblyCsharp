using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class CaravanPanel : UIPanel
{
	[SerializeField]
	private DiningRoomObject _diningRoomObject;

	[SerializeField]
	private TextMeshProUGUI _allProfitText;

	[SerializeField]
	private BarRoomObject _barRoomObject;

	[SerializeField]
	private CaravanItem _itemDrink;

	[SerializeField]
	private CaravanItem _itemFood;

	[SerializeField]
	private Button _sellAdsButton;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private Button _sellButton;

	private BigInteger _allProfit;

	private LocalizationManager _localizationManager;

	private PopCurrencySpawner _popCurrencySpawner;

	private AdvertisementService _advertisement;

	private AnalyticsService _analyticsService;

	private SteamAchievments _steamAchievments;

	private DailyTaskService _dailyTaskService;

	private PurchaseManager _purchaseManager;

	private MetaGameHelper _metaGameHelper;

	private ConfigManager _configManager;

	private RoomsHolder _roomsHolder;

	private GameSave _gameSave;

	private const int _minCountItem = 1;

	private const int _maxCountItem = 10;

	private BigInteger _itemProfit;

	[Inject]
	public void Construct(LocalizationManager localizationManager, PopCurrencySpawner popCurrencySpawner, AdvertisementService advertisement, SteamAchievments steamAchievments, DailyTaskService dailyTaskService, AnalyticsService analyticsService, PurchaseManager purchaseManager, MetaGameHelper metaGameHelper, ConfigManager configManager, RoomsHolder roomsHolder, GameSave gameSave)
	{
		_localizationManager = localizationManager;
		_popCurrencySpawner = popCurrencySpawner;
		_analyticsService = analyticsService;
		_dailyTaskService = dailyTaskService;
		_steamAchievments = steamAchievments;
		_purchaseManager = purchaseManager;
		_metaGameHelper = metaGameHelper;
		_configManager = configManager;
		_advertisement = advertisement;
		_roomsHolder = roomsHolder;
		_gameSave = gameSave;
		SubscribeButton();
	}

	public override void Show()
	{
		if (_diningRoomObject == null)
		{
			_diningRoomObject = _roomsHolder.GetFirstOrDefaultRoom<DiningRoomObject>();
		}
		if (_barRoomObject == null)
		{
			_barRoomObject = _roomsHolder.GetFirstOrDefaultRoom<BarRoomObject>();
		}
		_sellAdsButton.gameObject.SetActive(_analyticsService.IsCanShowAds());
		_allProfit = 0;
		FoodInit();
		_allProfitText.text = _allProfit.Format();
		base.Show();
	}

	private void FoodInit()
	{
		ICaravanConfig diningRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom;
		ICaravanConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		InitItem(diningRoom, _diningRoomObject, _itemFood, _diningRoomObject.GetProfitSum());
		InitItem(barRoom, _barRoomObject, _itemDrink, _barRoomObject.GetProfitSum());
	}

	private void InitItem(ICaravanConfig caravanConfig, ICaravanObject caravanObject, CaravanItem caravanItem, BigInteger cost)
	{
		List<int> list = (from x in caravanObject.GetUpgrades()
			where x > 0
			select x).ToList();
		int num = Random.Range(1, 10);
		int num2 = Random.Range(0, list.Count);
		_ = caravanObject.GetUpgrades()[num2];
		_allProfit += num * cost;
		string text = _localizationManager.GetText(caravanConfig.Content[num2].ID);
		caravanItem.Init(num.ToString(), text, caravanObject.GetSprites()[num2]);
	}

	private void CalculationItemProfit(ICaravanConfig caravanConfig, int randomContentValue, int randomContentIndex, int upgradeLevel)
	{
		_itemProfit = 0;
		for (int i = 0; i < upgradeLevel; i++)
		{
			_itemProfit += caravanConfig.Content[randomContentIndex].Profit[i];
		}
		_itemProfit *= (BigInteger)randomContentValue;
		_allProfit += _itemProfit;
	}

	private void SellClick()
	{
		_metaGameHelper.AddCoins(_allProfit);
		_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
		_analyticsService.SendCaravanSell();
		_dailyTaskService.AddTaskValue(DailyTaskType.CaravenSell);
		_steamAchievments.UpdateAchievment("award_caravan", 1);
		_uiService.HidePanelBypassStack<CaravanPanel>();
	}

	private void SellAdsClick()
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished += OnPurchasingAdsGoodsFinished;
		_advertisement.ShowRewardedVideo(PurchaseManager.AdsGoods.CaravanSellX2, _uiService);
	}

	private void OnPurchasingAdsGoodsFinished(PurchaseManager.AdsGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingAdsGoodsFinished -= OnPurchasingAdsGoodsFinished;
		if (isSuccess)
		{
			_metaGameHelper.AddCoins(_allProfit * 2);
			_dailyTaskService.AddTaskValue(DailyTaskType.CaravenSell_x2);
			_popCurrencySpawner.CreateEffect(CurrencyType.Coins);
			_steamAchievments.UpdateAchievment("award_caravan", 1);
			_uiService.HidePanelBypassStack<CaravanPanel>();
		}
	}

	private void SubscribeButton()
	{
		_sellAdsButton.onClick.AddListener(SellAdsClick);
		_sellButton.onClick.AddListener(SellClick);
		_closeButton.onClick.AddListener(_uiService.HidePanelBypassStack<CaravanPanel>);
	}
}
