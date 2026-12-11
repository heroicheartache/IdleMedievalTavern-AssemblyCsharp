using System;
using UnityEngine;
using Zenject;

public class LevelInstaller : MonoInstaller<LevelInstaller>
{
	[SerializeField]
	private LevelPrefabs levelPrefabs;

	[SerializeField]
	private BaseTavernLogic tavernLogic;

	[SerializeField]
	private RoomsHolder roomHolder;

	[SerializeField]
	private CustomerVisitService customerVisitService;

	[SerializeField]
	private WorldInputService worldInputService;

	[SerializeField]
	private UIService uiService;

	[SerializeField]
	private CameraInput cameraInput;

	[SerializeField]
	private CheatService cheatService;

	[SerializeField]
	private PopItemSpawner popItemSpawner;

	[SerializeField]
	private CustomerSpawner customerSpawner;

	[SerializeField]
	private PopCurrencySpawner popCurrencySpawner;

	public override void InstallBindings()
	{
		Container.Bind<CustomerSpawner>().FromInstance(customerSpawner);
		Container.Bind<PopItemSpawner>().FromInstance(popItemSpawner);
		Container.Bind<PopCurrencySpawner>().FromInstance(popCurrencySpawner);
		Container.Bind<LevelPrefabs>().FromInstance(levelPrefabs);
		Container.Bind<ITavernLogic>().FromInstance(tavernLogic);
		Container.Bind<RoomsHolder>().FromInstance(roomHolder);
		Container.Bind<CustomerVisitService>().FromInstance(customerVisitService);
		Container.Bind<WorldInputService>().FromInstance(worldInputService);
		Container.Bind<UIService>().FromInstance(uiService);
		Container.Bind<HeroInfoPanelController>().AsSingle();
		Container.Bind<CameraInput>().FromInstance(cameraInput);
		Container.Bind<CheatService>().FromInstance(cheatService);
		Container.BindInterfacesAndSelfTo<GameBonusService>().AsSingle().NonLazy();
		Container.Bind<TavernTaskDispenser>().FromNew().AsSingle();
		Container.Bind<TavernTaskService>().FromNew().AsSingle();
		Container.BindInterfacesAndSelfTo<TraderService>().AsSingle().NonLazy();
		Container.Bind<HeroAbilityService>().AsSingle().NonLazy();
		Container.BindInterfacesAndSelfTo<MetaQuestsService>().AsSingle().NonLazy();
		Container.BindInterfacesAndSelfTo<HeroShopService>().AsSingle().NonLazy();
		Container.Bind<HeroEquipmentService>().AsSingle().NonLazy();
		Container.Bind<CustomHeroService>().AsSingle().NonLazy();
		Container.Bind<HeroNamesService>().AsSingle().NonLazy();
		Container.Bind<HeroAvatarService>().AsSingle().NonLazy();
		BindMemoryPools();
		BindFactories();
	}

	private void BindFactories()
	{
		Container.BindFactory<CustomerType, HeroClassType, CustomerObject, CustomerObject.Factory>().FromMethod(CreateCustomer);
		CustomerObject CreateCustomer(DiContainer _, CustomerType customerType, HeroClassType heroType)
		{
			return customerType switch
			{
				CustomerType.Guest => Container.InstantiatePrefabForComponent<CustomerObject>(levelPrefabs.guestPrefab), 
				CustomerType.Hero => heroType switch
				{
					HeroClassType.Knight => Container.InstantiatePrefabForComponent<CustomerObject>(levelPrefabs.knightPrefab), 
					HeroClassType.Ranger => Container.InstantiatePrefabForComponent<CustomerObject>(levelPrefabs.rangerPrefab), 
					HeroClassType.Saboteur => Container.InstantiatePrefabForComponent<CustomerObject>(levelPrefabs.saboteurPrefab), 
					_ => throw new ArgumentOutOfRangeException("heroType", heroType, null), 
				}, 
				CustomerType.QuestGiver => Container.InstantiatePrefabForComponent<CustomerObject>(levelPrefabs.questGiverPrefab), 
				_ => throw new ArgumentOutOfRangeException("customerType", customerType, null), 
			};
		}
	}

	private void BindMemoryPools()
	{
		Container.BindMemoryPool<PopItem, PopItem.MemoryPool>().FromComponentInNewPrefabResource("PopItem").UnderTransformGroup("PopItems");
		Container.BindMemoryPool<PopItem2D, PopItem2D.MemoryPool>().FromComponentInNewPrefabResource("PopItem2D");
		Container.BindMemoryPool<PopCurrencyParticles, PopCurrencyParticles.MemoryPool>().FromComponentInNewPrefabResource("PopCurrencyParticles");
	}
}
