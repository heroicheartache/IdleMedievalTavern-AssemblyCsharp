using System.Globalization;
using System.Numerics;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class DoctorRoomPanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI roomTitleText;

	[SerializeField]
	private TextMeshProUGUI totalProfitText;

	[SerializeField]
	private GameObject[] selectedIcons;

	[SerializeField]
	private RoomPanelItemButton[] mixtureButtons;

	[SerializeField]
	private TextMeshProUGUI selectedMixtureNameText;

	[SerializeField]
	private TextMeshProUGUI selectedMixtureProfitText;

	[SerializeField]
	private Image selectedMixtureIconImage;

	[SerializeField]
	private GameObject mixtureUpgradesEnds;

	[SerializeField]
	private RoomPanelBuyBlock mixtureBuyBlock;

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
	private Sprite iconUpgDoctor;

	[SerializeField]
	private Sprite iconUpgTime;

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

	private DoctorRoomObject _doctorRoomObject;

	private DoctorRoomConfig _doctorRoomConfig;

	private int _selectedIndex;

	private int[] _tempMixtureUpgrades;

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
		RoomPanelItemButton[] array = mixtureButtons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnItemButtonClick += OnMixtureItemClick;
		}
		mixtureBuyBlock.OnBuyClick += OnMixtureBuyButtonClick;
		queuePlaceBuyBlock.OnBuyClick += OnQueuePlaceLevelBuyButtonClick;
		RoomPanelBuyBlock[] array2 = speedBuyBlock;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].OnBuyClick += OnSpeedBuyButtonClick;
		}
		nextRoomButton.onClick.AddListener(OnNextRoomButtonClick);
		prevRoomButton.onClick.AddListener(OnPrevRoomButtonClick);
	}

	private void OnEnable()
	{
		_selectedIndex = 0;
		OnMixtureItemClick(mixtureButtons[0]);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire(new SignalOpenRoomPanel(_doctorRoomObject));
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire(new SignalCloseRoomPanel(_doctorRoomObject));
		if (_doctorRoomObject != null)
		{
			_doctorRoomObject.ShowBoughtUpgradesAnimation();
			_doctorRoomObject = null;
		}
	}

	public void Init(DoctorRoomObject doctorRoomObject)
	{
		_doctorRoomObject = doctorRoomObject;
		_doctorRoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).DoctorRoom;
		if (_doctorRoomObject.RoomID.Contains("wizard"))
		{
			_doctorRoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).WizardRoom;
		}
		_tempMixtureUpgrades = (int[])_doctorRoomObject.GetMixtureUpgrades().Clone();
		_tempSpeedUpgrades = (int[])_doctorRoomObject.GetSpeedUpgrades().Clone();
		_tempQueuePlaceUpgrade = _doctorRoomObject.GetQueuePlaceUpgrade();
		InitRoom();
		InitMixturesBlock();
		InitSpeedBlock();
		InitQueuePlaceBlock();
	}

	private void InitRoom()
	{
		roomTitleText.text = _localizationManager.GetText("doctor_room_title");
		if (_doctorRoomObject.RoomID.Contains("wizard"))
		{
			roomTitleText.text = _localizationManager.GetText("wizard_room_title");
		}
		iconUpgDoctor = _doctorRoomObject.iconUpgDoctor;
		iconUpgTime = _doctorRoomObject.iconUpgTime;
	}

	private void InitMixturesBlock()
	{
		for (int i = 0; i < mixtureButtons.Length; i++)
		{
			bool isEnabled = i == 0 || _tempMixtureUpgrades[i - 1] > 0;
			bool isUpgradesEnds = _tempMixtureUpgrades[i] >= _doctorRoomConfig.Mixtures[i].Profit.Count;
			bool isNew = (i == 0 && _tempMixtureUpgrades[i] < 1) || (i > 0 && _tempMixtureUpgrades[i] < 1 && _tempMixtureUpgrades[i - 1] > 0);
			int upgradeNumber = _tempMixtureUpgrades[i];
			mixtureButtons[i].IconSprite = _doctorRoomObject.mixtureSprites[i];
			mixtureButtons[i].Init(isEnabled, isUpgradesEnds, isNew, upgradeNumber);
			selectedIcons[i].SetActive(i == _selectedIndex);
		}
		BigInteger number = _doctorRoomConfig.Mixtures[_selectedIndex].Profit[0];
		for (int j = 0; j < _tempMixtureUpgrades[_selectedIndex]; j++)
		{
			number += _doctorRoomConfig.Mixtures[_selectedIndex].Profit[j];
		}
		selectedMixtureNameText.text = _localizationManager.GetText(_doctorRoomConfig.Mixtures[_selectedIndex].Id);
		selectedMixtureProfitText.text = number.Format();
		selectedMixtureIconImage.sprite = mixtureButtons[_selectedIndex].IconSprite;
		mixtureUpgradesEnds.SetActive(_tempMixtureUpgrades[_selectedIndex] >= _doctorRoomConfig.Mixtures[_selectedIndex].Profit.Count);
		mixtureBuyBlock.gameObject.SetActive(_tempMixtureUpgrades[_selectedIndex] < _doctorRoomConfig.Mixtures[_selectedIndex].Profit.Count);
		if (_tempMixtureUpgrades[_selectedIndex] < _doctorRoomConfig.Mixtures[_selectedIndex].Profit.Count)
		{
			string profitText = _doctorRoomConfig.Mixtures[_selectedIndex].Profit[_tempMixtureUpgrades[_selectedIndex]].Format("+");
			string ratingProfitText = _doctorRoomConfig.Mixtures[_selectedIndex].RatingAdd[_tempMixtureUpgrades[_selectedIndex]].Format("+");
			BigInteger coinsCost = _doctorRoomConfig.Mixtures[_selectedIndex].CoinsNeed[_tempMixtureUpgrades[_selectedIndex]];
			BigInteger ratingCost = _doctorRoomConfig.Mixtures[_selectedIndex].RatingNeed[_tempMixtureUpgrades[_selectedIndex]];
			bool isNewButton = (_selectedIndex == 0 && _tempMixtureUpgrades[_selectedIndex] < 1) || (_selectedIndex > 0 && _tempMixtureUpgrades[_selectedIndex] < 1 && _tempMixtureUpgrades[_selectedIndex - 1] > 0);
			mixtureBuyBlock.Init(profitText, ratingProfitText, coinsCost, ratingCost, isNewButton);
		}
		else
		{
			mixtureBuyBlock.Init("", "", 0, 0, isNewButton: false);
		}
		UpdateTotalProfit();
	}

	private void InitSpeedBlock()
	{
		for (int i = 0; i < speedGameObjects.Length; i++)
		{
			if (i >= _doctorRoomConfig.Places.Count)
			{
				speedGameObjects[i].SetActive(value: false);
				continue;
			}
			int num = _tempSpeedUpgrades[i];
			bool active = i == 0 || (i > 0 && _tempSpeedUpgrades[i - 1] > 0);
			bool flag = num == 0;
			string id = "doctor_room_place";
			string id2 = "doctor_room_speed";
			if (_doctorRoomObject.RoomID.Contains("wizard"))
			{
				id = "wizard_room_place";
				id2 = "wizard_room_speed";
			}
			speedBuyBlock[i].gameObject.SetActive(num < _doctorRoomConfig.Speeds.Count);
			speedTitleText[i].text = (flag ? _localizationManager.GetText(id) : _localizationManager.GetText(id2));
			upgIcons[i].sprite = (flag ? iconUpgDoctor : iconUpgTime);
			if (num < _doctorRoomConfig.Speeds.Count)
			{
				string text = ((num > 0) ? $"-{_doctorRoomConfig.Speeds[num - 1].Sec - _doctorRoomConfig.Speeds[num].Sec:f2}" : "-0.0");
				text = text + " " + _localizationManager.GetText("sec");
				string ratingProfitText = (flag ? _doctorRoomConfig.Places[i].RatingAdd.Format("+") : _doctorRoomConfig.Speeds[num].RatingAdd.Format("+"));
				BigInteger coinsCost = (flag ? _doctorRoomConfig.Places[i].CoinsNeed : (_doctorRoomConfig.Speeds[num].CoinsNeed * (i * 2 + 1)));
				BigInteger ratingCost = (flag ? _doctorRoomConfig.Places[i].RatingNeed : _doctorRoomConfig.Speeds[num].RatingNeed);
				speedBuyBlock[i].Init(text, ratingProfitText, coinsCost, ratingCost, flag);
			}
			else
			{
				speedBuyBlock[i].Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
			}
			speedText[i].text = (flag ? _doctorRoomConfig.Speeds[0].Sec.ToString(CultureInfo.InvariantCulture) : _doctorRoomConfig.Speeds[num - 1].Sec.ToString(CultureInfo.InvariantCulture));
			TextMeshProUGUI obj = speedText[i];
			obj.text = obj.text + " " + _localizationManager.GetText("sec");
			speedGameObjects[i].SetActive(active);
			speedUpgradesEnds[i].SetActive(num >= _doctorRoomConfig.Speeds.Count);
		}
		UpdateTotalProfit();
	}

	private void InitQueuePlaceBlock()
	{
		if (_tempQueuePlaceUpgrade < _doctorRoomConfig.QueuePlaces.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _doctorRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _doctorRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _doctorRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
			queuePlaceBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			queuePlaceBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		queuePlaceText.text = _tempQueuePlaceUpgrade.ToString();
		queuePlaceUpgradesEnds.SetActive(_tempQueuePlaceUpgrade >= _doctorRoomConfig.QueuePlaces.Count);
		queuePlaceBuyBlock.gameObject.SetActive(_tempQueuePlaceUpgrade < _doctorRoomConfig.QueuePlaces.Count);
		UpdateTotalProfit();
	}

	private void UpdateTotalProfit()
	{
		totalProfitText.text = _doctorRoomObject.GetProfitSum(_tempMixtureUpgrades).Format();
	}

	private void UpdateCosts()
	{
		mixtureBuyBlock.UpdateCosts();
		RoomPanelBuyBlock[] array = speedBuyBlock;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].UpdateCosts();
		}
		queuePlaceBuyBlock.UpdateCosts();
	}

	private void OnMixtureBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger bigInteger = _doctorRoomConfig.Mixtures[_selectedIndex].CoinsNeed[_tempMixtureUpgrades[_selectedIndex]];
		BigInteger bigInteger2 = _doctorRoomConfig.Mixtures[_selectedIndex].RatingNeed[_tempMixtureUpgrades[_selectedIndex]];
		BigInteger quantity = _doctorRoomConfig.Mixtures[_selectedIndex].RatingAdd[_tempMixtureUpgrades[_selectedIndex]];
		if (bigInteger <= _metaGameHelper.GetCoins() && bigInteger2 <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-bigInteger);
			_metaGameHelper.AddRating(quantity);
			_tempMixtureUpgrades[_selectedIndex]++;
			_doctorRoomObject.Save(_tempMixtureUpgrades, _tempSpeedUpgrades, _tempQueuePlaceUpgrade, _doctorRoomObject.IsRoomBlocked, _doctorRoomObject.IsBuyingBlocked);
			InitMixturesBlock();
			_signalBus.Fire(new SignalRoomItemUpgrade(_doctorRoomObject, _selectedIndex, _doctorRoomObject.GetMixtureUpgrades()[_selectedIndex]));
		}
	}

	private void OnSpeedBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		int num = MiscExtensions.IndexOf(speedBuyBlock, buyBlock);
		int num2 = _tempSpeedUpgrades[num];
		bool flag = num2 == 0;
		BigInteger bigInteger = (flag ? _doctorRoomConfig.Places[num].CoinsNeed : (_doctorRoomConfig.Speeds[num2].CoinsNeed * (num + 1)));
		BigInteger bigInteger2 = (flag ? _doctorRoomConfig.Places[num].RatingNeed : _doctorRoomConfig.Speeds[num2].RatingNeed);
		BigInteger quantity = (flag ? _doctorRoomConfig.Places[num].RatingAdd : _doctorRoomConfig.Speeds[num2].RatingAdd);
		if (bigInteger <= _metaGameHelper.GetCoins() && bigInteger2 <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-bigInteger);
			_metaGameHelper.AddRating(quantity);
			_tempSpeedUpgrades[num]++;
			_doctorRoomObject.Save(_tempMixtureUpgrades, _tempSpeedUpgrades, _tempQueuePlaceUpgrade, _doctorRoomObject.IsRoomBlocked, _doctorRoomObject.IsBuyingBlocked);
			InitSpeedBlock();
			_signalBus.Fire(new SignalRoomSpeedUpgrade(_doctorRoomObject, num2 + 1));
		}
	}

	private void OnQueuePlaceLevelBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _doctorRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = _doctorRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
		BigInteger ratingAdd = _doctorRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempQueuePlaceUpgrade++;
			_doctorRoomObject.Save(_tempMixtureUpgrades, _tempSpeedUpgrades, _tempQueuePlaceUpgrade, _doctorRoomObject.IsRoomBlocked, _doctorRoomObject.IsBuyingBlocked);
			InitQueuePlaceBlock();
			_signalBus.Fire(new SignalRoomQueuePlaceUpgrade(_doctorRoomObject, _doctorRoomObject.GetQueuePlaceUpgrade()));
		}
	}

	private void OnMixtureItemClick(RoomPanelItemButton itemButton)
	{
		_selectedIndex = MiscExtensions.IndexOf(mixtureButtons, itemButton);
		InitMixturesBlock();
	}

	private void OnNextRoomButtonClick()
	{
		BaseRoomObject nextOpenRoom = _roomsHolder.GetNextOpenRoom(_doctorRoomObject);
		OnButtonCloseClicked();
		nextOpenRoom.OpenRoomPanel();
	}

	private void OnPrevRoomButtonClick()
	{
		BaseRoomObject prevOpenRoom = _roomsHolder.GetPrevOpenRoom(_doctorRoomObject);
		OnButtonCloseClicked();
		prevOpenRoom.OpenRoomPanel();
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}
}
