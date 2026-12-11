using System.Globalization;
using System.Numerics;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class DiningRoomPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI totalProfitText;

	[SerializeField]
	private GameObject[] selectedIcons;

	[SerializeField]
	private RoomPanelItemButton[] foodButtons;

	[SerializeField]
	private TextMeshProUGUI selectedFoodNameText;

	[SerializeField]
	private TextMeshProUGUI selectedFoodProfitText;

	[SerializeField]
	private Image selectedFoodIconImage;

	[SerializeField]
	private GameObject foodUpgradesEnds;

	[SerializeField]
	private RoomPanelBuyBlock foodBuyBlock;

	[SerializeField]
	private GameObject placeUpgradesEnds;

	[SerializeField]
	private TextMeshProUGUI placeText;

	[SerializeField]
	private RoomPanelBuyBlock placeBuyBlock;

	[SerializeField]
	private GameObject speedUpgradesEnds;

	[SerializeField]
	private TextMeshProUGUI speedText;

	[SerializeField]
	private RoomPanelBuyBlock speedBuyBlock;

	[SerializeField]
	private GameObject queuePlaceUpgradesEnds;

	[SerializeField]
	private TextMeshProUGUI queuePlaceText;

	[SerializeField]
	private RoomPanelBuyBlock queuePlaceBuyBlock;

	[SerializeField]
	private Button nextRoomButton;

	[SerializeField]
	private Button prevRoomButton;

	private ConfigManager _configManager;

	private GameSave _gameSave;

	private SignalBus _signalBus;

	private LocalizationManager _localizationManager;

	private MetaGameHelper _metaGameHelper;

	private RoomsHolder _roomsHolder;

	private DiningRoomObject _diningRoomObject;

	private DiningRoomConfig _diningRoomConfig;

	private int _selectedIndex;

	private int[] _tempFoodUpgrades;

	private int _tempPlaceUpgrade;

	private int _tempSpeedUpgrade;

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
		RoomPanelItemButton[] array = foodButtons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnItemButtonClick += OnFoodItemClick;
		}
		foodBuyBlock.OnBuyClick += OnFoodBuyButtonClick;
		placeBuyBlock.OnBuyClick += OnPlaceBuyButtonClick;
		speedBuyBlock.OnBuyClick += OnSpeedBuyButtonClick;
		queuePlaceBuyBlock.OnBuyClick += OnQueuePlaceLevelBuyButtonClick;
		nextRoomButton.onClick.AddListener(OnNextRoomButtonClick);
		prevRoomButton.onClick.AddListener(OnPrevRoomButtonClick);
	}

	private void OnEnable()
	{
		_selectedIndex = 0;
		OnFoodItemClick(foodButtons[0]);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire(new SignalOpenRoomPanel(_diningRoomObject));
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire(new SignalCloseRoomPanel(_diningRoomObject));
		if (_diningRoomObject != null)
		{
			_diningRoomObject.ShowBoughtUpgradesAnimation();
			_diningRoomObject = null;
		}
	}

	public void Init(DiningRoomObject diningRoomObject)
	{
		_diningRoomObject = diningRoomObject;
		_diningRoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DiningRoom;
		_tempFoodUpgrades = (int[])diningRoomObject.GetFoodUpgrades().Clone();
		_tempPlaceUpgrade = diningRoomObject.GetPlaceUpgrade();
		_tempSpeedUpgrade = diningRoomObject.GetSpeedUpgrade();
		_tempQueuePlaceUpgrade = diningRoomObject.GetQueuePlaceUpgrade();
		InitFoodsBlock();
		InitPlaceBlock();
		InitSpeedBlock();
		InitQueuePlaceBlock();
	}

	private void InitFoodsBlock()
	{
		for (int i = 0; i < foodButtons.Length; i++)
		{
			bool isEnabled = i == 0 || _tempFoodUpgrades[i - 1] > 0;
			bool isUpgradesEnds = _tempFoodUpgrades[i] >= _diningRoomConfig.Foods[i].Profit.Count;
			bool isNew = (i == 0 && _tempFoodUpgrades[i] < 1) || (i > 0 && _tempFoodUpgrades[i] < 1 && _tempFoodUpgrades[i - 1] > 0);
			int upgradeNumber = _tempFoodUpgrades[i];
			foodButtons[i].IconSprite = _diningRoomObject.foodSprites[i];
			foodButtons[i].Init(isEnabled, isUpgradesEnds, isNew, upgradeNumber);
			selectedIcons[i].SetActive(i == _selectedIndex);
		}
		BigInteger number = _diningRoomConfig.Foods[_selectedIndex].Profit[0];
		for (int j = 1; j < _tempFoodUpgrades[_selectedIndex]; j++)
		{
			number += _diningRoomConfig.Foods[_selectedIndex].Profit[j];
		}
		selectedFoodNameText.text = _localizationManager.GetText(_diningRoomConfig.Foods[_selectedIndex].Id);
		selectedFoodProfitText.text = number.Format();
		selectedFoodIconImage.sprite = foodButtons[_selectedIndex].IconSprite;
		foodUpgradesEnds.SetActive(_tempFoodUpgrades[_selectedIndex] >= _diningRoomConfig.Foods[_selectedIndex].Profit.Count);
		foodBuyBlock.gameObject.SetActive(_tempFoodUpgrades[_selectedIndex] < _diningRoomConfig.Foods[_selectedIndex].Profit.Count);
		if (_tempFoodUpgrades[_selectedIndex] < _diningRoomConfig.Foods[_selectedIndex].Profit.Count)
		{
			string profitText = _diningRoomConfig.Foods[_selectedIndex].Profit[_tempFoodUpgrades[_selectedIndex]].Format("+");
			string ratingProfitText = _diningRoomConfig.Foods[_selectedIndex].RatingAdd[_tempFoodUpgrades[_selectedIndex]].Format("+");
			BigInteger coinsCost = _diningRoomConfig.Foods[_selectedIndex].CoinsNeed[_tempFoodUpgrades[_selectedIndex]];
			BigInteger ratingCost = _diningRoomConfig.Foods[_selectedIndex].RatingNeed[_tempFoodUpgrades[_selectedIndex]];
			bool isNewButton = (_selectedIndex == 0 && _tempFoodUpgrades[_selectedIndex] < 1) || (_selectedIndex > 0 && _tempFoodUpgrades[_selectedIndex] < 1 && _tempFoodUpgrades[_selectedIndex - 1] > 0);
			foodBuyBlock.Init(profitText, ratingProfitText, coinsCost, ratingCost, isNewButton);
		}
		else
		{
			foodBuyBlock.Init("", "", 0, 0, isNewButton: false);
		}
		UpdateTotalProfit();
	}

	private void InitSpeedBlock()
	{
		if (_tempSpeedUpgrade < _diningRoomConfig.Speeds.Count)
		{
			string text = ((_tempSpeedUpgrade > 0) ? $"-{_diningRoomConfig.Speeds[_tempSpeedUpgrade - 1].Sec - _diningRoomConfig.Speeds[_tempSpeedUpgrade].Sec:f2}" : "-0.0");
			text = text + " " + _localizationManager.GetText("sec");
			string ratingProfitText = _diningRoomConfig.Speeds[_tempSpeedUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _diningRoomConfig.Speeds[_tempSpeedUpgrade].CoinsNeed;
			BigInteger ratingNeed = _diningRoomConfig.Speeds[_tempSpeedUpgrade].RatingNeed;
			speedBuyBlock.Init(text, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			speedBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		speedText.text = _diningRoomConfig.Speeds[_tempSpeedUpgrade - 1].Sec.ToString(CultureInfo.InvariantCulture) + " " + _localizationManager.GetText("sec");
		speedUpgradesEnds.SetActive(_tempSpeedUpgrade >= _diningRoomConfig.Speeds.Count);
		speedBuyBlock.gameObject.SetActive(_tempSpeedUpgrade < _diningRoomConfig.Speeds.Count);
		UpdateTotalProfit();
	}

	private void InitPlaceBlock()
	{
		if (_tempPlaceUpgrade < _diningRoomConfig.Places.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _diningRoomConfig.Places[_tempPlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _diningRoomConfig.Places[_tempPlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _diningRoomConfig.Places[_tempPlaceUpgrade].RatingNeed;
			placeBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			placeBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		placeText.text = _tempPlaceUpgrade.ToString();
		placeUpgradesEnds.SetActive(_tempPlaceUpgrade >= _diningRoomConfig.Places.Count);
		placeBuyBlock.gameObject.SetActive(_tempPlaceUpgrade < _diningRoomConfig.Places.Count);
		UpdateTotalProfit();
	}

	private void InitQueuePlaceBlock()
	{
		if (_tempQueuePlaceUpgrade < _diningRoomConfig.QueuePlaces.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _diningRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _diningRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _diningRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
			queuePlaceBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			queuePlaceBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		queuePlaceText.text = _tempQueuePlaceUpgrade.ToString();
		queuePlaceUpgradesEnds.SetActive(_tempQueuePlaceUpgrade >= _diningRoomConfig.QueuePlaces.Count);
		queuePlaceBuyBlock.gameObject.SetActive(_tempQueuePlaceUpgrade < _diningRoomConfig.QueuePlaces.Count);
		UpdateTotalProfit();
	}

	private void UpdateTotalProfit()
	{
		totalProfitText.text = _diningRoomObject.GetProfitSum(_tempFoodUpgrades).Format();
	}

	private void UpdateCosts()
	{
		foodBuyBlock.UpdateCosts();
		placeBuyBlock.UpdateCosts();
		speedBuyBlock.UpdateCosts();
		queuePlaceBuyBlock.UpdateCosts();
	}

	private void OnFoodBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger bigInteger = _diningRoomConfig.Foods[_selectedIndex].CoinsNeed[_tempFoodUpgrades[_selectedIndex]];
		BigInteger bigInteger2 = _diningRoomConfig.Foods[_selectedIndex].RatingNeed[_tempFoodUpgrades[_selectedIndex]];
		BigInteger quantity = _diningRoomConfig.Foods[_selectedIndex].RatingAdd[_tempFoodUpgrades[_selectedIndex]];
		if (bigInteger <= _metaGameHelper.GetCoins() && bigInteger2 <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-bigInteger);
			_metaGameHelper.AddRating(quantity);
			_tempFoodUpgrades[_selectedIndex]++;
			_diningRoomObject.Save(_tempFoodUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _diningRoomObject.IsRoomBlocked, _diningRoomObject.IsBuyingBlocked);
			InitFoodsBlock();
			_signalBus.Fire(new SignalRoomItemUpgrade(_diningRoomObject, _selectedIndex, _diningRoomObject.GetFoodUpgrades()[_selectedIndex]));
		}
	}

	private void OnPlaceBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _diningRoomConfig.Places[_tempPlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = _diningRoomConfig.Places[_tempPlaceUpgrade].RatingNeed;
		BigInteger ratingAdd = _diningRoomConfig.Places[_tempPlaceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempPlaceUpgrade++;
			_diningRoomObject.Save(_tempFoodUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _diningRoomObject.IsRoomBlocked, _diningRoomObject.IsBuyingBlocked);
			InitPlaceBlock();
			_signalBus.Fire(new SignalRoomPlaceUpgrade(_diningRoomObject, _diningRoomObject.GetPlaceUpgrade()));
		}
	}

	private void OnSpeedBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _diningRoomConfig.Speeds[_tempSpeedUpgrade].CoinsNeed;
		BigInteger ratingNeed = _diningRoomConfig.Speeds[_tempSpeedUpgrade].RatingNeed;
		BigInteger ratingAdd = _diningRoomConfig.Speeds[_tempSpeedUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempSpeedUpgrade++;
			_diningRoomObject.Save(_tempFoodUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _diningRoomObject.IsRoomBlocked, _diningRoomObject.IsBuyingBlocked);
			InitSpeedBlock();
			_signalBus.Fire(new SignalRoomSpeedUpgrade(_diningRoomObject, _diningRoomObject.GetSpeedUpgrade()));
		}
	}

	private void OnQueuePlaceLevelBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _diningRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = _diningRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
		BigInteger ratingAdd = _diningRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempQueuePlaceUpgrade++;
			_diningRoomObject.Save(_tempFoodUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _diningRoomObject.IsRoomBlocked, _diningRoomObject.IsBuyingBlocked);
			InitQueuePlaceBlock();
			_signalBus.Fire(new SignalRoomQueuePlaceUpgrade(_diningRoomObject, _diningRoomObject.GetQueuePlaceUpgrade()));
		}
	}

	private void OnFoodItemClick(RoomPanelItemButton itemButton)
	{
		_selectedIndex = MiscExtensions.IndexOf(foodButtons, itemButton);
		InitFoodsBlock();
	}

	private void OnNextRoomButtonClick()
	{
		BaseRoomObject nextOpenRoom = _roomsHolder.GetNextOpenRoom(_diningRoomObject);
		OnButtonCloseClicked();
		nextOpenRoom.OpenRoomPanel();
	}

	private void OnPrevRoomButtonClick()
	{
		BaseRoomObject prevOpenRoom = _roomsHolder.GetPrevOpenRoom(_diningRoomObject);
		OnButtonCloseClicked();
		prevOpenRoom.OpenRoomPanel();
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}
}
