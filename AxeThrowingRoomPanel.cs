using System.Globalization;
using System.Numerics;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class AxeThrowingRoomPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI roomNameText;

	[SerializeField]
	private TextMeshProUGUI totalProfitText;

	[SerializeField]
	private TextMeshProUGUI priceProfitText;

	[SerializeField]
	private RoomPanelBuyBlock priceBuyBlock;

	[SerializeField]
	private GameObject priceUpgradeEnds;

	[SerializeField]
	private GameObject[] speedGameObjects;

	[SerializeField]
	private GameObject[] speedUpgradesEnds;

	[SerializeField]
	private TextMeshProUGUI[] speedText;

	[SerializeField]
	private RoomPanelBuyBlock[] speedBuyBlock;

	[SerializeField]
	private TextMeshProUGUI[] speedTitleText;

	[SerializeField]
	private Image[] upgIcons;

	[SerializeField]
	private GameObject queuePlaceUpgradesEnds;

	[SerializeField]
	private TextMeshProUGUI queuePlaceText;

	[SerializeField]
	private RoomPanelBuyBlock queuePlaceBuyBlock;

	[SerializeField]
	private Sprite iconUpgTarget;

	[SerializeField]
	private Sprite iconUpgTime;

	[SerializeField]
	private Button nextRoomButton;

	[SerializeField]
	private Button prevRoomButton;

	private ConfigManager _configManager;

	private GameSave _gameSave;

	private SignalBus _signalBus;

	private MetaGameHelper _metaGameHelper;

	private LocalizationManager _localizationManager;

	private RoomsHolder _roomsHolder;

	private AxeThrowingRoomObject _axeThrowingRoomObject;

	private AxeThrowingRoomConfig _axeThrowingRoomConfig;

	private int _tempPriceUpgrade;

	private int[] _tempSpeedUpgrades;

	private int _tempQueuePlaceUpgrade;

	[Inject]
	public void Construct(UIService uiService, ConfigManager configManager, GameSave gameSave, SignalBus signalBus, MetaGameHelper metaGameHelper, LocalizationManager localizationManager, RoomsHolder roomsHolder)
	{
		_configManager = configManager;
		_gameSave = gameSave;
		_uiService = uiService;
		_signalBus = signalBus;
		_metaGameHelper = metaGameHelper;
		_localizationManager = localizationManager;
		_roomsHolder = roomsHolder;
		_signalBus.Subscribe<ISignalCoinsChanged>(UpdateCosts);
		_signalBus.Subscribe<ISignalRatingChanged>(UpdateCosts);
	}

	private void Start()
	{
		priceBuyBlock.OnBuyClick += OnPriceLevelBuyButtonClick;
		queuePlaceBuyBlock.OnBuyClick += OnQueuePlaceLevelBuyButtonClick;
		RoomPanelBuyBlock[] array = speedBuyBlock;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnBuyClick += OnSpeedBuyButtonClick;
		}
		nextRoomButton.onClick.AddListener(OnNextRoomButtonClick);
		prevRoomButton.onClick.AddListener(OnPrevRoomButtonClick);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire(new SignalOpenRoomPanel(_axeThrowingRoomObject));
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire(new SignalCloseRoomPanel(_axeThrowingRoomObject));
		if (_axeThrowingRoomObject != null)
		{
			_axeThrowingRoomObject.ShowBoughtUpgradesAnimation();
			_axeThrowingRoomObject = null;
		}
	}

	public void Init(AxeThrowingRoomObject axeThrowingRoomObject)
	{
		_axeThrowingRoomObject = axeThrowingRoomObject;
		_axeThrowingRoomConfig = axeThrowingRoomObject.RoomConfig;
		_tempPriceUpgrade = _axeThrowingRoomObject.GetPriceUpgrade();
		_tempSpeedUpgrades = (int[])_axeThrowingRoomObject.GetSpeedUpgrades().Clone();
		_tempQueuePlaceUpgrade = _axeThrowingRoomObject.GetQueuePlaceUpgrade();
		InitRoom();
		InitPriceBlock();
		InitSpeedBlock();
		InitQueuePlaceBlock();
	}

	private void InitRoom()
	{
		roomNameText.text = _localizationManager.GetText("axe_throwing_room_title");
		if (_axeThrowingRoomObject.RoomID.Contains("2"))
		{
			roomNameText.text = _localizationManager.GetText("axe_throwing_room_title_2");
		}
		else if (_axeThrowingRoomObject.RoomID.Contains("3"))
		{
			roomNameText.text = _localizationManager.GetText("axe_throwing_room_title_3");
		}
		else if (_axeThrowingRoomObject.RoomID.Contains("4"))
		{
			roomNameText.text = _localizationManager.GetText("axe_throwing_room_title_4");
		}
		iconUpgTarget = _axeThrowingRoomObject.iconUpgTarget;
		iconUpgTime = _axeThrowingRoomObject.iconUpgTime;
	}

	private void InitQueuePlaceBlock()
	{
		if (_tempQueuePlaceUpgrade < _axeThrowingRoomConfig.QueuePlaces.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _axeThrowingRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _axeThrowingRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _axeThrowingRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
			queuePlaceBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			queuePlaceBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		queuePlaceText.text = _tempQueuePlaceUpgrade.ToString();
		queuePlaceUpgradesEnds.SetActive(_tempQueuePlaceUpgrade >= _axeThrowingRoomConfig.QueuePlaces.Count);
		queuePlaceBuyBlock.gameObject.SetActive(_tempQueuePlaceUpgrade < _axeThrowingRoomConfig.QueuePlaces.Count);
		UpdateTotalProfit();
	}

	private void InitSpeedBlock()
	{
		for (int i = 0; i < speedGameObjects.Length; i++)
		{
			if (i >= _axeThrowingRoomConfig.Places.Count)
			{
				speedGameObjects[i].SetActive(value: false);
				continue;
			}
			int num = _tempSpeedUpgrades[i];
			bool active = i == 0 || (i > 0 && _tempSpeedUpgrades[i - 1] > 0);
			bool flag = num == 0;
			speedBuyBlock[i].gameObject.SetActive(num < _axeThrowingRoomConfig.Speeds.Count);
			speedTitleText[i].text = (flag ? _localizationManager.GetText("axe_throwing_room_place") : _localizationManager.GetText("axe_throwing_room_speed"));
			if (_axeThrowingRoomObject.RoomID.Contains("2"))
			{
				speedTitleText[i].text = (flag ? _localizationManager.GetText("axe_throwing_room_place_2") : _localizationManager.GetText("axe_throwing_room_speed_2"));
			}
			else if (_axeThrowingRoomObject.RoomID.Contains("3"))
			{
				speedTitleText[i].text = (flag ? _localizationManager.GetText("axe_throwing_room_place_3") : _localizationManager.GetText("axe_throwing_room_speed_3"));
			}
			else if (_axeThrowingRoomObject.RoomID.Contains("4"))
			{
				speedTitleText[i].text = (flag ? _localizationManager.GetText("axe_throwing_room_place_4") : _localizationManager.GetText("axe_throwing_room_speed_4"));
			}
			upgIcons[i].sprite = (flag ? iconUpgTarget : iconUpgTime);
			if (num < _axeThrowingRoomConfig.Speeds.Count)
			{
				string text = ((num > 0) ? $"-{_axeThrowingRoomConfig.Speeds[num - 1].Sec - _axeThrowingRoomConfig.Speeds[num].Sec:f2}" : "-0.0");
				text = text + " " + _localizationManager.GetText("sec");
				string ratingProfitText = (flag ? _axeThrowingRoomConfig.Places[i].RatingAdd.Format("+") : _axeThrowingRoomConfig.Speeds[num].RatingAdd.Format("+"));
				BigInteger coinsCost = (flag ? _axeThrowingRoomConfig.Places[i].CoinsNeed : (_axeThrowingRoomConfig.Speeds[num].CoinsNeed * (i * 2 + 1)));
				BigInteger ratingCost = (flag ? _axeThrowingRoomConfig.Places[i].RatingNeed : _axeThrowingRoomConfig.Speeds[num].RatingNeed);
				speedBuyBlock[i].Init(text, ratingProfitText, coinsCost, ratingCost, flag);
			}
			else
			{
				speedBuyBlock[i].Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
			}
			speedText[i].text = (flag ? _axeThrowingRoomConfig.Speeds[0].Sec.ToString(CultureInfo.InvariantCulture) : _axeThrowingRoomConfig.Speeds[num - 1].Sec.ToString(CultureInfo.InvariantCulture));
			TextMeshProUGUI obj = speedText[i];
			obj.text = obj.text + " " + _localizationManager.GetText("sec");
			speedGameObjects[i].SetActive(active);
			speedUpgradesEnds[i].SetActive(num >= _axeThrowingRoomConfig.Speeds.Count);
		}
		UpdateTotalProfit();
	}

	private void InitPriceBlock()
	{
		if (_tempPriceUpgrade < _axeThrowingRoomConfig.Prices.Count)
		{
			string profitText = ((_tempPriceUpgrade <= 0) ? _axeThrowingRoomConfig.Prices[_tempPriceUpgrade].Profit.Format("+") : (_axeThrowingRoomConfig.Prices[_tempPriceUpgrade].Profit - _axeThrowingRoomConfig.Prices[_tempPriceUpgrade - 1].Profit).Format("+"));
			string ratingProfitText = _axeThrowingRoomConfig.Prices[_tempPriceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _axeThrowingRoomConfig.Prices[_tempPriceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _axeThrowingRoomConfig.Prices[_tempPriceUpgrade].RatingNeed;
			priceBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			priceBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		priceProfitText.text = _axeThrowingRoomConfig.Prices[_tempPriceUpgrade - 1].Profit.Format();
		priceUpgradeEnds.SetActive(_tempPriceUpgrade >= _axeThrowingRoomConfig.Prices.Count);
		priceBuyBlock.gameObject.SetActive(_tempPriceUpgrade < _axeThrowingRoomConfig.Prices.Count);
		UpdateTotalProfit();
	}

	private void UpdateTotalProfit()
	{
		totalProfitText.text = _axeThrowingRoomObject.GetProfitSum(_tempPriceUpgrade).Format();
	}

	private void UpdateCosts()
	{
		RoomPanelBuyBlock[] array = speedBuyBlock;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].UpdateCosts();
		}
		priceBuyBlock.UpdateCosts();
		queuePlaceBuyBlock.UpdateCosts();
	}

	private void OnPriceLevelBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _axeThrowingRoomConfig.Prices[_tempPriceUpgrade].CoinsNeed;
		BigInteger ratingNeed = _axeThrowingRoomConfig.Prices[_tempPriceUpgrade].RatingNeed;
		BigInteger ratingAdd = _axeThrowingRoomConfig.Prices[_tempPriceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempPriceUpgrade++;
			_axeThrowingRoomObject.Save(_tempPriceUpgrade, _tempSpeedUpgrades, _tempQueuePlaceUpgrade, _axeThrowingRoomObject.IsRoomBlocked, _axeThrowingRoomObject.IsBuyingBlocked);
			InitPriceBlock();
			_signalBus.Fire(new SignalRoomPriceUpgrade(_axeThrowingRoomObject, _axeThrowingRoomObject.GetPriceUpgrade()));
		}
	}

	private void OnSpeedBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		int num = MiscExtensions.IndexOf(speedBuyBlock, buyBlock);
		int num2 = _tempSpeedUpgrades[num];
		bool flag = num2 == 0;
		BigInteger bigInteger = (flag ? _axeThrowingRoomConfig.Places[num].CoinsNeed : (_axeThrowingRoomConfig.Speeds[num2].CoinsNeed * (num + 1)));
		BigInteger bigInteger2 = (flag ? _axeThrowingRoomConfig.Places[num].RatingNeed : _axeThrowingRoomConfig.Speeds[num2].RatingNeed);
		BigInteger quantity = (flag ? _axeThrowingRoomConfig.Places[num].RatingAdd : _axeThrowingRoomConfig.Speeds[num2].RatingAdd);
		if (bigInteger <= _metaGameHelper.GetCoins() && bigInteger2 <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-bigInteger);
			_metaGameHelper.AddRating(quantity);
			_tempSpeedUpgrades[num]++;
			_axeThrowingRoomObject.Save(_tempPriceUpgrade, _tempSpeedUpgrades, _tempQueuePlaceUpgrade, _axeThrowingRoomObject.IsRoomBlocked, _axeThrowingRoomObject.IsBuyingBlocked);
			InitSpeedBlock();
			_signalBus.Fire(new SignalRoomSpeedUpgrade(_axeThrowingRoomObject, num2 + 1));
		}
	}

	private void OnQueuePlaceLevelBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _axeThrowingRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = _axeThrowingRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
		BigInteger ratingAdd = _axeThrowingRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempQueuePlaceUpgrade++;
			_axeThrowingRoomObject.Save(_tempPriceUpgrade, _tempSpeedUpgrades, _tempQueuePlaceUpgrade, _axeThrowingRoomObject.IsRoomBlocked, _axeThrowingRoomObject.IsBuyingBlocked);
			InitQueuePlaceBlock();
			_signalBus.Fire(new SignalRoomQueuePlaceUpgrade(_axeThrowingRoomObject, _axeThrowingRoomObject.GetQueuePlaceUpgrade()));
		}
	}

	private void OnNextRoomButtonClick()
	{
		BaseRoomObject nextOpenRoom = _roomsHolder.GetNextOpenRoom(_axeThrowingRoomObject);
		OnButtonCloseClicked();
		nextOpenRoom.OpenRoomPanel();
	}

	private void OnPrevRoomButtonClick()
	{
		BaseRoomObject prevOpenRoom = _roomsHolder.GetPrevOpenRoom(_axeThrowingRoomObject);
		OnButtonCloseClicked();
		prevOpenRoom.OpenRoomPanel();
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}
}
