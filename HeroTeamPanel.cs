using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class HeroTeamPanel : UIPanel
{
	[SerializeField]
	private Sprite creamButtonSprite;

	[SerializeField]
	private Sprite creamAButtonSprite;

	[SerializeField]
	private Sprite blueButtonSprite;

	[SerializeField]
	private Sprite blueAButtonSprite;

	[SerializeField]
	private Button closePanelButton;

	[SerializeField]
	private GameObject classesButtons;

	[SerializeField]
	private Button allClassesButton;

	[SerializeField]
	private Button warriorClassButton;

	[SerializeField]
	private Button rangerClassButton;

	[SerializeField]
	private Button saboteurClassButton;

	[SerializeField]
	private Button hireHeroButton;

	[SerializeField]
	private ScrollRect itemsScrollRect;

	[SerializeField]
	private HeroTeamPanelItem itemTemplate;

	[SerializeField]
	private Transform itemsParent;

	[SerializeField]
	private GameObject noHeroesObject;

	private SignalBus _signalBus;

	private ResourceLoader _resourceLoader;

	private GameSave _gameSave;

	private CustomHeroService _customHeroService;

	private HeroInfoPanelController _heroInfoPanelController;

	private HeroNamesService _heroNamesService;

	private HeroAvatarService _heroAvatarService;

	private MetaQuestsService _metaQuestsService;

	private HeroAbilityService _heroAbilityService;

	private LocalizationManager _localizationManager;

	private CustomHeroComparer _customHeroComparer;

	private HeroTeamPanelHeroClassType _selectedClass;

	private List<CustomHero> _cachedHeroes;

	private List<HeroTeamPanelItem> _items;

	private bool _selectForQuest;

	private MetaQuest _selectForQuestData;

	private SelectHeroUIDelegate _selectCallback;

	[Inject]
	public void Construct(SignalBus signalBus, LocalizationManager localizationManager, ResourceLoader resourceLoader, GameSave gameSave, CustomHeroService customHeroService, HeroInfoPanelController heroInfoPanelController, HeroNamesService heroNamesService, HeroAvatarService heroAvatarService, MetaQuestsService metaQuestsService, HeroAbilityService heroAbilityService)
	{
		_signalBus = signalBus;
		_localizationManager = localizationManager;
		_resourceLoader = resourceLoader;
		_gameSave = gameSave;
		_customHeroService = customHeroService;
		_heroInfoPanelController = heroInfoPanelController;
		_heroNamesService = heroNamesService;
		_heroAvatarService = heroAvatarService;
		_metaQuestsService = metaQuestsService;
		_heroAbilityService = heroAbilityService;
		_customHeroComparer = new CustomHeroComparer(_customHeroService);
		_signalBus.Subscribe<SignalCustomHeroFired>(() =>
		{
			UpdateView(forceUpdate: true);
		});
		_signalBus.Subscribe<SignalCustomHeroHired>(() =>
		{
			UpdateView(forceUpdate: true);
		});
		_signalBus.Subscribe<SignalHeroUpgraded>(UpdateItemsParams);
		_signalBus.Subscribe<SignalHeroEquipmentChanged>(UpdateItemsParams);
	}

	private void Start()
	{
		closePanelButton.onClick.AddListener(OnButtonClosePanelClick);
		allClassesButton.onClick.AddListener(OnButtonAllClassesClick);
		warriorClassButton.onClick.AddListener(OnButtonWarriorClassClick);
		rangerClassButton.onClick.AddListener(OnButtonRangerClassClick);
		saboteurClassButton.onClick.AddListener(OnButtonSaboteurClassClick);
		hireHeroButton.onClick.AddListener(OnButtonHireHeroClick);
		itemTemplate.gameObject.SetActive(value: false);
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalScrollsCurrenciesShow>();
		itemsScrollRect.verticalNormalizedPosition = 1f;
		UpdateView(forceUpdate: true);
		if (!_selectForQuest || (_gameSave.SimpleValues.TavernNumber == 1 && _gameSave.Tutorial.TutorialStage <= 6))
		{
			_signalBus.Fire<SignalOpenHeroTeamPanel>();
		}
	}

	public override void Hide()
	{
		base.Hide();
		if (_selectForQuest || (_gameSave.SimpleValues.TavernNumber == 1 && _gameSave.Tutorial.TutorialStage <= 6))
		{
			_signalBus.Fire<SignalScrollsCurrenciesShow>();
		}
		else
		{
			_signalBus.Fire<SignalScrollsCurrenciesHide>();
		}
		_selectForQuest = false;
		_selectForQuestData = null;
		_selectCallback = null;
		_selectedClass = HeroTeamPanelHeroClassType.All;
		if (!_selectForQuest)
		{
			_signalBus.Fire<SignalCloseHeroTeamPanel>();
		}
	}

	public void SetSelectForQuest(MetaQuest metaQuest, SelectHeroUIDelegate callback)
	{
		_selectForQuest = true;
		_selectForQuestData = metaQuest;
		_selectCallback = callback;
		if (_selectForQuestData != null)
		{
			_selectedClass = metaQuest.heroRequirements.heroClass switch
			{
				QuestHeroClass.All => HeroTeamPanelHeroClassType.All, 
				QuestHeroClass.Knight => HeroTeamPanelHeroClassType.Warrior, 
				QuestHeroClass.Ranger => HeroTeamPanelHeroClassType.Ranger, 
				QuestHeroClass.Saboteur => HeroTeamPanelHeroClassType.Saboteur, 
				QuestHeroClass.None => throw new Exception(), 
				_ => throw new NotImplementedException(), 
			};
		}
	}

	public void UpdateView(bool forceUpdate)
	{
		if (forceUpdate || _cachedHeroes == null)
		{
			_cachedHeroes = new List<CustomHero>(_customHeroService.GetList());
			if (_selectForQuest)
			{
				_cachedHeroes.Sort(new CustomHeroComparerQuests(_metaQuestsService, _customHeroService));
			}
			else
			{
				_cachedHeroes.Sort(_customHeroComparer);
			}
			_cachedHeroes.Reverse();
		}
		List<CustomHero> filteredHeroes = GetFilteredHeroes();
		if (_items != null)
		{
			foreach (HeroTeamPanelItem item in _items)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_items = null;
		}
		_items = new List<HeroTeamPanelItem>();
		foreach (CustomHero item2 in filteredHeroes)
		{
			HeroTeamPanelItem heroTeamPanelItem = UnityEngine.Object.Instantiate(itemTemplate, itemsParent);
			heroTeamPanelItem.SetResourceLoader(_resourceLoader);
			heroTeamPanelItem.SetHeroNamesService(_heroNamesService);
			heroTeamPanelItem.SetHeroAvatarService(_heroAvatarService);
			heroTeamPanelItem.SetCustomHeroService(_customHeroService);
			heroTeamPanelItem.SetMetaQuestService(_metaQuestsService);
			heroTeamPanelItem.SetGamingSavingSystem(_gameSave);
			heroTeamPanelItem.SetHeroAbilityService(_heroAbilityService);
			heroTeamPanelItem.SetLocalizationManaher(_localizationManager);
			heroTeamPanelItem.SetHero(item2);
			heroTeamPanelItem.UpdateView(item2);
			heroTeamPanelItem.OnHeroTeamPanelPlayerHeroItemClick += OnHeroTeamPanelPlayerHeroItemClick;
			heroTeamPanelItem.gameObject.SetActive(value: true);
			_items.Add(heroTeamPanelItem);
		}
		noHeroesObject.SetActive(filteredHeroes.Count == 0);
		UpdateCategoryButtons();
	}

	private void UpdateCategoryButtons()
	{
		allClassesButton.GetComponent<Image>().sprite = ((_selectedClass == HeroTeamPanelHeroClassType.All) ? creamButtonSprite : blueButtonSprite);
		allClassesButton.spriteState = ((_selectedClass == HeroTeamPanelHeroClassType.All) ? GetActiveSpriteState() : GetInactiveSpriteState());
		warriorClassButton.GetComponent<Image>().sprite = ((_selectedClass == HeroTeamPanelHeroClassType.Warrior) ? creamButtonSprite : blueButtonSprite);
		warriorClassButton.spriteState = ((_selectedClass == HeroTeamPanelHeroClassType.Warrior) ? GetActiveSpriteState() : GetInactiveSpriteState());
		rangerClassButton.GetComponent<Image>().sprite = ((_selectedClass == HeroTeamPanelHeroClassType.Ranger) ? creamButtonSprite : blueButtonSprite);
		rangerClassButton.spriteState = ((_selectedClass == HeroTeamPanelHeroClassType.Ranger) ? GetActiveSpriteState() : GetInactiveSpriteState());
		saboteurClassButton.GetComponent<Image>().sprite = ((_selectedClass == HeroTeamPanelHeroClassType.Saboteur) ? creamButtonSprite : blueButtonSprite);
		saboteurClassButton.spriteState = ((_selectedClass == HeroTeamPanelHeroClassType.Saboteur) ? GetActiveSpriteState() : GetInactiveSpriteState());
	}

	private void UpdateItemsParams()
	{
		if (_items == null)
		{
			return;
		}
		int i;
		for (i = 0; i < _items.Count; i++)
		{
			CustomHero customHero = _cachedHeroes.First((CustomHero x) => x.uuid == _cachedHeroes[i].uuid);
			_items[i].SetHero(customHero);
			_items[i].UpdateParams(customHero.characteristics);
		}
	}

	private void OnHeroTeamPanelPlayerHeroItemClick(HeroTeamPanelItem item)
	{
		if (!_metaQuestsService.IsHeroOnQuest(item.Hero))
		{
			if (_selectForQuest)
			{
				_selectCallback(item.Hero);
			}
			else
			{
				_heroInfoPanelController.OpenPlayerCustomHeroesPanel(item.Hero.uuid);
			}
		}
	}

	private List<CustomHero> GetFilteredHeroes()
	{
		List<CustomHero> list = new List<CustomHero>();
		foreach (CustomHero cachedHero in _cachedHeroes)
		{
			if (_selectedClass != HeroTeamPanelHeroClassType.All)
			{
				switch (cachedHero.characteristics.heroClass)
				{
				case HeroClassType.Knight:
					if (_selectedClass != HeroTeamPanelHeroClassType.Warrior)
					{
						continue;
					}
					break;
				case HeroClassType.Ranger:
					if (_selectedClass != HeroTeamPanelHeroClassType.Ranger)
					{
						continue;
					}
					break;
				case HeroClassType.Saboteur:
					if (_selectedClass != HeroTeamPanelHeroClassType.Saboteur)
					{
						continue;
					}
					break;
				}
			}
			list.Add(cachedHero);
		}
		return list;
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonClosePanelClick();
	}

	private void OnButtonClosePanelClick()
	{
		_uiService.PopPanel();
	}

	private void OnButtonHireHeroClick()
	{
		HeroShopPanel panel = _uiService.GetPanel<HeroShopPanel>();
		if (_selectForQuest)
		{
			panel.SetSelectForQuest(_selectForQuestData, _selectCallback);
		}
		_uiService.PushPanel<HeroShopPanel>();
	}

	private void OnButtonAllClassesClick()
	{
		if (_selectedClass != HeroTeamPanelHeroClassType.All)
		{
			_selectedClass = HeroTeamPanelHeroClassType.All;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonWarriorClassClick()
	{
		if (_selectedClass != HeroTeamPanelHeroClassType.Warrior)
		{
			_selectedClass = HeroTeamPanelHeroClassType.Warrior;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonRangerClassClick()
	{
		if (_selectedClass != HeroTeamPanelHeroClassType.Ranger)
		{
			_selectedClass = HeroTeamPanelHeroClassType.Ranger;
			UpdateView(forceUpdate: false);
		}
	}

	private void OnButtonSaboteurClassClick()
	{
		if (_selectedClass != HeroTeamPanelHeroClassType.Saboteur)
		{
			_selectedClass = HeroTeamPanelHeroClassType.Saboteur;
			UpdateView(forceUpdate: false);
		}
	}

	private SpriteState GetActiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = creamButtonSprite,
			pressedSprite = creamAButtonSprite,
			selectedSprite = creamButtonSprite,
			disabledSprite = allClassesButton.spriteState.disabledSprite
		};
	}

	private SpriteState GetInactiveSpriteState()
	{
		return new SpriteState
		{
			highlightedSprite = blueButtonSprite,
			pressedSprite = blueAButtonSprite,
			selectedSprite = blueButtonSprite,
			disabledSprite = allClassesButton.spriteState.disabledSprite
		};
	}
}
