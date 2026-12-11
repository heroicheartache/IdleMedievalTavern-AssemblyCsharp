using HitTheKnife;
using UnityEngine;
using Zenject;

public class ProjectInstaller : MonoInstaller<ProjectInstaller>
{
	[SerializeField]
	private AudioManager audioManager;

	[SerializeField]
	private AudioWrapper audioWrapper;

	[SerializeField]
	private AnalyticsService analyticsService;

	[SerializeField]
	private AdvertisementService advertisementService;

	[SerializeField]
	private EnergyRestorer energyRestorer;

	[SerializeField]
	private SteamADSManager steamADSManager;

	[SerializeField]
	private SteamAchievments steamAchievments;

	public override void InstallBindings()
	{
		Container.Bind<GameTimeService>().AsSingle().NonLazy();
		Container.Bind<ResourceLoader>().AsSingle();
		Container.Bind<ConfigManager>().AsSingle().NonLazy();
		Container.Bind<LocalizationManager>().AsSingle().NonLazy();
		Container.Bind<SteamPurchaseManager>().AsSingle().NonLazy();
		Container.Bind<GlobalAsyncProcessor>().FromNewComponentOnNewGameObject().AsSingle();
		Container.Bind<GameSave>().AsSingle();
		Container.Bind<TavernSwitchService>().AsSingle();
		Container.Bind<AudioManager>().FromInstance(audioManager).AsSingle()
			.NonLazy();
		Container.Bind<AudioWrapper>().FromInstance(audioWrapper).AsSingle()
			.NonLazy();
		Container.Bind<SteamADSManager>().FromInstance(steamADSManager).AsSingle()
			.NonLazy();
		Container.Bind<SteamAchievments>().FromInstance(steamAchievments).AsSingle()
			.NonLazy();
		Container.Bind<AnalyticsService>().FromInstance(analyticsService).AsSingle()
			.NonLazy();
		Container.Bind<PurchaseManager>().AsSingle().NonLazy();
		Container.Bind<AdvertisementService>().FromInstance(advertisementService).AsSingle()
			.NonLazy();
		Container.Bind<MetaGameHelper>().FromNew().AsSingle()
			.NonLazy();
		Container.Bind<EnergyRestorer>().FromInstance(energyRestorer).AsSingle()
			.NonLazy();
		Container.BindInterfacesAndSelfTo<KnifeMinigameService>().AsSingle().NonLazy();
		Container.BindInterfacesAndSelfTo<RouletteService>().AsSingle().NonLazy();
		Container.BindInterfacesAndSelfTo<DailyTaskService>().AsSingle().NonLazy();
		Container.BindInterfacesAndSelfTo<ShopService>().AsSingle().NonLazy();
		BindSignals();
	}

