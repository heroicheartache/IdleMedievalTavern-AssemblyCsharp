using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

[DefaultExecutionOrder(-1000)]
public class TutorialScenario1 : MonoBehaviour
{
	[SerializeField]
	private GameObject hint1_1_welcome;

	[SerializeField]
	private GameObject hint1_2_welcome;

	[SerializeField]
	private GameObject hint1_3_welcome;

	[SerializeField]
	private GameObject hint2_1_visitors;

	[SerializeField]
	private GameObject hint2_2_visitors;

	[SerializeField]
	private GameObject hint3_1_upgrade_tavern;

	[SerializeField]
	private GameObject hint3_1_action_open_bar_panel;

	[SerializeField]
	private GameObject hint3_2_add_table;

	[SerializeField]
	private GameObject hint3_2_action_add_table;

	[SerializeField]
	private GameObject hint3_3_increase_queue;

	[SerializeField]
	private GameObject hint3_3_action_increase_queue;

	[SerializeField]
	private GameObject hint3_4_upgrade_drink;

	[SerializeField]
	private GameObject hint3_4_action_upgrade_drink;

	[SerializeField]
	private GameObject hint3_4_action_close_bar_panel;

	[SerializeField]
	private GameObject hint3_5_rating;

	[SerializeField]
	private GameObject hint4_1_quest_room;

	[SerializeField]
	private GameObject hint4_1_action_open_quest_panel;

	[SerializeField]
	private GameObject hint4_2_increase_quest_cost;

	[SerializeField]
	private GameObject hint4_2_action_increase_cost;

	[SerializeField]
	private GameObject hint4_3_take_quest;

	[SerializeField]
	private GameObject hint4_3_action_take_quest;

	[SerializeField]
	private GameObject hint5_1_buy_dinning_room;

	[SerializeField]
	private GameObject hint5_1_action_buy_dinning_room;

	[SerializeField]
	private GameObject hint6_1_open_task_panel;

	[SerializeField]
	private GameObject hint6_1_action_open_task_panel;

	[SerializeField]
	private GameObject hint6_2_take_reward;

	[SerializeField]
	private GameObject hint6_2_action_take_reward;

	[SerializeField]
	private GameObject hint6_3_end;

	[SerializeField]
	private GameObject hint7_1_meta_quest_hello;

	[SerializeField]
	private GameObject hint7_2_metq_quest_hello;

	[SerializeField]
	private GameObject hint7_2_action_open_quests_panel;

	[SerializeField]
	private GameObject hint7_3_add_character;

	[SerializeField]
	private GameObject hint7_3_action_add_character;

	[SerializeField]
	private GameObject hint7_4_character_shop;

	[SerializeField]
	private GameObject hint7_4_action_open_character_shop;

	[SerializeField]
	private GameObject hint7_5_buy_character;

	[SerializeField]
	private GameObject hint7_5_action_buy_character;

	[SerializeField]
	private GameObject hint7_6_buy_character2;

	[SerializeField]
	private GameObject hint7_6_action_buy_character2;

	[SerializeField]
	private GameObject hint7_7_upgrade_character;

	[SerializeField]
	private GameObject hint7_8_character_level;

	[SerializeField]
	private GameObject hint7_8_action_open_level_panel;

	[SerializeField]
	private GameObject hint7_8_action_upgrade_level;

	[SerializeField]
	private GameObject hint7_9_character_skill;

	[SerializeField]
	private GameObject hint7_9_action_open_skill_panel;

	[SerializeField]
	private GameObject hint7_9_action_upgrade_skill;

	[SerializeField]
	private GameObject hint7_10_give_equipment;

	[SerializeField]
	private GameObject hint7_10_action_open_equipment;

	[SerializeField]
	private GameObject hint7_10_action_change_equipment;

	[SerializeField]
	private GameObject hint7_11_no_good_equipment;

	[SerializeField]
	private GameObject hint7_11_action_open_trader;

	[SerializeField]
	private GameObject hint7_12_trader_hint;

	[SerializeField]
	private GameObject hint7_12_action_trade;

	[SerializeField]
	private GameObject hint7_12_action_trade_confirm;

	[SerializeField]
	private GameObject hint7_12_action_get_item;

	[SerializeField]
	private GameObject hint7_12_action_close_trader;

	[SerializeField]
	private GameObject hint7_13_give_equipment;

	[SerializeField]
	private GameObject hint7_13_action_give_equipment;

	[SerializeField]
	private GameObject hint7_13_action_change_equipment;

	[SerializeField]
	private GameObject hint7_14_hero_ready;

	[SerializeField]
	private GameObject hint7_14_action_take_quest;

	[SerializeField]
	private GameObject hint8_1_speed_up_quest;

	[SerializeField]
	private GameObject hint8_1_action_speed_up_quest;

	[SerializeField]
	private GameObject hint8_2_quest_result;

	[SerializeField]
	private GameObject hint8_2_action_quest_result;

	[SerializeField]
	private GameObject hint8_3_quest_take_result;

	[SerializeField]
	private GameObject hint8_3_action_quest_take_result;

	[SerializeField]
	private GameObject hint8_4_congrats;

	[SerializeField]
	private GameObject hint8_4_action_close_quests_panel;

	[SerializeField]
	private GameObject hint8_5_team;

	[SerializeField]
	private GameObject hint8_6_store;

	[SerializeField]
	private GameObject hint_team_panel1;

	[SerializeField]
	private GameObject hint_hero_info1;

	[SerializeField]
	private GameObject hint_hero_info2;

	[SerializeField]
	private GameObject hint_hero_info3;

	[SerializeField]
	private GameObject hint_equipment_store1;

	[SerializeField]
	private GameObject hint_equipment_store2;

	[SerializeField]
	private GameObject hint_quest_convince1;

	[SerializeField]
	private GameObject hint_new_tavern;

	[SerializeField]
	private GameObject hint_hitknife1;

	[SerializeField]
	private GameObject hint_hitknife2;

	[SerializeField]
	private GameObject basePoints;

	[SerializeField]
	private Vector3 tutorialbasePointsPos;

	private Vector3 defaultbasePointsPos;

	private const int EventFirstOpenHeroTeamTutorialStageNumber = -1;

	private const int EventFirstOpenHeroInfoTutorialStageNumber = -2;

	private const int EventFirstOpenEquipmentStoreTutorialStageNumber = -3;

	private const int EventFirstQuestConvinceTutorialStageNumber = -4;

	private const int EventFirstNewTavernTutorialStageNumber = -5;

	private const int EventHitKnifeTutorialStageNumber = -6;

	private readonly List<int> _subscribedEventTutorialStages = new List<int>();

	private GameSave _gameSave;

	private SignalBus _signalBus;

	private CustomerSpawner _customerSpawner;

	private CameraInput _cameraInput;

	private RoomsHolder _roomsHolder;

	private UIService _uiService;

	private AnalyticsService _analytics;

	private AudioWrapper _audioWrapper;

	private WorldInputService _worldInputService;

	private MetaGameHelper _metaGameHelper;

	private TraderService _traderService;

	private GameTimeService _gameTimeService;

	private SteamAchievments _steamAchievments;

	private int _claimedTasks;

	[Inject]
	public void Construct(GameSave gameSave, SignalBus signalBus, CustomerSpawner customerSpawner, CameraInput cameraInput, RoomsHolder roomsHolder, UIService uiService, AnalyticsService analytics, AudioWrapper audioWrapper, WorldInputService worldInputService, MetaGameHelper metaGameHelper, TraderService traderService, SteamAchievments steamAchievments, GameTimeService gameTimeService)
	{
		_gameSave = gameSave;
		_signalBus = signalBus;
		_customerSpawner = customerSpawner;
		_cameraInput = cameraInput;
		_roomsHolder = roomsHolder;
		_uiService = uiService;
		_steamAchievments = steamAchievments;
		_analytics = analytics;
		_audioWrapper = audioWrapper;
		_worldInputService = worldInputService;
		_metaGameHelper = metaGameHelper;
		_traderService = traderService;
		_gameTimeService = gameTimeService;
	}

	private IEnumerator Start()
	{
		defaultbasePointsPos = basePoints.transform.position;
		CheckNecessaryMechanics();
		yield return new WaitForSeconds(0.5f);
		PlayCurrentTutorialStage();
	}

