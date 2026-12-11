using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BrokenEquipmentPanel : UIPanel
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private GameObject wornOutBlock;

	[SerializeField]
	private Transform wornOutContent;

	[SerializeField]
	private BrokenEquipmentPanelWornItem wornItemTemplate;

	[SerializeField]
	private GameObject brokenBlock;

	[SerializeField]
	private Transform brokenContent;

	[SerializeField]
	private BrokenEquipmentPanelBrokenItem brokenItemTemplate;

	private ResourceLoader _resourceLoader;

	private ConfigManager _configManager;

	private List<BrokenEquipmentPanelWornItem> _wornItems;

	private List<BrokenEquipmentPanelBrokenItem> _brokenItems;

	[Inject]
	private void Construct(ResourceLoader resourceLoader, ConfigManager configManager)
	{
		_resourceLoader = resourceLoader;
		_configManager = configManager;
	}

	private void Start()
	{
		closeButton.onClick.AddListener(OnButtonCloseClick);
	}

	public override void Show()
	{
		wornItemTemplate.gameObject.SetActive(value: false);
		brokenItemTemplate.gameObject.SetActive(value: false);
		base.Show();
	}

	public void Init(List<string> wornItems, List<string> brokenItems)
	{
		if (_wornItems != null)
		{
			foreach (BrokenEquipmentPanelWornItem wornItem in _wornItems)
			{
				Object.Destroy(wornItem.gameObject);
			}
			_wornItems = null;
		}
		if (_brokenItems != null)
		{
			foreach (BrokenEquipmentPanelBrokenItem brokenItem in _brokenItems)
			{
				Object.Destroy(brokenItem.gameObject);
			}
			_brokenItems = null;
		}
		_wornItems = new List<BrokenEquipmentPanelWornItem>();
		wornOutBlock.SetActive(wornItems.Count > 0);
		foreach (string wornItem2 in wornItems)
		{
			BrokenEquipmentPanelWornItem brokenEquipmentPanelWornItem = Object.Instantiate(wornItemTemplate, wornOutContent);
			brokenEquipmentPanelWornItem.gameObject.SetActive(value: true);
			brokenEquipmentPanelWornItem.SetResourceLoader(_resourceLoader);
			brokenEquipmentPanelWornItem.SetConfigManager(_configManager);
			brokenEquipmentPanelWornItem.SetUIService(_uiService);
			brokenEquipmentPanelWornItem.Init(wornItem2);
			_wornItems.Add(brokenEquipmentPanelWornItem);
		}
		_brokenItems = new List<BrokenEquipmentPanelBrokenItem>();
		brokenBlock.SetActive(brokenItems.Count > 0);
		foreach (string brokenItem2 in brokenItems)
		{
			BrokenEquipmentPanelBrokenItem brokenEquipmentPanelBrokenItem = Object.Instantiate(brokenItemTemplate, brokenContent);
			brokenEquipmentPanelBrokenItem.gameObject.SetActive(value: true);
			brokenEquipmentPanelBrokenItem.SetResourceLoader(_resourceLoader);
			brokenEquipmentPanelBrokenItem.SetConfigManager(_configManager);
			brokenEquipmentPanelBrokenItem.SetUIService(_uiService);
			brokenEquipmentPanelBrokenItem.Init(brokenItem2);
			_brokenItems.Add(brokenEquipmentPanelBrokenItem);
		}
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonCloseClick();
	}

	private void OnButtonCloseClick()
	{
		_uiService.PopPanel();
	}
}
