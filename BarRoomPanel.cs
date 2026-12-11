using System.Globalization;
using System.Numerics;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BarRoomPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI totalProfitText;

	[SerializeField]
	private GameObject[] selectedIcons;

	[SerializeField]
	private RoomPanelItemButton[] drinkButtons;

	[SerializeField]
	private TextMeshProUGUI selectedDrinkNameText;

	[SerializeField]
	private TextMeshProUGUI selectedDrinkProfitText;

	[SerializeField]
	private Image selectedDrinkIconImage;

	[SerializeField]
	private GameObject drinkUpgradesEnds;

	[SerializeField]
	private RoomPanelBuyBlock drinkBuyBlock;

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

	private BarRoomObject _barRoomObject;

	private BarRoomConfig _barRoomConfig;

	private int _selectedIndex;

	private int[] _tempDrinkUpgrades;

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
		RoomPanelItemButton[] array = drinkButtons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnItemButtonClick += OnDrinkItemClick;
		}
		drinkBuyBlock.OnBuyClick += OnDrinkBuyButtonClick;
		placeBuyBlock.OnBuyClick += OnPlaceBuyButtonClick;
		speedBuyBlock.OnBuyClick += OnSpeedBuyButtonClick;
		queuePlaceBuyBlock.OnBuyClick += OnQueuePlaceLevelBuyButtonClick;
		nextRoomButton.onClick.AddListener(OnNextRoomButtonClick);
		prevRoomButton.onClick.AddListener(OnPrevRoomButtonClick);
	}

	private void OnEnable()
	{
		_selectedIndex = 0;
		OnDrinkItemClick(drinkButtons[0]);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire(new SignalOpenRoomPanel(_barRoomObject));
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire(new SignalCloseRoomPanel(_barRoomObject));
		if (_barRoomObject != null)
		{
			_barRoomObject.ShowBoughtUpgradesAnimation();
			_barRoomObject = null;
		}
	}

	public void Init(BarRoomObject barRoomObject)
	{
		_barRoomObject = barRoomObject;
		_barRoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		_tempDrinkUpgrades = (int[])_barRoomObject.GetDrinkUpgrades().Clone();
		_tempPlaceUpgrade = _barRoomObject.GetPlaceUpgrade();
		_tempSpeedUpgrade = _barRoomObject.GetSpeedUpgrade();
		_tempQueuePlaceUpgrade = _barRoomObject.GetQueuePlaceUpgrade();
		InitDrinkBlock();
		InitPlaceBlock();
		InitSpeedBlock();
		InitQueuePlaceBlock();
	}

	private void InitDrinkBlock()
	{
		for (int i = 0; i < drinkButtons.Length; i++)
		{
			bool isEnabled = i == 0 || _tempDrinkUpgrades[i - 1] > 0;
			bool isUpgradesEnds = _tempDrinkUpgrades[i] >= _barRoomConfig.Drinks[i].Profit.Count;
			bool isNew = (i == 0 && _tempDrinkUpgrades[i] < 1) || (i > 0 && _tempDrinkUpgrades[i] < 1 && _tempDrinkUpgrades[i - 1] > 0);
			int upgradeNumber = _tempDrinkUpgrades[i];
			drinkButtons[i].IconSprite = _barRoomObject.drinkSprites[i];
			drinkButtons[i].Init(isEnabled, isUpgradesEnds, isNew, upgradeNumber);
			selectedIcons[i].SetActive(i == _selectedIndex);
		}
		BigInteger number = _barRoomConfig.Drinks[_selectedIndex].Profit[0];
		for (int j = 1; j < _tempDrinkUpgrades[_selectedIndex]; j++)
		{
			number += _barRoomConfig.Drinks[_selectedIndex].Profit[j];
		}
		selectedDrinkNameText.text = _localizationManager.GetText(_barRoomConfig.Drinks[_selectedIndex].Id);
		selectedDrinkProfitText.text = number.Format();
		selectedDrinkIconImage.sprite = drinkButtons[_selectedIndex].IconSprite;
		drinkUpgradesEnds.SetActive(_tempDrinkUpgrades[_selectedIndex] >= _barRoomConfig.Drinks[_selectedIndex].Profit.Count);
		drinkBuyBlock.gameObject.SetActive(_tempDrinkUpgrades[_selectedIndex] < _barRoomConfig.Drinks[_selectedIndex].Profit.Count);
		if (_tempDrinkUpgrades[_selectedIndex] < _barRoomConfig.Drinks[_selectedIndex].Profit.Count)
		{
			string profitText = _barRoomConfig.Drinks[_selectedIndex].Profit[_tempDrinkUpgrades[_selectedIndex]].Format("+");
			string ratingProfitText = _barRoomConfig.Drinks[_selectedIndex].RatingAdd[_tempDrinkUpgrades[_selectedIndex]].Format("+");
			BigInteger coinsCost = _barRoomConfig.Drinks[_selectedIndex].CoinsNeed[_tempDrinkUpgrades[_selectedIndex]];
			BigInteger ratingCost = _barRoomConfig.Drinks[_selectedIndex].RatingNeed[_tempDrinkUpgrades[_selectedIndex]];
			bool isNewButton = (_selectedIndex == 0 && _tempDrinkUpgrades[_selectedIndex] < 1) || (_selectedIndex > 0 && _tempDrinkUpgrades[_selectedIndex] < 1 && _tempDrinkUpgrades[_selectedIndex - 1] > 0);
			drinkBuyBlock.Init(profitText, ratingProfitText, coinsCost, ratingCost, isNewButton);
		}
		else
		{
			drinkBuyBlock.Init("", "", 0, 0, isNewButton: false);
		}
		UpdateTotalProfit();
	}

	private void InitPlaceBlock()
	{
		if (_tempPlaceUpgrade < _barRoomConfig.Places.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _barRoomConfig.Places[_tempPlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _barRoomConfig.Places[_tempPlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _barRoomConfig.Places[_tempPlaceUpgrade].RatingNeed;
			placeBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			placeBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		placeText.text = _tempPlaceUpgrade.ToString();
		placeUpgradesEnds.SetActive(_tempPlaceUpgrade >= _barRoomConfig.Places.Count);
		placeBuyBlock.gameObject.SetActive(_tempPlaceUpgrade < _barRoomConfig.Places.Count);
		UpdateTotalProfit();
	}

	private void InitSpeedBlock()
	{
		if (_tempSpeedUpgrade < _barRoomConfig.Speeds.Count)
		{
			string text = ((_tempSpeedUpgrade > 0) ? $"-{_barRoomConfig.Speeds[_tempSpeedUpgrade - 1].Sec - _barRoomConfig.Speeds[_tempSpeedUpgrade].Sec:f2}" : "-0.0");
			text = text + " " + _localizationManager.GetText("sec");
			string ratingProfitText = _barRoomConfig.Speeds[_tempSpeedUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _barRoomConfig.Speeds[_tempSpeedUpgrade].CoinsNeed;
			BigInteger ratingNeed = _barRoomConfig.Speeds[_tempSpeedUpgrade].RatingNeed;
			speedBuyBlock.Init(text, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			speedBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		speedText.text = _barRoomConfig.Speeds[_tempSpeedUpgrade - 1].Sec.ToString(CultureInfo.InvariantCulture) + " " + _localizationManager.GetText("sec");
		speedUpgradesEnds.SetActive(_tempSpeedUpgrade >= _barRoomConfig.Speeds.Count);
		speedBuyBlock.gameObject.SetActive(_tempSpeedUpgrade < _barRoomConfig.Speeds.Count);
		UpdateTotalProfit();
	}

	private void InitQueuePlaceBlock()
	{
		if (_tempQueuePlaceUpgrade < _barRoomConfig.QueuePlaces.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _barRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _barRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _barRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
			queuePlaceBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			queuePlaceBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		queuePlaceText.text = _tempQueuePlaceUpgrade.ToString();
		queuePlaceUpgradesEnds.SetActive(_tempQueuePlaceUpgrade >= _barRoomConfig.QueuePlaces.Count);
		queuePlaceBuyBlock.gameObject.SetActive(_tempQueuePlaceUpgrade < _barRoomConfig.QueuePlaces.Count);
		UpdateTotalProfit();
	}

	private void UpdateTotalProfit()
	{
		totalProfitText.text = _barRoomObject.GetProfitSum(_tempDrinkUpgrades).Format();
	}

	private void UpdateCosts()
	{
		drinkBuyBlock.UpdateCosts();
		placeBuyBlock.UpdateCosts();
		speedBuyBlock.UpdateCosts();
		queuePlaceBuyBlock.UpdateCosts();
	}

	private void OnDrinkBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BarRoomConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		BigInteger bigInteger = barRoom.Drinks[_selectedIndex].CoinsNeed[_tempDrinkUpgrades[_selectedIndex]];
		BigInteger bigInteger2 = barRoom.Drinks[_selectedIndex].RatingNeed[_tempDrinkUpgrades[_selectedIndex]];
		BigInteger quantity = barRoom.Drinks[_selectedIndex].RatingAdd[_tempDrinkUpgrades[_selectedIndex]];
		if (bigInteger <= _metaGameHelper.GetCoins() && bigInteger2 <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-bigInteger);
			_metaGameHelper.AddRating(quantity);
			_tempDrinkUpgrades[_selectedIndex]++;
			_barRoomObject.Save(_tempDrinkUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _barRoomObject.IsRoomBlocked, _barRoomObject.IsBuyingBlocked);
			InitDrinkBlock();
			_signalBus.Fire(new SignalRoomItemUpgrade(_barRoomObject, _selectedIndex, _barRoomObject.GetDrinkUpgrades()[_selectedIndex]));
		}
	}

	private void OnPlaceBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BarRoomConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		BigInteger coinsNeed = barRoom.Places[_tempPlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = barRoom.Places[_tempPlaceUpgrade].RatingNeed;
		BigInteger ratingAdd = barRoom.Places[_tempPlaceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempPlaceUpgrade++;
			_barRoomObject.Save(_tempDrinkUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _barRoomObject.IsRoomBlocked, _barRoomObject.IsBuyingBlocked);
			InitPlaceBlock();
			_signalBus.Fire(new SignalRoomPlaceUpgrade(_barRoomObject, _barRoomObject.GetPlaceUpgrade()));
		}
	}

	private void OnSpeedBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BarRoomConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		BigInteger coinsNeed = barRoom.Speeds[_tempSpeedUpgrade].CoinsNeed;
		BigInteger ratingNeed = barRoom.Speeds[_tempSpeedUpgrade].RatingNeed;
		BigInteger ratingAdd = barRoom.Speeds[_tempSpeedUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempSpeedUpgrade++;
			_barRoomObject.Save(_tempDrinkUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _barRoomObject.IsRoomBlocked, _barRoomObject.IsBuyingBlocked);
			InitSpeedBlock();
			_signalBus.Fire(new SignalRoomSpeedUpgrade(_barRoomObject, _barRoomObject.GetSpeedUpgrade()));
		}
	}

	private void OnQueuePlaceLevelBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BarRoomConfig barRoom = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).BarRoom;
		BigInteger coinsNeed = barRoom.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = barRoom.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
		BigInteger ratingAdd = barRoom.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempQueuePlaceUpgrade++;
			_barRoomObject.Save(_tempDrinkUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _barRoomObject.IsRoomBlocked, _barRoomObject.IsBuyingBlocked);
			InitQueuePlaceBlock();
			_signalBus.Fire(new SignalRoomQueuePlaceUpgrade(_barRoomObject, _barRoomObject.GetQueuePlaceUpgrade()));
		}
	}

	private void OnDrinkItemClick(RoomPanelItemButton itemButton)
	{
		_selectedIndex = MiscExtensions.IndexOf(drinkButtons, itemButton);
		InitDrinkBlock();
	}

	private void OnNextRoomButtonClick()
	{
		BaseRoomObject nextOpenRoom = _roomsHolder.GetNextOpenRoom(_barRoomObject);
		OnButtonCloseClicked();
		nextOpenRoom.OpenRoomPanel();
	}

	private void OnPrevRoomButtonClick()
	{
		BaseRoomObject prevOpenRoom = _roomsHolder.GetPrevOpenRoom(_barRoomObject);
		OnButtonCloseClicked();
		prevOpenRoom.OpenRoomPanel();
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}
}
