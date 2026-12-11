using System.Globalization;
using System.Numerics;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BedRoomPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI roomNameText;

	[SerializeField]
	private TextMeshProUGUI totalProfitText;

	[SerializeField]
	private GameObject[] selectedIcons;

	[SerializeField]
	private RoomPanelItemButton[] furnitureButtons;

	[SerializeField]
	private TextMeshProUGUI selectedFurnitureNameText;

	[SerializeField]
	private TextMeshProUGUI selectedFurnitureProfitText;

	[SerializeField]
	private Image selectedFurnitureIconImage;

	[SerializeField]
	private GameObject furnitureUpgradesEnds;

	[SerializeField]
	private RoomPanelBuyBlock furnitureBuyBlock;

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

	private BedRoomObject _bedRoomObject;

	private BedroomConfig _bedroomConfig;

	private int _selectedIndex;

	private int[] _tempFurnitureUpgrades;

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
		RoomPanelItemButton[] array = furnitureButtons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnItemButtonClick += OnFurnitureItemClick;
		}
		furnitureBuyBlock.OnBuyClick += OnFurnitureBuyButtonClick;
		placeBuyBlock.OnBuyClick += OnPlaceBuyButtonClick;
		speedBuyBlock.OnBuyClick += OnSpeedBuyButtonClick;
		queuePlaceBuyBlock.OnBuyClick += OnQueuePlaceLevelBuyButtonClick;
		nextRoomButton.onClick.AddListener(OnNextRoomButtonClick);
		prevRoomButton.onClick.AddListener(OnPrevRoomButtonClick);
	}

	private void OnEnable()
	{
		_selectedIndex = 0;
		OnFurnitureItemClick(furnitureButtons[0]);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire(new SignalOpenRoomPanel(_bedRoomObject));
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire(new SignalCloseRoomPanel(_bedRoomObject));
		if (_bedRoomObject != null)
		{
			_bedRoomObject.ShowBoughtUpgradesAnimation();
			_bedRoomObject = null;
		}
	}

	public void Init(BedRoomObject bedRoomObject)
	{
		_bedRoomObject = bedRoomObject;
		_bedroomConfig = bedRoomObject.RoomConfig;
		_tempFurnitureUpgrades = (int[])_bedRoomObject.GetFurnitureUpgrades().Clone();
		_tempPlaceUpgrade = _bedRoomObject.GetPlaceUpgrade();
		_tempSpeedUpgrade = _bedRoomObject.GetSpeedUpgrade();
		_tempQueuePlaceUpgrade = _bedRoomObject.GetQueuePlaceUpgrade();
		InitRoom();
		InitFurnitureBlock();
		InitPlaceBlock();
		InitSpeedBlock();
		InitQueuePlaceBlock();
	}

	private void InitRoom()
	{
		roomNameText.text = _localizationManager.GetText("bed_room_title");
		if (_bedRoomObject.RoomID.Contains("2"))
		{
			roomNameText.text = _localizationManager.GetText("bed_room_title_2");
		}
		for (int i = 0; i < furnitureButtons.Length; i++)
		{
			furnitureButtons[i].IconSprite = _bedRoomObject.furnitureSprites[i];
		}
	}

	private void InitFurnitureBlock()
	{
		for (int i = 0; i < furnitureButtons.Length; i++)
		{
			bool isEnabled = i == 0 || _tempFurnitureUpgrades[i - 1] > 0;
			bool isUpgradesEnds = _tempFurnitureUpgrades[i] >= _bedroomConfig.Furnitures[i].Profit.Count;
			bool isNew = (i == 0 && _tempFurnitureUpgrades[i] < 1) || (i > 0 && _tempFurnitureUpgrades[i] < 1 && _tempFurnitureUpgrades[i - 1] > 0);
			int upgradeNumber = _tempFurnitureUpgrades[i];
			furnitureButtons[i].Init(isEnabled, isUpgradesEnds, isNew, upgradeNumber);
			selectedIcons[i].SetActive(i == _selectedIndex);
		}
		BigInteger number = _bedroomConfig.Furnitures[_selectedIndex].Profit[0];
		for (int j = 1; j < _tempFurnitureUpgrades[_selectedIndex]; j++)
		{
			number += _bedroomConfig.Furnitures[_selectedIndex].Profit[j];
		}
		selectedFurnitureNameText.text = _localizationManager.GetText(_bedroomConfig.Furnitures[_selectedIndex].Id);
		selectedFurnitureProfitText.text = number.Format();
		selectedFurnitureIconImage.sprite = furnitureButtons[_selectedIndex].IconSprite;
		furnitureUpgradesEnds.SetActive(_tempFurnitureUpgrades[_selectedIndex] >= _bedroomConfig.Furnitures[_selectedIndex].Profit.Count);
		furnitureBuyBlock.gameObject.SetActive(_tempFurnitureUpgrades[_selectedIndex] < _bedroomConfig.Furnitures[_selectedIndex].Profit.Count);
		if (_tempFurnitureUpgrades[_selectedIndex] < _bedroomConfig.Furnitures[_selectedIndex].Profit.Count)
		{
			string profitText = _bedroomConfig.Furnitures[_selectedIndex].Profit[_tempFurnitureUpgrades[_selectedIndex]].Format("+");
			string ratingProfitText = _bedroomConfig.Furnitures[_selectedIndex].RatingAdd[_tempFurnitureUpgrades[_selectedIndex]].Format("+");
			BigInteger coinsCost = _bedroomConfig.Furnitures[_selectedIndex].CoinsNeed[_tempFurnitureUpgrades[_selectedIndex]];
			BigInteger ratingCost = _bedroomConfig.Furnitures[_selectedIndex].RatingNeed[_tempFurnitureUpgrades[_selectedIndex]];
			bool isNewButton = (_selectedIndex == 0 && _tempFurnitureUpgrades[_selectedIndex] < 1) || (_selectedIndex > 0 && _tempFurnitureUpgrades[_selectedIndex] < 1 && _tempFurnitureUpgrades[_selectedIndex - 1] > 0);
			furnitureBuyBlock.Init(profitText, ratingProfitText, coinsCost, ratingCost, isNewButton);
		}
		else
		{
			furnitureBuyBlock.Init("", "", 0, 0, isNewButton: false);
		}
		UpdateTotalProfit();
	}

	private void InitPlaceBlock()
	{
		if (_tempPlaceUpgrade < _bedroomConfig.Places.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _bedroomConfig.Places[_tempPlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _bedroomConfig.Places[_tempPlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _bedroomConfig.Places[_tempPlaceUpgrade].RatingNeed;
			placeBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			placeBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		placeText.text = _tempPlaceUpgrade.ToString();
		placeUpgradesEnds.SetActive(_tempPlaceUpgrade >= _bedroomConfig.Places.Count);
		placeBuyBlock.gameObject.SetActive(_tempPlaceUpgrade < _bedroomConfig.Places.Count);
		UpdateTotalProfit();
	}

	private void InitSpeedBlock()
	{
		if (_tempSpeedUpgrade < _bedroomConfig.Speeds.Count)
		{
			string text = ((_tempSpeedUpgrade > 0) ? $"-{_bedroomConfig.Speeds[_tempSpeedUpgrade - 1].Sec - _bedroomConfig.Speeds[_tempSpeedUpgrade].Sec:f2}" : "-0.0");
			text = text + " " + _localizationManager.GetText("sec");
			string ratingProfitText = _bedroomConfig.Speeds[_tempSpeedUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _bedroomConfig.Speeds[_tempSpeedUpgrade].CoinsNeed;
			BigInteger ratingNeed = _bedroomConfig.Speeds[_tempSpeedUpgrade].RatingNeed;
			speedBuyBlock.Init(text, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			speedBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		speedText.text = _bedroomConfig.Speeds[_tempSpeedUpgrade - 1].Sec.ToString(CultureInfo.InvariantCulture) + " " + _localizationManager.GetText("sec");
		speedUpgradesEnds.SetActive(_tempSpeedUpgrade >= _bedroomConfig.Speeds.Count);
		speedBuyBlock.gameObject.SetActive(_tempSpeedUpgrade < _bedroomConfig.Speeds.Count);
		UpdateTotalProfit();
	}

	private void InitQueuePlaceBlock()
	{
		if (_tempQueuePlaceUpgrade < _bedroomConfig.QueuePlaces.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _bedroomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _bedroomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _bedroomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
			queuePlaceBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			queuePlaceBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		queuePlaceText.text = _tempQueuePlaceUpgrade.ToString();
		queuePlaceUpgradesEnds.SetActive(_tempQueuePlaceUpgrade >= _bedroomConfig.QueuePlaces.Count);
		queuePlaceBuyBlock.gameObject.SetActive(_tempQueuePlaceUpgrade < _bedroomConfig.QueuePlaces.Count);
		UpdateTotalProfit();
	}

	private void UpdateTotalProfit()
	{
		totalProfitText.text = _bedRoomObject.GetProfitSum(_tempFurnitureUpgrades).Format();
	}

	private void UpdateCosts()
	{
		furnitureBuyBlock.UpdateCosts();
		placeBuyBlock.UpdateCosts();
		speedBuyBlock.UpdateCosts();
		queuePlaceBuyBlock.UpdateCosts();
	}

	private void OnFurnitureBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger bigInteger = _bedroomConfig.Furnitures[_selectedIndex].CoinsNeed[_tempFurnitureUpgrades[_selectedIndex]];
		BigInteger bigInteger2 = _bedroomConfig.Furnitures[_selectedIndex].RatingNeed[_tempFurnitureUpgrades[_selectedIndex]];
		BigInteger quantity = _bedroomConfig.Furnitures[_selectedIndex].RatingAdd[_tempFurnitureUpgrades[_selectedIndex]];
		if (bigInteger <= _metaGameHelper.GetCoins() && bigInteger2 <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-bigInteger);
			_metaGameHelper.AddRating(quantity);
			_tempFurnitureUpgrades[_selectedIndex]++;
			_bedRoomObject.Save(_tempFurnitureUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _bedRoomObject.IsRoomBlocked, _bedRoomObject.IsBuyingBlocked);
			InitFurnitureBlock();
			_signalBus.Fire(new SignalRoomItemUpgrade(_bedRoomObject, _selectedIndex, _bedRoomObject.GetFurnitureUpgrades()[_selectedIndex]));
		}
	}

	private void OnPlaceBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _bedroomConfig.Places[_tempPlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = _bedroomConfig.Places[_tempPlaceUpgrade].RatingNeed;
		BigInteger ratingNeed2 = _bedroomConfig.Places[_tempPlaceUpgrade].RatingNeed;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingNeed2);
			_tempPlaceUpgrade++;
			_bedRoomObject.Save(_tempFurnitureUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _bedRoomObject.IsRoomBlocked, _bedRoomObject.IsBuyingBlocked);
			InitPlaceBlock();
			_signalBus.Fire(new SignalRoomPlaceUpgrade(_bedRoomObject, _bedRoomObject.GetPlaceUpgrade()));
		}
	}

	private void OnSpeedBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _bedroomConfig.Speeds[_tempSpeedUpgrade].CoinsNeed;
		BigInteger ratingNeed = _bedroomConfig.Speeds[_tempSpeedUpgrade].RatingNeed;
		BigInteger ratingAdd = _bedroomConfig.Speeds[_tempSpeedUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempSpeedUpgrade++;
			_bedRoomObject.Save(_tempFurnitureUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _bedRoomObject.IsRoomBlocked, _bedRoomObject.IsBuyingBlocked);
			InitSpeedBlock();
			_signalBus.Fire(new SignalRoomSpeedUpgrade(_bedRoomObject, _bedRoomObject.GetSpeedUpgrade()));
		}
	}

	private void OnQueuePlaceLevelBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _bedroomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = _bedroomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
		BigInteger ratingAdd = _bedroomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempQueuePlaceUpgrade++;
			_bedRoomObject.Save(_tempFurnitureUpgrades, _tempPlaceUpgrade, _tempSpeedUpgrade, _tempQueuePlaceUpgrade, _bedRoomObject.IsRoomBlocked, _bedRoomObject.IsBuyingBlocked);
			InitQueuePlaceBlock();
			_signalBus.Fire(new SignalRoomQueuePlaceUpgrade(_bedRoomObject, _bedRoomObject.GetQueuePlaceUpgrade()));
		}
	}

	private void OnFurnitureItemClick(RoomPanelItemButton itemButton)
	{
		_selectedIndex = MiscExtensions.IndexOf(furnitureButtons, itemButton);
		InitFurnitureBlock();
	}

	private void OnNextRoomButtonClick()
	{
		BaseRoomObject nextOpenRoom = _roomsHolder.GetNextOpenRoom(_bedRoomObject);
		OnButtonCloseClicked();
		nextOpenRoom.OpenRoomPanel();
	}

	private void OnPrevRoomButtonClick()
	{
		BaseRoomObject prevOpenRoom = _roomsHolder.GetPrevOpenRoom(_bedRoomObject);
		OnButtonCloseClicked();
		prevOpenRoom.OpenRoomPanel();
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}
}
