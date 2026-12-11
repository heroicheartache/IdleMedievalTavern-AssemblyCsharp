using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SkillAddingPanel : UIPanel
{
	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private SkillAddingPanelItem itemTemplate;

	[SerializeField]
	private Transform itemContent;

	private SignalBus _signalBus;

	private HeroAbilityService _heroAbilityService;

	private CustomHero _selectedHero;

	private HeroAbilitySlot _selectedSlot;

	private List<SkillAddingPanelItem> _items;

	private List<HeroAbility> _abilities;

	[Inject]
	public void Construct(SignalBus signalBus, HeroAbilityService heroAbilityService)
	{
		_signalBus = signalBus;
		_heroAbilityService = heroAbilityService;
	}

	private void Start()
	{
		itemTemplate.gameObject.SetActive(value: false);
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
	}

	public override void Show()
	{
		base.Show();
		UpdateView();
		_signalBus.Fire<SignalOpenSkillAddingPanel>();
	}

	public override void Hide()
	{
		base.Hide();
		SetData(null, null);
	}

	public void SetData(CustomHero hero, HeroAbilitySlot slot)
	{
		_selectedHero = hero;
		_selectedSlot = slot;
	}

	private void UpdateView()
	{
		if (_items != null)
		{
			foreach (SkillAddingPanelItem item in _items)
			{
				Object.Destroy(item.gameObject);
			}
			_items = null;
		}
		_items = new List<SkillAddingPanelItem>();
		_abilities = _heroAbilityService.GetAvailableToBuyAbilities(_selectedHero.characteristics, _selectedSlot.rarity);
		foreach (HeroAbility ability in _abilities)
		{
			string localizedName = _heroAbilityService.GetLocalizedName(ability.id);
			Sprite iconSprite = _heroAbilityService.GetIconSprite(ability.id);
			SkillAddingPanelItem skillAddingPanelItem = Object.Instantiate(itemTemplate, itemContent);
			skillAddingPanelItem.UpdateView(localizedName, _selectedSlot.rarity, iconSprite);
			skillAddingPanelItem.OnSkillButtonClick += OnSkillItemClick;
			skillAddingPanelItem.gameObject.SetActive(value: true);
			_items.Add(skillAddingPanelItem);
		}
	}

	private void OnSkillItemClick(SkillAddingPanelItem item)
	{
		int index = _items.IndexOf(item);
		HeroAbility ability = _abilities[index];
		_uiService.GetPanel<SkillInfoPanel>().SetData(_selectedHero, _selectedSlot, ability, 1, justForInfo: false);
		_uiService.PushPanel<SkillInfoPanel>();
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}
}