	private void PlayCurrentTutorialStage()
	{
		_gameTimeService.ResetNavAgentMoveDeltaTimeFactor();
		CheckNecessaryMechanics();
		switch (_gameSave.Tutorial.TutorialStage)
		{
		case 0:
			TutorialStage1();
			break;
		case 1:
			TutorialStage2();
			break;
		case 2:
			TutorialStage3();
			break;
		case 3:
			TutorialStage4();
			break;
		case 4:
			TutorialStage5();
			break;
		case 5:
			TutorialStage6();
			break;
		case 6:
			TutorialStage7();
			break;
		}
		EventTutorialStageFirstOpenHeroTeam();
		EventTutorialStageFirstOpenHeroInfo();
		EventTutorialStageFirstOpenEquipmentStore();
		EventTutorialStageQuestConvince();
		EventTutorialStageNewTavern();
		EventTutorialStageHitKnife();
	}

	private void CheckNecessaryMechanics()
	{
		CheckDiningRoomPurchasing();
		CheckTavernTasksButton();
		CheckTavernShopButton();
		CheckBonusContainer();
		CheckPlayerCustomHeroesButton();
		CheckMetaQuestsButton();
		CheckEquipmentStoreButton();
		CheckShop();
		CheckRouletteButton();
		CheckDailyGoalsButton();
	}

	private void CheckDiningRoomPurchasing()
	{
		_roomsHolder.GetFirstOrDefaultRoom<DiningRoomObject>().SetBuyingBlocked(_gameSave.Tutorial.TutorialStage < 4, save: false);
	}

	private void CheckTavernTasksButton()
	{
		UnityEngine.Object.FindObjectOfType<TavernTasksButton>(includeInactive: true).gameObject.SetActive(_gameSave.Tutorial.TutorialStage >= 5);
	}

	private void CheckTavernShopButton()
	{
		UnityEngine.Object.FindObjectOfType<TavernShopButton>(includeInactive: true).gameObject.SetActive(_gameSave.Tutorial.TutorialStage >= 6);
	}

	private void CheckBonusContainer()
	{
		UnityEngine.Object.FindObjectOfType<BonusContainer>(includeInactive: true).gameObject.SetActive(_gameSave.Tutorial.TutorialStage >= 6);
	}

	private void CheckPlayerCustomHeroesButton()
	{
		UnityEngine.Object.FindObjectOfType<HeroTeamButton>(includeInactive: true).gameObject.SetActive(_gameSave.Tutorial.TutorialStage > 6);
	}

	private void CheckMetaQuestsButton()
	{
		UnityEngine.Object.FindObjectOfType<MetaQuestsButton>(includeInactive: true).gameObject.SetActive(_gameSave.Tutorial.TutorialStage > 6);
	}

	private void CheckEquipmentStoreButton()
	{
		UnityEngine.Object.FindObjectOfType<EquipmentStoreButton>(includeInactive: true).gameObject.SetActive(_gameSave.Tutorial.TutorialStage > 6);
	}

	private void CheckShop()
	{
		_uiService.GetPanel<ShopPanel>().ShowScrollsAndEquipment(_gameSave.Tutorial.TutorialStage > 6);
	}

	private void CheckRouletteButton()
	{
		UnityEngine.Object.FindObjectOfType<TavernRouletteButton>(includeInactive: true).gameObject.SetActive(_gameSave.Tutorial.TutorialStage > 6);
	}

	private void CheckDailyGoalsButton()
	{
		UnityEngine.Object.FindObjectOfType<TavernDailyGoalsButton>(includeInactive: true).gameObject.SetActive(_metaGameHelper.GetRating() >= 1200L);
	}

	private void TutorialStage1()
	{
		_uiService.LockEsc = true;
		_cameraInput.SetCanControl(value: false);
		_worldInputService.SetBlockInputObjects(value: true);
		StartCoroutine(TutorialStage1_Delay());
	}

