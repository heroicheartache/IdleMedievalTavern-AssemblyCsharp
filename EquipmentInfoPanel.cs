using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class EquipmentInfoPanel : UIPanel
{
	public delegate void AddButtonClickDelegate(GameItemEquipment newItem);

	public delegate void RemoveButtonClickDelegate();

	public delegate void PutOnButtonClickDelegate(GameItemEquipment newItem);

	public delegate void TakeOffButtonClickDelegate();

	public delegate void ChangeButtonClickDelegate(GameItemEquipment newItem);

	public delegate void GetButtonClickDelegate(GameItemEquipment newItem);

	[SerializeField]
	private GameObject bodyCurrent;

	[SerializeField]
	private GameObject bodyNew;

	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private Button putOnButton;

	[SerializeField]
	private Button takeOffButton;

	[SerializeField]
	private Button addButton;

	[SerializeField]
	private Button removeButton;

	[SerializeField]
	private Button changeButton;

	[SerializeField]
	private Button getButton;

	[SerializeField]
	private Color defaultParamsTextColor;

	[SerializeField]
	private Color goodParamsTextColor;

	[SerializeField]
	private Color badParamsTextColor;

	[SerializeField]
	private Color warriorColor;

	[SerializeField]
	private Color rangerColor;

	[SerializeField]
	private Color saboteurColor;

	[Header("Current description")]
	[SerializeField]
	private Image currentClassIconImage;

	[SerializeField]
	private Image[] currentStarImages;

	[SerializeField]
	private Image currentIconImage;

	[SerializeField]
	private TextMeshProUGUI currentNameText;

	[SerializeField]
	private GameObject currentPowerParam;

	[SerializeField]
	private TextMeshProUGUI currentPowerParamText;

	[SerializeField]
	private Image currentBottomPanel;

	[SerializeField]
	private TextMeshProUGUI currentRaritySkillText;

	[SerializeField]
	private GameObject currentRareImage;

	[SerializeField]
	private GameObject currentLegendaryImage;

	[Header("New description")]
	[SerializeField]
	private Image newClassIconImage;

	[SerializeField]
	private Image[] newStarImages;

	[SerializeField]
	private Image newIconImage;

	[SerializeField]
	private TextMeshProUGUI newNameText;

	[SerializeField]
	private GameObject newPowerParam;

	[SerializeField]
	private TextMeshProUGUI newPowerParamText;

	[SerializeField]
	private Image newBottomPanel;

	[SerializeField]
	private GameObject arrowUp;

	[SerializeField]
	private GameObject arrowDown;

	[SerializeField]
	private TextMeshProUGUI newRaritySkillText;

	[SerializeField]
	private GameObject newRareImage;

	[SerializeField]
	private GameObject newLegendaryImage;

	private SignalBus _signalBus;

	private ResourceLoader _resourceLoader;

	private LocalizationManager _localizationManager;

	private ConfigManager _configManager;

	private GameItemEquipment _rightItem;

	public AddButtonClickDelegate OnAddButtonClick;

	public RemoveButtonClickDelegate OnRemoveButtonClick;

	public PutOnButtonClickDelegate OnPutOnButtonClick;

	public TakeOffButtonClickDelegate OnTakeOffButtonClick;

	public ChangeButtonClickDelegate OnChangeButtonClick;

	public GetButtonClickDelegate OnGetButtonClick;

	[Inject]
	public void Construct(SignalBus signalBus, ResourceLoader resourceLoader, LocalizationManager localizationManager, ConfigManager configManager)
	{
		_signalBus = signalBus;
		_resourceLoader = resourceLoader;
		_localizationManager = localizationManager;
		_configManager = configManager;
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalOpenEquipmentInfoPanel>();
	}

	public override void Hide()
	{
		base.Hide();
		_signalBus.Fire<SignalCloseEquipmentInfoPanel>();
	}

	private void Start()
	{
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		putOnButton.onClick.AddListener(OnButtonPutOnClick);
		takeOffButton.onClick.AddListener(OnButtonTakeOffClick);
		addButton.onClick.AddListener(OnButtonAddClick);
		removeButton.onClick.AddListener(OnButtonRemoveClick);
		changeButton.onClick.AddListener(OnButtonChangeClick);
		getButton.onClick.AddListener(OnButtonGetClick);
	}

	public void Init(GameItemEquipment leftItem, GameItemEquipment rightItem, bool putOnButtonEnabled, bool takeOffButtonEnabled, bool addButtonEnabled, bool removeButtonEnabled, bool changeButtonEnabled, bool getButtonEnabled, bool closePanelButtonEnabled)
	{
		closePanelButton.gameObject.SetActive(closePanelButtonEnabled);
		_rightItem = rightItem;
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		GameItemInfo gameItemInfo = ((leftItem != null) ? itemsConfig.AllItemInfos[leftItem.itemId] : null);
		GameItemInfo gameItemInfo2 = ((rightItem != null) ? itemsConfig.AllItemInfos[rightItem.itemId] : null);
		bodyCurrent.SetActive(gameItemInfo != null && gameItemInfo2 != null);
		bodyNew.SetActive(value: true);
		putOnButton.gameObject.SetActive(putOnButtonEnabled);
		takeOffButton.gameObject.SetActive(takeOffButtonEnabled);
		addButton.gameObject.SetActive(addButtonEnabled);
		removeButton.gameObject.SetActive(removeButtonEnabled);
		changeButton.gameObject.SetActive(changeButtonEnabled);
		getButton.gameObject.SetActive(getButtonEnabled);
		if (gameItemInfo != null)
		{
			if (gameItemInfo.HeroClass == GameItemHeroClass.Saboteur)
			{
				currentBottomPanel.color = saboteurColor;
			}
			else if (gameItemInfo.HeroClass == GameItemHeroClass.Ranger)
			{
				currentBottomPanel.color = rangerColor;
			}
			else
			{
				currentBottomPanel.color = warriorColor;
			}
			currentClassIconImage.sprite = _resourceLoader.GetGameItemHeroClassIconSprite(gameItemInfo.HeroClass);
			for (int i = 0; i < currentStarImages.Length; i++)
			{
				currentStarImages[i].gameObject.SetActive(i < gameItemInfo.SubLevel);
			}
			currentIconImage.sprite = _resourceLoader.GetItemSprite(gameItemInfo.Image, gameItemInfo);
			currentNameText.text = FormatTitle(_localizationManager.GetText(gameItemInfo.Title));
			currentPowerParam.SetActive(gameItemInfo.Power > 0);
			currentPowerParamText.text = gameItemInfo.Power.ToString();
			currentRareImage.SetActive(gameItemInfo.Rarity.Equals(GameItemRarity.Rare));
			currentLegendaryImage.SetActive(gameItemInfo.Rarity.Equals(GameItemRarity.Legendary));
			TextMeshProUGUI textMeshProUGUI = currentRaritySkillText;
			textMeshProUGUI.text = gameItemInfo.Rarity switch
			{
				GameItemRarity.Common => _localizationManager.GetText("common_item_skill"), 
				GameItemRarity.Rare => _localizationManager.GetText("rare_item_skill"), 
				GameItemRarity.Legendary => _localizationManager.GetText("legendary_item_skill"), 
				_ => throw new NotImplementedException(), 
			};
		}
		if (gameItemInfo2 != null)
		{
			if (gameItemInfo2.HeroClass == GameItemHeroClass.Saboteur)
			{
				newBottomPanel.color = saboteurColor;
			}
			else if (gameItemInfo2.HeroClass == GameItemHeroClass.Ranger)
			{
				newBottomPanel.color = rangerColor;
			}
			else
			{
				newBottomPanel.color = warriorColor;
			}
			newClassIconImage.sprite = _resourceLoader.GetGameItemHeroClassIconSprite(gameItemInfo2.HeroClass);
			for (int j = 0; j < newStarImages.Length; j++)
			{
				newStarImages[j].gameObject.SetActive(j < gameItemInfo2.SubLevel);
			}
			newIconImage.sprite = _resourceLoader.GetItemSprite(gameItemInfo2.Image, gameItemInfo2);
			newNameText.text = FormatTitle(_localizationManager.GetText(gameItemInfo2.Title));
			newPowerParam.SetActive(gameItemInfo2.Power > 0);
			newPowerParamText.text = gameItemInfo2.Power.ToString();
			newRareImage.SetActive(gameItemInfo2.Rarity.Equals(GameItemRarity.Rare));
			newLegendaryImage.SetActive(gameItemInfo2.Rarity.Equals(GameItemRarity.Legendary));
			TextMeshProUGUI textMeshProUGUI = newRaritySkillText;
			textMeshProUGUI.text = gameItemInfo2.Rarity switch
			{
				GameItemRarity.Common => _localizationManager.GetText("common_item_skill"), 
				GameItemRarity.Rare => _localizationManager.GetText("rare_item_skill"), 
				GameItemRarity.Legendary => _localizationManager.GetText("legendary_item_skill"), 
				_ => throw new NotImplementedException(), 
			};
		}
		currentPowerParamText.color = defaultParamsTextColor;
		newPowerParamText.color = defaultParamsTextColor;
		arrowUp.SetActive(value: false);
		arrowDown.SetActive(value: false);
		if (gameItemInfo != null && gameItemInfo2 != null)
		{
			if (gameItemInfo2.Power > gameItemInfo.Power)
			{
				newPowerParamText.color = goodParamsTextColor;
				arrowUp.SetActive(value: true);
			}
			else if (gameItemInfo2.Power < gameItemInfo.Power)
			{
				newPowerParamText.color = badParamsTextColor;
				arrowDown.SetActive(value: true);
			}
		}
	}

	private string FormatTitle(string title)
	{
		int num = 2;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < title.Length; i++)
		{
			if (title[i] == ' ' && num > 0)
			{
				stringBuilder.Append("<br>");
				num--;
			}
			else
			{
				stringBuilder.Append(title[i]);
			}
		}
		return stringBuilder.ToString();
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}

	private void OnButtonPutOnClick()
	{
		OnPutOnButtonClick?.Invoke(_rightItem);
	}

	private void OnButtonTakeOffClick()
	{
		OnTakeOffButtonClick?.Invoke();
	}

	private void OnButtonAddClick()
	{
		OnAddButtonClick?.Invoke(_rightItem);
	}

	private void OnButtonRemoveClick()
	{
		OnRemoveButtonClick?.Invoke();
	}

	private void OnButtonChangeClick()
	{
		OnChangeButtonClick?.Invoke(_rightItem);
	}

	private void OnButtonGetClick()
	{
		OnGetButtonClick?.Invoke(_rightItem);
	}
}
