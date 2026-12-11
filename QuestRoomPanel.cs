using System.Globalization;
using System.Numerics;
using ModestTree;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class QuestRoomPanel : UIPanel
{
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
	private Sprite iconUpgNotary;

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

	private QuestRoomObject _questRoomObject;

	private QuestRoomConfig _questRoomConfig;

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
		_signalBus.Fire(new SignalOpenRoomPanel(_questRoomObject));
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire(new SignalCloseRoomPanel(_questRoomObject));
		if (_questRoomObject != null)
		{
			_questRoomObject.ShowBoughtUpgradesAnimation();
			_questRoomObject = null;
		}
	}

	public void Init(QuestRoomObject questRoomObject)
	{
		_questRoomObject = questRoomObject;
		_questRoomConfig = _configManager.GetTavernConfig(_gameSave.SimpleValues.TavernNumber).QuestRoom;
		_tempSpeedUpgrades = (int[])_questRoomObject.GetSpeedUpgrades().Clone();
		_tempQueuePlaceUpgrade = _questRoomObject.GetQueuePlaceUpgrade();
		InitSpeedBlock();
		InitQueuePlaceBlock();
	}

	private void InitSpeedBlock()
	{
		for (int i = 0; i < speedGameObjects.Length; i++)
		{
			int num = _tempSpeedUpgrades[i];
			bool active = i == 0 || (i > 0 && _tempSpeedUpgrades[i - 1] > 0);
			bool flag = num == 0;
			speedBuyBlock[i].gameObject.SetActive(num < _questRoomConfig.Speeds.Count);
			if (num < _questRoomConfig.Speeds.Count)
			{
				string text = ((num > 0) ? $"-{_questRoomConfig.Speeds[num - 1].Sec - _questRoomConfig.Speeds[num].Sec:f2}" : "-0.0");
				text = text + " " + _localizationManager.GetText("sec");
				string ratingProfitText = (flag ? _questRoomConfig.Places[i].RatingAdd.Format("+") : _questRoomConfig.Speeds[num].RatingAdd.Format("+"));
				BigInteger coinsCost = (flag ? _questRoomConfig.Places[i].CoinsNeed : (_questRoomConfig.Speeds[num].CoinsNeed * (i * 2 + 1)));
				BigInteger ratingCost = (flag ? _questRoomConfig.Places[i].RatingNeed : _questRoomConfig.Speeds[num].RatingNeed);
				speedBuyBlock[i].Init(text, ratingProfitText, coinsCost, ratingCost, flag);
			}
			else
			{
				speedBuyBlock[i].Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
			}
			speedText[i].text = (flag ? _questRoomConfig.Speeds[0].Sec.ToString(CultureInfo.InvariantCulture) : _questRoomConfig.Speeds[num - 1].Sec.ToString(CultureInfo.InvariantCulture));
			TextMeshProUGUI obj = speedText[i];
			obj.text = obj.text + " " + _localizationManager.GetText("sec");
			speedTitleText[i].text = (flag ? _localizationManager.GetText("quest_room_place") : _localizationManager.GetText("quest_room_speed"));
			upgIcons[i].sprite = (flag ? iconUpgNotary : iconUpgTime);
			speedGameObjects[i].SetActive(active);
			speedUpgradesEnds[i].SetActive(num >= _questRoomConfig.Speeds.Count);
		}
	}

	private void InitQueuePlaceBlock()
	{
		if (_tempQueuePlaceUpgrade < _questRoomConfig.QueuePlaces.Count)
		{
			string profitText = "+1";
			string ratingProfitText = _questRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd.Format("+");
			BigInteger coinsNeed = _questRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
			BigInteger ratingNeed = _questRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
			queuePlaceBuyBlock.Init(profitText, ratingProfitText, coinsNeed, ratingNeed, isNewButton: false);
		}
		else
		{
			queuePlaceBuyBlock.Init(string.Empty, string.Empty, 0, 0, isNewButton: false);
		}
		queuePlaceText.text = _tempQueuePlaceUpgrade.ToString();
		queuePlaceUpgradesEnds.SetActive(_tempQueuePlaceUpgrade >= _questRoomConfig.QueuePlaces.Count);
		queuePlaceBuyBlock.gameObject.SetActive(_tempQueuePlaceUpgrade < _questRoomConfig.QueuePlaces.Count);
	}

	private void UpdateCosts()
	{
		RoomPanelBuyBlock[] array = speedBuyBlock;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].UpdateCosts();
		}
		queuePlaceBuyBlock.UpdateCosts();
	}

	private void OnSpeedBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		int num = MiscExtensions.IndexOf(speedBuyBlock, buyBlock);
		int num2 = _tempSpeedUpgrades[num];
		bool flag = num2 == 0;
		BigInteger bigInteger = (flag ? _questRoomConfig.Places[num].CoinsNeed : _questRoomConfig.Speeds[num2].CoinsNeed);
		BigInteger bigInteger2 = (flag ? _questRoomConfig.Places[num].RatingNeed : _questRoomConfig.Speeds[num2].RatingNeed);
		BigInteger quantity = (flag ? _questRoomConfig.Places[num].RatingAdd : _questRoomConfig.Speeds[num2].RatingAdd);
		if (bigInteger <= _metaGameHelper.GetCoins() && bigInteger2 <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-bigInteger);
			_metaGameHelper.AddRating(quantity);
			_tempSpeedUpgrades[num]++;
			_questRoomObject.Save(_tempSpeedUpgrades, _tempQueuePlaceUpgrade, _questRoomObject.IsRoomBlocked, _questRoomObject.IsBuyingBlocked);
			InitSpeedBlock();
			_signalBus.Fire(new SignalRoomSpeedUpgrade(_questRoomObject, num2 + 1));
		}
	}

	private void OnQueuePlaceLevelBuyButtonClick(RoomPanelBuyBlock buyBlock)
	{
		BigInteger coinsNeed = _questRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].CoinsNeed;
		BigInteger ratingNeed = _questRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingNeed;
		BigInteger ratingAdd = _questRoomConfig.QueuePlaces[_tempQueuePlaceUpgrade].RatingAdd;
		if (coinsNeed <= _metaGameHelper.GetCoins() && ratingNeed <= _metaGameHelper.GetRating())
		{
			_metaGameHelper.AddCoins(-coinsNeed);
			_metaGameHelper.AddRating(ratingAdd);
			_tempQueuePlaceUpgrade++;
			_questRoomObject.Save(_tempSpeedUpgrades, _tempQueuePlaceUpgrade, _questRoomObject.IsRoomBlocked, _questRoomObject.IsBuyingBlocked);
			InitQueuePlaceBlock();
			_signalBus.Fire(new SignalRoomQueuePlaceUpgrade(_questRoomObject, _questRoomObject.GetQueuePlaceUpgrade()));
		}
	}

	private void OnNextRoomButtonClick()
	{
		BaseRoomObject nextOpenRoom = _roomsHolder.GetNextOpenRoom(_questRoomObject);
		OnButtonCloseClicked();
		nextOpenRoom.OpenRoomPanel();
	}

	private void OnPrevRoomButtonClick()
	{
		BaseRoomObject prevOpenRoom = _roomsHolder.GetPrevOpenRoom(_questRoomObject);
		OnButtonCloseClicked();
		prevOpenRoom.OpenRoomPanel();
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}
}