	private void BindSignals()
	{
		Installer<SignalBusInstaller>.Install(Container);
		Container.DeclareSignalWithInterfaces<SignalCoinsChanged>().OptionalSubscriber();
		Container.DeclareSignalWithInterfaces<SignalGemsChanged>().OptionalSubscriber();
		Container.DeclareSignalWithInterfaces<SignalRatingChanged>().OptionalSubscriber();
		Container.DeclareSignalWithInterfaces<SignalCoinsEarnedFromCustomer>().OptionalSubscriber();
		Container.DeclareSignalWithInterfaces<SignalArmorScrollsChanged>().OptionalSubscriber();
		Container.DeclareSignalWithInterfaces<SignalEnergyChanged>().OptionalSubscriber();
		Container.DeclareSignalWithInterfaces<SignalHeroScrollsChanged>().OptionalSubscriber();
		Container.DeclareSignalWithInterfaces<SignalSkillScrollsChanged>().OptionalSubscriber();
		Container.DeclareSignal<SignalGameBonusCooldownChanged>().OptionalSubscriber();
		Container.DeclareSignal<SignalGameBonusTimeLimitChanged>().OptionalSubscriber();
		Container.DeclareSignal<SignalGameBonusActiveChanged>().OptionalSubscriber();
		Container.DeclareSignal<SignalTouchClick>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenRoomPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseRoomPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenTasksPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalHeroShopGoodsRefresh>().OptionalSubscriber();
		Container.DeclareSignal<SignalCustomHeroFired>().OptionalSubscriber();
		Container.DeclareSignal<SignalCustomHeroHired>().OptionalSubscriber();
		Container.DeclareSignal<SignalNewMetaQuestsRefresh>().OptionalSubscriber();
		Container.DeclareSignal<SignalAnyInProgressQuestTimeUpdate>().OptionalSubscriber();
		Container.DeclareSignal<SignalMetaQuestsInProgressChanged>().OptionalSubscriber();
		Container.DeclareSignal<SignalMetaQuestClaimed>().OptionalSubscriber();
		Container.DeclareSignal<SignalHeroAbilityBought>().OptionalSubscriber();
		Container.DeclareSignal<SignalHeroAbilityUpgraded>().OptionalSubscriber();
		Container.DeclareSignal<SignalHeroUpgraded>().OptionalSubscriber();
		Container.DeclareSignal<SignalGameItemsChanged>().OptionalSubscriber();
		Container.DeclareSignal<SignalHeroEquipmentChanged>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseHeroLevelPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseHeroTeamPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseSkillInfoPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenChangeEquipmentStorePanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenEquipmentInfoPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenHeroInfoPanelPlayer>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenHeroInfoPanelShop>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenHeroLevelPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenHeroTeamPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenSkillAddingPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenSkillInfoPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenMetaQuestsPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenMetaQuestRewardPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseMetaQuestRewardPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenQuestRequirementInfoPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseQuestRequirementInfoPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenSimpleItemInfoPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseSimpleItemInfoPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenMetaQuestForceCompletePanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenMetaQuestResultPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseMetaQuestsPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalMetaQuestForcedToComplete>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenEquipmentStorePanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenBlacksmithPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenTraderPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseEquipmentStorePanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseBlacksmithPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseTraderPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalMetaQuestCostIncreased>().OptionalSubscriber();
		Container.DeclareSignal<SignalMetaQuestConvinced>().OptionalSubscriber();
		Container.DeclareSignal<SignalScrollsCurrenciesHide>().OptionalSubscriber();
		Container.DeclareSignal<SignalScrollsCurrenciesShow>().OptionalSubscriber();
		Container.DeclareSignal<SignalScrollsCurrenciesRestore>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenHeroShopPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseHeroShopPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalQuestReadyStatusUpdate>().OptionalSubscriber();
		Container.DeclareSignal<SignalTraderOnItemTraded>().OptionalSubscriber();
		Container.DeclareSignal<SignalTraderOnCountFreeTradesRefreshed>().OptionalSubscriber();
		Container.DeclareSignal<SignalOpenTraderExchangePanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseEquipmentInfoPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalCloseTraderExchangePanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalNewTavernAvailable>().OptionalSubscriber();
		Container.DeclareSignal<SignalRemoveKnifeToPanel>().OptionalSubscriber();
		Container.DeclareSignal<OnKnifeMinigameReloaded>().OptionalSubscriber();
		Container.DeclareSignal<SignalKnifeMinigameAvailable>().OptionalSubscriber();
		Container.DeclareSignal<SignalEnableNotificationDot>().OptionalSubscriber();
		Container.DeclareSignal<SignalClaimFreeGemes>().OptionalSubscriber();
		Container.DeclareSignal<SignalCaravanAppear>().OptionalSubscriber();
		Container.DeclareSignal<SignalCaravanDisappear>().OptionalSubscriber();
		Container.DeclareSignal<SignalEnableNotificationDotDailyTask>().OptionalSubscriber();
		BindQuestSignals();
		BindRoomSignals();
		BindTavernTaskSignals();
	}

	private void BindTavernTaskSignals()
	{
		Container.DeclareSignal<SignalTavernTaskProgressChange>().OptionalSubscriber();
		Container.DeclareSignal<SignalTavernTaskCompleted>().OptionalSubscriber();
		Container.DeclareSignal<SignalTavernTaskClaimed>().OptionalSubscriber();
	}

	private void BindQuestSignals()
	{
		Container.DeclareSignal<SignalOpenQuestGiverPanel>().OptionalSubscriber();
		Container.DeclareSignal<SignalQuestReadyToDecision>().OptionalSubscriber();
		Container.DeclareSignal<SignalQuestReadyToConvince>().OptionalSubscriber();
		Container.DeclareSignal<SignalQuestIncreaseCost>().OptionalSubscriber();
		Container.DeclareSignal<SignalQuestAccept>().OptionalSubscriber();
	}

	private void BindRoomSignals()
	{
		Container.DeclareSignal<SignalRoomBought>().OptionalSubscriber();
		Container.DeclareSignal<SignalRoomPlaceUpgrade>().OptionalSubscriber();
		Container.DeclareSignal<SignalRoomQueuePlaceUpgrade>().OptionalSubscriber();
		Container.DeclareSignal<SignalRoomItemUpgrade>().OptionalSubscriber();
		Container.DeclareSignal<SignalRoomSpeedUpgrade>().OptionalSubscriber();
		Container.DeclareSignal<SignalRoomPriceUpgrade>().OptionalSubscriber();
		Container.DeclareSignal<SignalRoomUpgradesBuyingAnimationFinished>().OptionalSubscriber();
	}
}