	private IEnumerator TutorialStage1_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint1_1_welcome.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage1_OnTouchClick1);
	}

	private void TutorialStage1_OnTouchClick1()
	{
		_analytics.SendTutorialStep(1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage1_OnTouchClick1_Delay());
	}

	private IEnumerator TutorialStage1_OnTouchClick1_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint1_1_welcome.SetActive(value: false);
		hint1_2_welcome.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage1_OnTouchClick1);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage1_OnTouchClick2);
	}

	private void TutorialStage1_OnTouchClick2()
	{
		_analytics.SendTutorialStep(2);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage1_OnTouchClick2_Delay());
	}

	private IEnumerator TutorialStage1_OnTouchClick2_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint1_2_welcome.SetActive(value: false);
		hint1_3_welcome.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage1_OnTouchClick2);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage1_OnTouchClick3);
	}

	private void TutorialStage1_OnTouchClick3()
	{
		_analytics.SendTutorialStep(3);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint1_3_welcome.SetActive(value: false);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage1_OnTouchClick3);
		_gameSave.Tutorial.TutorialStage++;
		_uiService.LockEsc = false;
		PlayCurrentTutorialStage();
	}

	private void TutorialStage2()
	{
		_cameraInput.SetCanControl(value: false);
		TutorialStage2_SpawnMissingCustomers();
		StartCoroutine(TutorialStage2_WaitForCustomers());
	}

	private void TutorialStage2_SpawnMissingCustomers()
	{
		List<CustomerType> list = new List<CustomerType>();
		if (!_customerSpawner.IsThereBeCustomerCurrently(CustomerType.QuestGiver))
		{
			list.Add(CustomerType.QuestGiver);
		}
		if (!_customerSpawner.IsThereBeCustomerCurrently(CustomerType.Hero))
		{
			list.Add(CustomerType.Hero);
		}
		basePoints.transform.position = tutorialbasePointsPos;
		_customerSpawner.Spawn(list.ToArray());
	}

	private IEnumerator TutorialStage2_WaitForCustomers()
	{
		while (!_customerSpawner.IsThereBeCustomerCurrently(CustomerType.QuestGiver) || !_customerSpawner.IsThereBeCustomerCurrently(CustomerType.Hero))
		{
			yield return null;
		}
		basePoints.transform.position = defaultbasePointsPos;
		yield return new WaitForSecondsRealtime(1f);
		TutorialStage2_ShowHint();
	}

	private void TutorialStage2_ShowHint()
	{
		_uiService.LockEsc = true;
		_cameraInput.MoveToTarget(new Vector3(39f, 45.6f, 37.84f), 30f);
		_uiService.PopAllPanels();
		hint2_1_visitors.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage2_OnTouchClick1);
	}

	private void TutorialStage2_OnTouchClick1()
	{
		_analytics.SendTutorialStep(4);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage2_OnTouchClick1_Delay());
	}

	private IEnumerator TutorialStage2_OnTouchClick1_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint2_1_visitors.SetActive(value: false);
		hint2_2_visitors.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage2_OnTouchClick1);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage2_OnTouchClick2);
	}

	private void TutorialStage2_OnTouchClick2()
	{
		_analytics.SendTutorialStep(5);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint2_2_visitors.SetActive(value: false);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage2_OnTouchClick2);
		_gameSave.Tutorial.TutorialStage++;
		SaveTutorialState();
		_uiService.LockEsc = false;
		PlayCurrentTutorialStage();
	}

	private void TutorialStage3()
	{
		_uiService.LockEsc = true;
		TryRestoreTutorialState();
		BarRoomObject firstOrDefaultRoom = _roomsHolder.GetFirstOrDefaultRoom<BarRoomObject>();
		_cameraInput.MoveToTarget(firstOrDefaultRoom, 30f, showFocusArrow: false);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage3_OnTouchClick1);
		_uiService.PopAllPanels();
		hint3_1_upgrade_tavern.SetActive(value: true);
	}

	private void TutorialStage3_OnTouchClick1()
	{
		_worldInputService.SetBlockInputObjects(value: false);
		_analytics.SendTutorialStep(6);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		_uiService.PopAllPanels();
		hint3_1_upgrade_tavern.SetActive(value: false);
		hint3_1_action_open_bar_panel.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage3_OnTouchClick1);
		_signalBus.Subscribe<SignalOpenRoomPanel>(TutorialStage3_OnOpenRoomPanel);
	}

	private void TutorialStage3_OnOpenRoomPanel()
	{
		_analytics.SendTutorialStep(7);
		StartCoroutine(TutorialStage3_OnOpenRoomPanel_Delay());
	}

	private IEnumerator TutorialStage3_OnOpenRoomPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_cameraInput.SetCanControl(value: true);
		hint3_1_action_open_bar_panel.SetActive(value: false);
		hint3_2_add_table.SetActive(value: true);
		_signalBus.Unsubscribe<SignalOpenRoomPanel>(TutorialStage3_OnOpenRoomPanel);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage3_OnTouchClick2);
	}

	private void TutorialStage3_OnTouchClick2()
	{
		_analytics.SendTutorialStep(8);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage3_OnTouchClick2_Delay());
	}

	private IEnumerator TutorialStage3_OnTouchClick2_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint3_2_add_table.SetActive(value: false);
		hint3_2_action_add_table.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage3_OnTouchClick2);
		_signalBus.Subscribe<SignalRoomPlaceUpgrade>(TutorialStage3_OnRoomPlaceUpgrade);
	}

	private void TutorialStage3_OnRoomPlaceUpgrade()
	{
		_analytics.SendTutorialStep(9);
		StartCoroutine(TutorialStage3_OnRoomPlaceUpgrade_Delay());
	}

	private IEnumerator TutorialStage3_OnRoomPlaceUpgrade_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint3_2_action_add_table.SetActive(value: false);
		hint3_3_increase_queue.SetActive(value: true);
		_signalBus.Unsubscribe<SignalRoomPlaceUpgrade>(TutorialStage3_OnRoomPlaceUpgrade);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage3_OnTouchClick3);
	}

	private void TutorialStage3_OnTouchClick3()
	{
		_analytics.SendTutorialStep(10);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage3_OnTouchClick3_Delay());
	}

	private IEnumerator TutorialStage3_OnTouchClick3_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint3_3_increase_queue.SetActive(value: false);
		hint3_3_action_increase_queue.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage3_OnTouchClick3);
		_signalBus.Subscribe<SignalRoomQueuePlaceUpgrade>(TutorialStage3_OnRoomQueuePlaceUpgrade);
	}

	private void TutorialStage3_OnRoomQueuePlaceUpgrade()
	{
		_analytics.SendTutorialStep(11);
		StartCoroutine(TutorialStage3_OnRoomQueuePlaceUpgrade_Delay());
	}

	private IEnumerator TutorialStage3_OnRoomQueuePlaceUpgrade_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint3_3_action_increase_queue.SetActive(value: false);
		hint3_4_upgrade_drink.SetActive(value: true);
		_signalBus.Unsubscribe<SignalRoomQueuePlaceUpgrade>(TutorialStage3_OnRoomQueuePlaceUpgrade);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage3_OnTouchClick4);
	}

	private void TutorialStage3_OnTouchClick4()
	{
		_analytics.SendTutorialStep(12);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage3_OnTouchClick4_Delay());
	}

	private IEnumerator TutorialStage3_OnTouchClick4_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint3_4_upgrade_drink.SetActive(value: false);
		hint3_4_action_upgrade_drink.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage3_OnTouchClick4);
		_signalBus.Subscribe<SignalRoomItemUpgrade>(TutorialStage3_OnRoomItemUpgrade);
	}

	private void TutorialStage3_OnRoomItemUpgrade()
	{
		_analytics.SendTutorialStep(13);
		StartCoroutine(TutorialStage3_OnRoomItemUpgrade_Delay());
	}

	private IEnumerator TutorialStage3_OnRoomItemUpgrade_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint3_4_action_upgrade_drink.SetActive(value: false);
		hint3_4_action_close_bar_panel.SetActive(value: true);
		_signalBus.Subscribe<SignalCloseRoomPanel>(TutorialStage3_OnCloseRoomPanel);
		_signalBus.Unsubscribe<SignalRoomItemUpgrade>(TutorialStage3_OnRoomItemUpgrade);
	}

	private void TutorialStage3_OnCloseRoomPanel()
	{
		_analytics.SendTutorialStep(14);
		hint3_4_action_close_bar_panel.SetActive(value: false);
		_signalBus.Unsubscribe<SignalCloseRoomPanel>(TutorialStage3_OnCloseRoomPanel);
		StartCoroutine(TutorialStage3_DelayFinishStage());
	}

	private IEnumerator TutorialStage3_DelayFinishStage()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint3_5_rating.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage3_OnTouchClick5);
	}

	private void TutorialStage3_OnTouchClick5()
	{
		_analytics.SendTutorialStep(15);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint3_5_rating.SetActive(value: false);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage3_OnTouchClick5);
		_gameSave.Tutorial.TutorialStage++;
		SaveTutorialState();
		_uiService.LockEsc = false;
		PlayCurrentTutorialStage();
	}

	private void TutorialStage4()
	{
		TryRestoreTutorialState();
		_gameTimeService.SetNavAgentMoveDeltaTimeFactor(5f);
		_signalBus.Subscribe<SignalQuestReadyToDecision>(TutorialStage4_OnQuestReadyToDecision);
	}

	private void TutorialStage4_OnQuestReadyToDecision(SignalQuestReadyToDecision signal)
	{
		_uiService.LockEsc = true;
		_gameTimeService.ResetNavAgentMoveDeltaTimeFactor();
		_uiService.PopAllPanels();
		hint4_1_quest_room.SetActive(value: true);
		TableObject tableObject = _roomsHolder.GetFirstOrDefaultRoom<QuestRoomObject>().GetTableObject(0);
		_cameraInput.MoveToTarget(tableObject, 30f, showFocusArrow: false);
		_cameraInput.SetCanControl(value: false);
		_signalBus.Unsubscribe<SignalQuestReadyToDecision>(TutorialStage4_OnQuestReadyToDecision);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage4_OnTouchClick1);
	}

	private void TutorialStage4_OnTouchClick1()
	{
		_analytics.SendTutorialStep(16);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage4_OnTouchClick1_Delay());
	}

	private IEnumerator TutorialStage4_OnTouchClick1_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint4_1_quest_room.SetActive(value: false);
		hint4_1_action_open_quest_panel.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage4_OnTouchClick1);
		_signalBus.Subscribe<SignalOpenQuestGiverPanel>(TutorialStage4_OnOpenQuestGiverPanel);
	}

	private void TutorialStage4_OnOpenQuestGiverPanel()
	{
		_analytics.SendTutorialStep(17);
		StartCoroutine(TutorialStage4_OnOpenQuestGiverPanel_Delay());
	}

	private IEnumerator TutorialStage4_OnOpenQuestGiverPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_cameraInput.SetCanControl(value: true);
		hint4_1_action_open_quest_panel.SetActive(value: false);
		hint4_2_increase_quest_cost.SetActive(value: true);
		_signalBus.Unsubscribe<SignalOpenQuestGiverPanel>(TutorialStage4_OnOpenQuestGiverPanel);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage4_OnTouchClick2);
	}

	private void TutorialStage4_OnTouchClick2()
	{
		_analytics.SendTutorialStep(18);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage4_OnTouchClick2_Delay());
	}

	private IEnumerator TutorialStage4_OnTouchClick2_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint4_2_increase_quest_cost.SetActive(value: false);
		hint4_2_action_increase_cost.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage4_OnTouchClick2);
		_signalBus.Subscribe<SignalQuestIncreaseCost>(TutorialStage4_OnQuestIncreaseCost);
	}

	private void TutorialStage4_OnQuestIncreaseCost()
	{
		_analytics.SendTutorialStep(19);
		StartCoroutine(TutorialStage4_OnQuestIncreaseCost_Delay());
	}

	private IEnumerator TutorialStage4_OnQuestIncreaseCost_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint4_2_action_increase_cost.SetActive(value: false);
		hint4_3_take_quest.SetActive(value: true);
		_signalBus.Unsubscribe<SignalQuestIncreaseCost>(TutorialStage4_OnQuestIncreaseCost);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage4_OnTouchClick3);
	}

	private void TutorialStage4_OnTouchClick3()
	{
		_analytics.SendTutorialStep(20);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage4_OnTouchClick3_Delay());
	}

	private IEnumerator TutorialStage4_OnTouchClick3_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint4_3_take_quest.SetActive(value: false);
		hint4_3_action_take_quest.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage4_OnTouchClick3);
		_signalBus.Subscribe<SignalQuestAccept>(TutorialStage4_OnSignalQuestAccept);
	}

	private void TutorialStage4_OnSignalQuestAccept()
	{
		_analytics.SendTutorialStep(21);
		hint4_3_action_take_quest.SetActive(value: false);
		_signalBus.Unsubscribe<SignalQuestAccept>(TutorialStage4_OnSignalQuestAccept);
		_gameSave.Tutorial.TutorialStage++;
		DeleteTutorialState();
		_uiService.LockEsc = false;
		PlayCurrentTutorialStage();
	}

	private void TutorialStage5()
	{
		StartCoroutine(TutorialStage5_Delay());
	}

	private IEnumerator TutorialStage5_Delay()
	{
		yield return new WaitForSeconds(1f);
		_uiService.LockEsc = true;
		_uiService.PopAllPanels();
		hint5_1_buy_dinning_room.SetActive(value: true);
		DiningRoomObject firstOrDefaultRoom = _roomsHolder.GetFirstOrDefaultRoom<DiningRoomObject>();
		_cameraInput.MoveToTarget(firstOrDefaultRoom, 30f, showFocusArrow: false);
		_cameraInput.SetCanControl(value: false);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage5_OnTouchClick1);
	}

	private void TutorialStage5_OnTouchClick1()
	{
		_analytics.SendTutorialStep(22);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage5_OnTouchClick1_Delay());
	}

	private IEnumerator TutorialStage5_OnTouchClick1_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint5_1_buy_dinning_room.SetActive(value: false);
		hint5_1_action_buy_dinning_room.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage5_OnTouchClick1);
		_signalBus.Subscribe<SignalRoomBought>(TutorialStage5_OnRoomBought);
	}

	private void TutorialStage5_OnRoomBought()
	{
		_analytics.SendTutorialStep(23);
		_cameraInput.SetCanControl(value: true);
		hint5_1_action_buy_dinning_room.SetActive(value: false);
		_signalBus.Unsubscribe<SignalRoomBought>(TutorialStage5_OnRoomBought);
		_gameSave.Tutorial.TutorialStage++;
		SaveTutorialState();
		_uiService.LockEsc = false;
		PlayCurrentTutorialStage();
	}

	private void TutorialStage6()
	{
		TryRestoreTutorialState();
		StartCoroutine(TutorialStage6_Delay());
	}

	private IEnumerator TutorialStage6_Delay()
	{
		yield return new WaitForSeconds(0.5f);
		_uiService.LockEsc = true;
		_uiService.PopAllPanels();
		hint6_1_open_task_panel.SetActive(value: true);
		_cameraInput.SetCanControl(value: false);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage6_OnTouchClick1);
	}

	private void TutorialStage6_OnTouchClick1()
	{
		_analytics.SendTutorialStep(24);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage6_OnTouchClick1_Delay());
	}

	private IEnumerator TutorialStage6_OnTouchClick1_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint6_1_open_task_panel.SetActive(value: false);
		hint6_1_action_open_task_panel.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage6_OnTouchClick1);
		_signalBus.Subscribe<SignalOpenTasksPanel>(TutorialStage6_OnOpenTasksPanel);
	}

	private void TutorialStage6_OnOpenTasksPanel()
	{
		_analytics.SendTutorialStep(25);
		StartCoroutine(TutorialStage6_OnOpenTasksPanel_Delay());
	}

	private IEnumerator TutorialStage6_OnOpenTasksPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_cameraInput.SetCanControl(value: true);
		hint6_1_action_open_task_panel.SetActive(value: false);
		hint6_2_take_reward.SetActive(value: true);
		_signalBus.Unsubscribe<SignalOpenTasksPanel>(TutorialStage6_OnOpenTasksPanel);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage6_OnTouchClick3);
	}

	private void TutorialStage6_OnTouchClick3()
	{
		_analytics.SendTutorialStep(26);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage6_OnTouchClick3_Delay());
	}

	private IEnumerator TutorialStage6_OnTouchClick3_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint6_2_take_reward.SetActive(value: false);
		hint6_2_action_take_reward.SetActive(value: true);
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage6_OnTouchClick3);
		_signalBus.Subscribe<SignalTavernTaskClaimed>(TutorialStage6_OnTavernTaskClaimed);
	}

	private void TutorialStage6_OnTavernTaskClaimed()
	{
		_claimedTasks++;
		if (_claimedTasks >= 4)
		{
			_analytics.SendTutorialStep(27);
			hint6_2_action_take_reward.SetActive(value: false);
			_signalBus.Unsubscribe<SignalTavernTaskClaimed>(TutorialStage6_OnTavernTaskClaimed);
			StartCoroutine(TutorialStage6_OnTavernTaskClaimed_Delay());
		}
	}

	private IEnumerator TutorialStage6_OnTavernTaskClaimed_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_uiService.PopAllPanels();
		hint6_3_end.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage6_OnTouchClick4);
	}

	private void TutorialStage6_OnTouchClick4()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage6_OnTouchClick4);
		_analytics.SendTutorialStep(28);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage6_OnTouchClick4_Delay());
	}

	private IEnumerator TutorialStage6_OnTouchClick4_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		hint6_3_end.SetActive(value: false);
		_steamAchievments.UpdateAchievment("award_hints", 1);
		_gameSave.Tutorial.TutorialStage++;
		DeleteTutorialState();
		_uiService.LockEsc = false;
		PlayCurrentTutorialStage();
	}

	private void TutorialStage7()
	{
		if (!_roomsHolder.GetFirstOrDefaultRoom<BedRoomObject>().IsRoomBlocked)
		{
			TutorialStage7_Start();
		}
		else
		{
			_signalBus.Subscribe<SignalRoomBought>(TutorialStage7_CheckRatingToStart);
		}
	}

	private void TutorialStage7_CheckRatingToStart()
	{
		if (!_roomsHolder.GetFirstOrDefaultRoom<BedRoomObject>().IsRoomBlocked)
		{
			_signalBus.Unsubscribe<SignalRoomBought>(TutorialStage7_CheckRatingToStart);
			TutorialStage7_Start();
		}
	}

	private async void TutorialStage7_Start()
	{
		_uiService.LockEsc = true;
		if (!_gameSave.Tutorial.StartedTutorialStages.Contains(7))
		{
			_gameSave.Tutorial.StartedTutorialStages.Add(7);
			_gameSave.Tutorial.StartedTutorialStages = _gameSave.Tutorial.StartedTutorialStages;
			SaveTutorialState();
		}
		else
		{
			TryRestoreTutorialState();
			_uiService.GetPanel<TopPanel>().UpdateAll();
		}
		await UniTask.Delay(TimeSpan.FromMilliseconds(500.0));
		CheckNecessaryMechanics();
		_metaGameHelper.AddCoins(3000);
		UnityEngine.Object.FindObjectOfType<MetaQuestsButton>(includeInactive: true).gameObject.SetActive(value: true);
		_uiService.PopAllPanels();
		hint7_1_meta_quest_hello.SetActive(value: true);
		StartCoroutine(TutorialStage7_Delay());
	}

	private IEnumerator TutorialStage7_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick1);
	}

	private void TutorialStage7_OnTouchClick1()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick1);
		_analytics.SendTutorialStep(29);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay1());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay1()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_1_meta_quest_hello.SetActive(value: false);
		hint7_2_metq_quest_hello.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick2);
	}

	private void TutorialStage7_OnTouchClick2()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick2);
		_analytics.SendTutorialStep(30);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay2());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay2()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_2_metq_quest_hello.SetActive(value: false);
		hint7_2_action_open_quests_panel.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenMetaQuestsPanel>(TutorialStage7_OnOpenMetaQuestsPanel);
	}

	private void TutorialStage7_OnOpenMetaQuestsPanel()
	{
		_signalBus.Unsubscribe<SignalOpenMetaQuestsPanel>(TutorialStage7_OnOpenMetaQuestsPanel);
		_analytics.SendTutorialStep(31);
		hint7_2_action_open_quests_panel.SetActive(value: false);
		hint7_3_add_character.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenMetaQuestsPanel_Delay());
	}

	private IEnumerator TutorialStage7_OnOpenMetaQuestsPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick3);
	}

	private void TutorialStage7_OnTouchClick3()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick3);
		_analytics.SendTutorialStep(32);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay3());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay3()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_3_add_character.SetActive(value: false);
		hint7_3_action_add_character.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenHeroTeamPanel>(TutorialStage7_OnOpenHeroTeamPanel);
	}

	private void TutorialStage7_OnOpenHeroTeamPanel()
	{
		_signalBus.Unsubscribe<SignalOpenHeroTeamPanel>(TutorialStage7_OnOpenHeroTeamPanel);
		_analytics.SendTutorialStep(33);
		hint7_3_action_add_character.SetActive(value: false);
		hint7_4_character_shop.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenHeroTeamPanel_Delay());
	}

	private IEnumerator TutorialStage7_OnOpenHeroTeamPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick4);
	}

	private void TutorialStage7_OnTouchClick4()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick4);
		_analytics.SendTutorialStep(34);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay4());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay4()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_4_character_shop.SetActive(value: false);
		hint7_4_action_open_character_shop.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenHeroShopPanel>(TutorialStage7_OnOpenHeroShopPanel);
	}

	private void TutorialStage7_OnOpenHeroShopPanel()
	{
		_signalBus.Unsubscribe<SignalOpenHeroShopPanel>(TutorialStage7_OnOpenHeroShopPanel);
		_analytics.SendTutorialStep(35);
		hint7_4_action_open_character_shop.SetActive(value: false);
		hint7_5_buy_character.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenHeroShopPanel_Delay());
	}

	private IEnumerator TutorialStage7_OnOpenHeroShopPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick5);
	}

	private void TutorialStage7_OnTouchClick5()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick5);
		_analytics.SendTutorialStep(36);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay5());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay5()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_5_buy_character.SetActive(value: false);
		hint7_5_action_buy_character.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenHeroInfoPanelShop>(TutorialStage7_OnSignalOpenHeroInfoPanelShop);
	}

	private void TutorialStage7_OnSignalOpenHeroInfoPanelShop()
	{
		_signalBus.Unsubscribe<SignalOpenHeroInfoPanelShop>(TutorialStage7_OnSignalOpenHeroInfoPanelShop);
		_analytics.SendTutorialStep(37);
		hint7_5_action_buy_character.SetActive(value: false);
		hint7_6_buy_character2.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnSignalOpenHeroInfoPanelShop_Delay());
	}

	private IEnumerator TutorialStage7_OnSignalOpenHeroInfoPanelShop_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick6);
	}

	private void TutorialStage7_OnTouchClick6()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick6);
		_analytics.SendTutorialStep(38);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay6());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay6()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_6_buy_character2.SetActive(value: false);
		hint7_6_action_buy_character2.SetActive(value: true);
		_signalBus.Subscribe<SignalCustomHeroHired>(TutorialStage7_OnCustomHeroHired);
	}

	private void TutorialStage7_OnCustomHeroHired()
	{
		_signalBus.Unsubscribe<SignalCustomHeroHired>(TutorialStage7_OnCustomHeroHired);
		_analytics.SendTutorialStep(39);
		hint7_6_action_buy_character2.SetActive(value: false);
		hint7_7_upgrade_character.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnCustomHeroHired_Delay());
	}

	private IEnumerator TutorialStage7_OnCustomHeroHired_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick7);
	}

	private void TutorialStage7_OnTouchClick7()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick7);
		_analytics.SendTutorialStep(40);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay7());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay7()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_7_upgrade_character.SetActive(value: false);
		hint7_8_character_level.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick7_1);
	}

	private void TutorialStage7_OnTouchClick7_1()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick7_1);
		_analytics.SendTutorialStep(41);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay7_1());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay7_1()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_8_character_level.SetActive(value: false);
		hint7_8_action_open_level_panel.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenHeroLevelPanel>(TutorialStage7_OnOpenHeroLevelPanel);
	}

	private void TutorialStage7_OnOpenHeroLevelPanel()
	{
		_signalBus.Unsubscribe<SignalOpenHeroLevelPanel>(TutorialStage7_OnOpenHeroLevelPanel);
		_analytics.SendTutorialStep(42);
		hint7_8_action_open_level_panel.SetActive(value: false);
		hint7_8_action_upgrade_level.SetActive(value: true);
		_signalBus.Subscribe<SignalHeroUpgraded>(TutorialStage7_OnSignalHeroUpgraded);
	}

	private void TutorialStage7_OnSignalHeroUpgraded()
	{
		_signalBus.Unsubscribe<SignalHeroUpgraded>(TutorialStage7_OnSignalHeroUpgraded);
		_analytics.SendTutorialStep(43);
		hint7_8_action_upgrade_level.SetActive(value: false);
		hint7_9_character_skill.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnSignalHeroUpgraded_Delay());
	}

	private IEnumerator TutorialStage7_OnSignalHeroUpgraded_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick8);
	}

	private void TutorialStage7_OnTouchClick8()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick8);
		_analytics.SendTutorialStep(44);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay8());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay8()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_9_character_skill.SetActive(value: false);
		hint7_9_action_open_skill_panel.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenSkillInfoPanel>(TutorialStage7_OnSignalOpenSkillInfoPanel);
	}

	private void TutorialStage7_OnSignalOpenSkillInfoPanel()
	{
		_signalBus.Unsubscribe<SignalOpenSkillInfoPanel>(TutorialStage7_OnSignalOpenSkillInfoPanel);
		_analytics.SendTutorialStep(45);
		hint7_9_action_open_skill_panel.SetActive(value: false);
		hint7_9_action_upgrade_skill.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnSignalOpenSkillInfoPanel_Delay());
	}

	private IEnumerator TutorialStage7_OnSignalOpenSkillInfoPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalHeroAbilityBought>(TutorialStage7_OnHeroAbilityBought);
	}

	private void TutorialStage7_OnHeroAbilityBought()
	{
		_signalBus.Unsubscribe<SignalHeroAbilityBought>(TutorialStage7_OnHeroAbilityBought);
		_analytics.SendTutorialStep(46);
		hint7_9_action_upgrade_skill.SetActive(value: false);
		hint7_10_give_equipment.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnHeroAbilityBought_Delay());
	}

	private IEnumerator TutorialStage7_OnHeroAbilityBought_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick9);
	}

	private void TutorialStage7_OnTouchClick9()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick9);
		_analytics.SendTutorialStep(47);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay9());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay9()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_10_give_equipment.SetActive(value: false);
		hint7_10_action_open_equipment.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenEquipmentInfoPanel>(TutorialStage7_OnOpenEquipmentInfoPanel);
	}

	private void TutorialStage7_OnOpenEquipmentInfoPanel()
	{
		_signalBus.Unsubscribe<SignalOpenEquipmentInfoPanel>(TutorialStage7_OnOpenEquipmentInfoPanel);
		_analytics.SendTutorialStep(48);
		hint7_10_action_open_equipment.SetActive(value: false);
		hint7_10_action_change_equipment.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenEquipmentInfoPanel_Delay());
	}

	private IEnumerator TutorialStage7_OnOpenEquipmentInfoPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalOpenChangeEquipmentStorePanel>(TutorialStage7_OnOpenChangeEquipmentStorePanel);
	}

	private void TutorialStage7_OnOpenChangeEquipmentStorePanel()
	{
		_signalBus.Unsubscribe<SignalOpenChangeEquipmentStorePanel>(TutorialStage7_OnOpenChangeEquipmentStorePanel);
		_analytics.SendTutorialStep(49);
		hint7_10_action_change_equipment.SetActive(value: false);
		hint7_11_no_good_equipment.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenChangeEquipmentStorePanel_Delay());
	}

	private IEnumerator TutorialStage7_OnOpenChangeEquipmentStorePanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick10);
	}

	private void TutorialStage7_OnTouchClick10()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick10);
		_analytics.SendTutorialStep(50);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay10());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay10()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_11_no_good_equipment.SetActive(value: false);
		hint7_11_action_open_trader.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenTraderPanel>(TutorialStage7_OnOpenTraderPanel);
	}

	private void TutorialStage7_OnOpenTraderPanel()
	{
		_signalBus.Unsubscribe<SignalOpenTraderPanel>(TutorialStage7_OnOpenTraderPanel);
		_analytics.SendTutorialStep(51);
		hint7_11_action_open_trader.SetActive(value: false);
		hint7_12_trader_hint.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenTraderPanel_Delay());
	}

	private IEnumerator TutorialStage7_OnOpenTraderPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick11);
	}

	private void TutorialStage7_OnTouchClick11()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick11);
		_analytics.SendTutorialStep(52);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay11());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay11()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_12_trader_hint.SetActive(value: false);
		hint7_12_action_trade.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenTraderExchangePanel>(TutorialStage7_OnOpenTraderExchangePanel);
	}

	private void TutorialStage7_OnOpenTraderExchangePanel()
	{
		_signalBus.Unsubscribe<SignalOpenTraderExchangePanel>(TutorialStage7_OnOpenTraderExchangePanel);
		_analytics.SendTutorialStep(53);
		hint7_12_action_trade.SetActive(value: false);
		hint7_12_action_trade_confirm.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenTraderExchangePanel_Delay());
	}

	private IEnumerator TutorialStage7_OnOpenTraderExchangePanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalCloseTraderExchangePanel>(TutorialStage7_OnCloseTraderExchangePanel);
	}

	private void TutorialStage7_OnCloseTraderExchangePanel()
	{
		_signalBus.Unsubscribe<SignalCloseTraderExchangePanel>(TutorialStage7_OnCloseTraderExchangePanel);
		_analytics.SendTutorialStep(54);
		hint7_12_action_trade_confirm.SetActive(value: false);
		StartCoroutine(TutorialStage7_OnCloseTraderExchangePanel_Delay());
	}

	private IEnumerator TutorialStage7_OnCloseTraderExchangePanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalOpenEquipmentInfoPanel>(TutorialStage7_OnOpenEquipmentInfoPanel2);
	}

	private void TutorialStage7_OnOpenEquipmentInfoPanel2()
	{
		_signalBus.Unsubscribe<SignalOpenEquipmentInfoPanel>(TutorialStage7_OnOpenEquipmentInfoPanel2);
		hint7_12_action_get_item.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenEquipmentInfoPanel_Delay2());
	}

	private IEnumerator TutorialStage7_OnOpenEquipmentInfoPanel_Delay2()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalCloseEquipmentInfoPanel>(TutorialStage7_OnCloseEquipmentInfoPanel);
	}

	private void TutorialStage7_OnCloseEquipmentInfoPanel()
	{
		_signalBus.Unsubscribe<SignalCloseEquipmentInfoPanel>(TutorialStage7_OnCloseEquipmentInfoPanel);
		_analytics.SendTutorialStep(55);
		hint7_12_action_get_item.SetActive(value: false);
		hint7_12_action_close_trader.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnCloseEquipmentInfoPanel_Delay());
	}

	private IEnumerator TutorialStage7_OnCloseEquipmentInfoPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalCloseTraderPanel>(TutorialStage7_OnCloseTraderPanel);
	}

	private void TutorialStage7_OnCloseTraderPanel()
	{
		_traderService.RefreshCountFreeTrades();
		_signalBus.Unsubscribe<SignalCloseTraderPanel>(TutorialStage7_OnCloseTraderPanel);
		_analytics.SendTutorialStep(56);
		hint7_12_action_close_trader.SetActive(value: false);
		hint7_13_give_equipment.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnCloseTraderPanel_Delay());
	}

	private IEnumerator TutorialStage7_OnCloseTraderPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick12);
	}

	private void TutorialStage7_OnTouchClick12()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick12);
		_analytics.SendTutorialStep(57);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay12());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay12()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_13_give_equipment.SetActive(value: false);
		hint7_13_action_give_equipment.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenEquipmentInfoPanel>(TutorialStage7_OnOpenEquipmentInfoPanel3);
	}

	private void TutorialStage7_OnOpenEquipmentInfoPanel3()
	{
		_signalBus.Unsubscribe<SignalOpenEquipmentInfoPanel>(TutorialStage7_OnOpenEquipmentInfoPanel3);
		_analytics.SendTutorialStep(58);
		hint7_13_action_give_equipment.SetActive(value: false);
		hint7_13_action_change_equipment.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnOpenEquipmentInfoPanel_Delay3());
	}

	private IEnumerator TutorialStage7_OnOpenEquipmentInfoPanel_Delay3()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalHeroEquipmentChanged>(TutorialStage7_OnHeroEquipmentChanged);
	}

	private void TutorialStage7_OnHeroEquipmentChanged()
	{
		_signalBus.Unsubscribe<SignalHeroEquipmentChanged>(TutorialStage7_OnHeroEquipmentChanged);
		_analytics.SendTutorialStep(59);
		hint7_13_action_change_equipment.SetActive(value: false);
		hint7_14_hero_ready.SetActive(value: true);
		StartCoroutine(TutorialStage7_OnHeroEquipmentChanged_Delay());
	}

	private IEnumerator TutorialStage7_OnHeroEquipmentChanged_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_OnTouchClick13);
	}

	private void TutorialStage7_OnTouchClick13()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_OnTouchClick13);
		_analytics.SendTutorialStep(60);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_OnTouchClick_Delay13());
	}

	private IEnumerator TutorialStage7_OnTouchClick_Delay13()
	{
		yield return new WaitForSeconds(0.1f);
		hint7_14_hero_ready.SetActive(value: false);
		hint7_14_action_take_quest.SetActive(value: true);
		_signalBus.Subscribe<SignalMetaQuestsInProgressChanged>(TutorialStage7_OnMetaQuestsInProgressChanged);
	}

	private void TutorialStage7_OnMetaQuestsInProgressChanged()
	{
		_signalBus.Unsubscribe<SignalMetaQuestsInProgressChanged>(TutorialStage7_OnMetaQuestsInProgressChanged);
		_analytics.SendTutorialStep(61);
		hint7_14_action_take_quest.SetActive(value: false);
		StartCoroutine(TutorialStage7_OnMetaQuestsInProgressChanged_Delay());
	}

	private IEnumerator TutorialStage7_OnMetaQuestsInProgressChanged_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		TutorialStage7_1();
	}

	private void TutorialStage7_1()
	{
		hint8_1_speed_up_quest.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick1);
	}

	private void TutorialStage7_1_OnTouchClick1()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_1_OnTouchClick_Delay1());
	}

	private IEnumerator TutorialStage7_1_OnTouchClick_Delay1()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendTutorialStep(62);
		hint8_1_speed_up_quest.SetActive(value: false);
		hint8_1_action_speed_up_quest.SetActive(value: true);
		_signalBus.Subscribe<SignalMetaQuestForcedToComplete>(TutorialStage7_1_OnMetaQuestForcedToComplete);
	}

	private void TutorialStage7_1_OnMetaQuestForcedToComplete()
	{
		_signalBus.Unsubscribe<SignalMetaQuestForcedToComplete>(TutorialStage7_1_OnMetaQuestForcedToComplete);
		StartCoroutine(TutorialStage7_1_OnMetaQuestForcedToComplete_Delay());
	}

	private IEnumerator TutorialStage7_1_OnMetaQuestForcedToComplete_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendTutorialStep(63);
		hint8_1_action_speed_up_quest.SetActive(value: false);
		hint8_2_quest_result.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick2);
	}

	private void TutorialStage7_1_OnTouchClick2()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick2);
		_analytics.SendTutorialStep(64);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_1_OnTouchClick_Delay2());
	}

	private IEnumerator TutorialStage7_1_OnTouchClick_Delay2()
	{
		yield return new WaitForSeconds(0.1f);
		hint8_2_quest_result.SetActive(value: false);
		hint8_2_action_quest_result.SetActive(value: true);
		_signalBus.Subscribe<SignalOpenMetaQuestRewardPanel>(TutorialStage7_1_OnOpenMetaQuestRewardPanel);
	}

	private void TutorialStage7_1_OnOpenMetaQuestRewardPanel()
	{
		_signalBus.Unsubscribe<SignalOpenMetaQuestRewardPanel>(TutorialStage7_1_OnOpenMetaQuestRewardPanel);
		_analytics.SendTutorialStep(65);
		hint8_2_action_quest_result.SetActive(value: false);
		hint8_3_quest_take_result.SetActive(value: true);
		StartCoroutine(TutorialStage7_1_OnOpenMetaQuestRewardPanel_Delay());
	}

	private IEnumerator TutorialStage7_1_OnOpenMetaQuestRewardPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick3);
	}

	private void TutorialStage7_1_OnTouchClick3()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick3);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_1_OnTouchClick_Delay3());
	}

	private IEnumerator TutorialStage7_1_OnTouchClick_Delay3()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendTutorialStep(66);
		hint8_3_quest_take_result.SetActive(value: false);
		hint8_3_action_quest_take_result.SetActive(value: true);
		_signalBus.Subscribe<SignalMetaQuestClaimed>(TutorialStage7_1_OnMetaQuestClaimed);
	}

	private void TutorialStage7_1_OnMetaQuestClaimed()
	{
		_signalBus.Unsubscribe<SignalMetaQuestClaimed>(TutorialStage7_1_OnMetaQuestClaimed);
		StartCoroutine(TutorialStage7_1_OnCloseMetaQuestRewardPanel_Delay());
	}

	private IEnumerator TutorialStage7_1_OnCloseMetaQuestRewardPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendTutorialStep(67);
		hint8_3_action_quest_take_result.SetActive(value: false);
		hint8_4_congrats.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick4);
	}

	private void TutorialStage7_1_OnTouchClick4()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick4);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_1_OnTouchClick_Delay4());
	}

	private IEnumerator TutorialStage7_1_OnTouchClick_Delay4()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendTutorialStep(68);
		hint8_4_congrats.SetActive(value: false);
		hint8_4_action_close_quests_panel.SetActive(value: true);
		_signalBus.Subscribe<SignalCloseMetaQuestsPanel>(TutorialStage7_1_OnCloseMetaQuestsPanel);
	}

	private void TutorialStage7_1_OnCloseMetaQuestsPanel()
	{
		_signalBus.Unsubscribe<SignalCloseMetaQuestsPanel>(TutorialStage7_1_OnCloseMetaQuestsPanel);
		_analytics.SendTutorialStep(69);
		hint8_4_action_close_quests_panel.SetActive(value: false);
		hint8_5_team.SetActive(value: true);
		HeroTeamButton heroTeamButton = UnityEngine.Object.FindObjectOfType<HeroTeamButton>(includeInactive: true);
		EquipmentStoreButton equipmentStoreButton = UnityEngine.Object.FindObjectOfType<EquipmentStoreButton>(includeInactive: true);
		heroTeamButton.gameObject.SetActive(value: true);
		equipmentStoreButton.gameObject.SetActive(value: true);
		StartCoroutine(TutorialStage7_1_OnCloseMetaQuestsPanel_Delay());
	}

	private IEnumerator TutorialStage7_1_OnCloseMetaQuestsPanel_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick5);
	}

	private void TutorialStage7_1_OnTouchClick5()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick5);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_1_OnTouchClick_Delay5());
	}

	private IEnumerator TutorialStage7_1_OnTouchClick_Delay5()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendTutorialStep(70);
		hint8_5_team.SetActive(value: false);
		hint8_6_store.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick6);
	}

	private void TutorialStage7_1_OnTouchClick6()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(TutorialStage7_1_OnTouchClick6);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		StartCoroutine(TutorialStage7_1_OnTouchClick_Delay6());
	}

	private IEnumerator TutorialStage7_1_OnTouchClick_Delay6()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendTutorialStep(71);
		_analytics.SendTutorialFinishEvent();
		hint8_6_store.SetActive(value: false);
		_steamAchievments.UpdateAchievment("award_hints", 2);
		_gameSave.Tutorial.TutorialStage++;
		DeleteTutorialState();
		_uiService.LockEsc = false;
		PlayCurrentTutorialStage();
	}

	private void EventTutorialStageFirstOpenHeroTeam()
	{
		if (_gameSave.Tutorial.TutorialStage >= 7 && !_gameSave.Tutorial.StartedTutorialStages.Contains(-1) && !_subscribedEventTutorialStages.Contains(-1))
		{
			_subscribedEventTutorialStages.Add(-1);
			_signalBus.Subscribe<SignalOpenHeroTeamPanel>(EventTutorialStageFirstOpenHeroTeam_OnOpenHeroTeamPanel);
		}
	}

	private void EventTutorialStageFirstOpenHeroTeam_OnOpenHeroTeamPanel()
	{
		_gameSave.Tutorial.StartedTutorialStages.Add(-1);
		_gameSave.Tutorial.StartedTutorialStages = _gameSave.Tutorial.StartedTutorialStages;
		_signalBus.Unsubscribe<SignalOpenHeroTeamPanel>(EventTutorialStageFirstOpenHeroTeam_OnOpenHeroTeamPanel);
		StartCoroutine(EventTutorialStageFirstOpenHeroTeam_OnOpenHeroTeamPanel_Delay());
	}

	private IEnumerator EventTutorialStageFirstOpenHeroTeam_OnOpenHeroTeamPanel_Delay()
	{
		_uiService.LockEsc = true;
		yield return new WaitForSeconds(0.1f);
		hint_team_panel1.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageFirstOpenHeroTeam_OnTouchClick);
		_analytics.SendSoftTutorialStep("guild_headquarter", "start", 0);
	}

	private void EventTutorialStageFirstOpenHeroTeam_OnTouchClick()
	{
		_analytics.SendSoftTutorialStep("guild_headquarter", "mercenary_info", 1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_team_panel1.SetActive(value: false);
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageFirstOpenHeroTeam_OnTouchClick);
		_uiService.LockEsc = false;
	}

	private void EventTutorialStageFirstOpenHeroInfo()
	{
		if (_gameSave.Tutorial.TutorialStage >= 7 && !_gameSave.Tutorial.StartedTutorialStages.Contains(-2) && !_subscribedEventTutorialStages.Contains(-2))
		{
			_subscribedEventTutorialStages.Add(-2);
			_signalBus.Subscribe<SignalOpenHeroInfoPanelPlayer>(EventTutorialStageFirstOpenHeroInfo_OnOpenHeroInfoPanelPlayer);
		}
	}

	private void EventTutorialStageFirstOpenHeroInfo_OnOpenHeroInfoPanelPlayer()
	{
		_gameSave.Tutorial.StartedTutorialStages.Add(-2);
		_gameSave.Tutorial.StartedTutorialStages = _gameSave.Tutorial.StartedTutorialStages;
		_signalBus.Unsubscribe<SignalOpenHeroInfoPanelPlayer>(EventTutorialStageFirstOpenHeroInfo_OnOpenHeroInfoPanelPlayer);
		StartCoroutine(EventTutorialStageFirstOpenHeroInfo_OnOpenHeroInfoPanelPlayer_Delay());
	}

	private IEnumerator EventTutorialStageFirstOpenHeroInfo_OnOpenHeroInfoPanelPlayer_Delay()
	{
		_uiService.LockEsc = true;
		yield return new WaitForSeconds(0.1f);
		hint_hero_info1.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageFirstOpenHeroInfo_OnTouchClick1);
		_analytics.SendSoftTutorialStep("mercenary_params", "start", 0);
	}

	private void EventTutorialStageFirstOpenHeroInfo_OnTouchClick1()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageFirstOpenHeroInfo_OnTouchClick1);
		StartCoroutine(EventTutorialStageFirstOpenHeroInfo_OnTouchClick1_Delay());
	}

	private IEnumerator EventTutorialStageFirstOpenHeroInfo_OnTouchClick1_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendSoftTutorialStep("mercenary_params", "class_level_info", 1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_hero_info1.SetActive(value: false);
		hint_hero_info2.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageFirstOpenHeroInfo_OnTouchClick2);
	}

	private void EventTutorialStageFirstOpenHeroInfo_OnTouchClick2()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageFirstOpenHeroInfo_OnTouchClick2);
		StartCoroutine(EventTutorialStageFirstOpenHeroInfo_OnTouchClick2_Delay());
	}

	private IEnumerator EventTutorialStageFirstOpenHeroInfo_OnTouchClick2_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendSoftTutorialStep("mercenary_params", "skills_info", 2);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_hero_info2.SetActive(value: false);
		hint_hero_info3.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageFirstOpenHeroInfo_OnTouchClick3);
	}

	private void EventTutorialStageFirstOpenHeroInfo_OnTouchClick3()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageFirstOpenHeroInfo_OnTouchClick3);
		StartCoroutine(EventTutorialStageFirstOpenHeroInfo_OnTouchClick3_Delay());
	}

	private IEnumerator EventTutorialStageFirstOpenHeroInfo_OnTouchClick3_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendSoftTutorialStep("mercenary_params", "equipment_info", 3);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_hero_info3.SetActive(value: false);
		_uiService.LockEsc = false;
	}

	private void EventTutorialStageFirstOpenEquipmentStore()
	{
		if (_gameSave.Tutorial.TutorialStage >= 7 && !_gameSave.Tutorial.StartedTutorialStages.Contains(-3) && !_subscribedEventTutorialStages.Contains(-3))
		{
			_subscribedEventTutorialStages.Add(-3);
			_signalBus.Subscribe<SignalOpenEquipmentStorePanel>(EventTutorialStageFirstOpenEquipmentStore_OnOpenEquipmentStorePanel);
		}
	}

	private void EventTutorialStageFirstOpenEquipmentStore_OnOpenEquipmentStorePanel()
	{
		_gameSave.Tutorial.StartedTutorialStages.Add(-3);
		_gameSave.Tutorial.StartedTutorialStages = _gameSave.Tutorial.StartedTutorialStages;
		_signalBus.Unsubscribe<SignalOpenEquipmentStorePanel>(EventTutorialStageFirstOpenEquipmentStore_OnOpenEquipmentStorePanel);
		StartCoroutine(EventTutorialStageFirstOpenEquipmentStore_OnOpenEquipmentStorePanel_Delay());
	}

	private IEnumerator EventTutorialStageFirstOpenEquipmentStore_OnOpenEquipmentStorePanel_Delay()
	{
		_uiService.LockEsc = true;
		yield return new WaitForSeconds(0.1f);
		hint_equipment_store1.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageFirstOpenEquipmentStore_OnTouchClick1);
		_analytics.SendSoftTutorialStep("guild_store", "start", 0);
	}

	private void EventTutorialStageFirstOpenEquipmentStore_OnTouchClick1()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageFirstOpenEquipmentStore_OnTouchClick1);
		StartCoroutine(EventTutorialStageFirstOpenEquipmentStore_OnTouchClick1_Delay());
	}

	private IEnumerator EventTutorialStageFirstOpenEquipmentStore_OnTouchClick1_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendSoftTutorialStep("guild_store", "sorting_info", 1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_equipment_store1.SetActive(value: false);
		hint_equipment_store2.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageFirstOpenEquipmentStore_OnTouchClick2);
	}

	private void EventTutorialStageFirstOpenEquipmentStore_OnTouchClick2()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageFirstOpenEquipmentStore_OnTouchClick2);
		StartCoroutine(EventTutorialStageFirstOpenEquipmentStore_OnTouchClick2_Delay());
	}

	private IEnumerator EventTutorialStageFirstOpenEquipmentStore_OnTouchClick2_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendSoftTutorialStep("guild_store", "trader_info", 2);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_equipment_store2.SetActive(value: false);
		_uiService.LockEsc = false;
	}

	private void EventTutorialStageQuestConvince()
	{
		if (_gameSave.Tutorial.TutorialStage >= 6 && !_gameSave.Tutorial.StartedTutorialStages.Contains(-4) && !_subscribedEventTutorialStages.Contains(-4))
		{
			_subscribedEventTutorialStages.Add(-4);
			_signalBus.Subscribe<SignalQuestReadyToConvince>(EventTutorialStageQuestConvince_OnQuestReadyToConvince);
		}
	}

	private void EventTutorialStageQuestConvince_OnQuestReadyToConvince()
	{
		_signalBus.Unsubscribe<SignalQuestReadyToConvince>(EventTutorialStageQuestConvince_OnQuestReadyToConvince);
		_gameSave.Tutorial.StartedTutorialStages.Add(-4);
		_gameSave.Tutorial.StartedTutorialStages = _gameSave.Tutorial.StartedTutorialStages;
		StartCoroutine(EventTutorialStageQuestConvince_OnQuestReadyToConvince_Delay());
	}

	private IEnumerator EventTutorialStageQuestConvince_OnQuestReadyToConvince_Delay()
	{
		_uiService.LockEsc = true;
		yield return new WaitForSeconds(0.1f);
		hint_quest_convince1.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageQuestConvince_OnTouchClick);
		_analytics.SendSoftTutorialStep("quest_convince", "start", 0);
	}

	private void EventTutorialStageQuestConvince_OnTouchClick()
	{
		_analytics.SendSoftTutorialStep("quest_convince", "convince", 1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_quest_convince1.SetActive(value: false);
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageQuestConvince_OnTouchClick);
		_uiService.LockEsc = false;
	}

	private void EventTutorialStageNewTavern()
	{
		if (_gameSave.Tutorial.TutorialStage >= 6 && !_gameSave.Tutorial.StartedTutorialStages.Contains(-5) && !_subscribedEventTutorialStages.Contains(-5))
		{
			_subscribedEventTutorialStages.Add(-5);
			_signalBus.Subscribe<SignalNewTavernAvailable>(EventTutorialStageNewTavern_OnNewTavernAvailable);
		}
	}

	private void EventTutorialStageNewTavern_OnNewTavernAvailable()
	{
		_signalBus.Unsubscribe<SignalNewTavernAvailable>(EventTutorialStageNewTavern_OnNewTavernAvailable);
		_gameSave.Tutorial.StartedTutorialStages.Add(-5);
		_gameSave.Tutorial.StartedTutorialStages = _gameSave.Tutorial.StartedTutorialStages;
		StartCoroutine(EventTutorialStageNewTavern_OnNewTavernAvailable_Delay());
	}

	private IEnumerator EventTutorialStageNewTavern_OnNewTavernAvailable_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		while (_uiService.IsAnyPanelOpened())
		{
			yield return new WaitForSeconds(0.1f);
		}
		_uiService.LockEsc = true;
		hint_new_tavern.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageNewTavern_OnTouchClick);
		_analytics.SendSoftTutorialStep("new_tavern", "start", 0);
	}

	private void EventTutorialStageNewTavern_OnTouchClick()
	{
		_analytics.SendSoftTutorialStep("new_tavern", "new_tavern_info", 1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_new_tavern.SetActive(value: false);
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageNewTavern_OnTouchClick);
		_uiService.LockEsc = false;
	}

	private void EventTutorialStageHitKnife()
	{
		if (_gameSave.Tutorial.TutorialStage >= 7 && !_gameSave.Tutorial.StartedTutorialStages.Contains(-6) && !_subscribedEventTutorialStages.Contains(-6))
		{
			_subscribedEventTutorialStages.Add(-6);
			_signalBus.Subscribe<SignalKnifeMinigameAvailable>(EventTutorialStageHitKnife_OnKnifeMinigameAvailable);
		}
	}

	private void EventTutorialStageHitKnife_OnKnifeMinigameAvailable(SignalKnifeMinigameAvailable signal)
	{
		_signalBus.Unsubscribe<SignalKnifeMinigameAvailable>(EventTutorialStageHitKnife_OnKnifeMinigameAvailable);
		_gameSave.Tutorial.StartedTutorialStages.Add(-6);
		_gameSave.Tutorial.StartedTutorialStages = _gameSave.Tutorial.StartedTutorialStages;
		StartCoroutine(EventTutorialStageHitKnife_OnKnifeMinigameAvailable_Delay());
	}

	private IEnumerator EventTutorialStageHitKnife_OnKnifeMinigameAvailable_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		while (_uiService.IsAnyPanelOpened())
		{
			yield return new WaitForSeconds(0.1f);
		}
		_uiService.LockEsc = true;
		hint_hitknife1.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageHitKnife_OnTouchClick);
		_analytics.SendSoftTutorialStep("minigame_knives", "start", 0);
	}

	private void EventTutorialStageHitKnife_OnTouchClick()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageHitKnife_OnTouchClick);
		StartCoroutine(EventTutorialStageHitKnife_OnTouchClick_Delay());
	}

	private IEnumerator EventTutorialStageHitKnife_OnTouchClick_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendSoftTutorialStep("minigame_knives", "minigame_info", 1);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_hitknife1.SetActive(value: false);
		hint_hitknife2.SetActive(value: true);
		_signalBus.Subscribe<SignalTouchClick>(EventTutorialStageHitKnife_OnTouchClick2);
	}

	private void EventTutorialStageHitKnife_OnTouchClick2()
	{
		_signalBus.Unsubscribe<SignalTouchClick>(EventTutorialStageHitKnife_OnTouchClick2);
		StartCoroutine(EventTutorialStageHitKnife_OnTouchClick2_Delay());
	}

	private IEnumerator EventTutorialStageHitKnife_OnTouchClick2_Delay()
	{
		yield return new WaitForSeconds(0.1f);
		_analytics.SendSoftTutorialStep("minigame_knives", "minigame_button", 2);
		_audioWrapper.PlaySfx("hint_click", is3D: false);
		hint_hitknife2.SetActive(value: false);
		_uiService.LockEsc = false;
	}

	private void SaveTutorialState()
	{
		_gameSave.MakeBackup("tutorial");
	}

	private void TryRestoreTutorialState()
	{
		if (_gameSave.HasBackup("tutorial"))
		{
			_gameSave.RestoreBackup("tutorial");
		}
	}

	private void DeleteTutorialState()
	{
		_gameSave.DeleteBackup("tutorial");
	}
}
