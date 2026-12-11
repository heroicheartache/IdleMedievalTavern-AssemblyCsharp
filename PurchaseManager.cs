using System;
using Zenject;

public class PurchaseManager
{
	public enum RealGoods
	{
		GemsPack01,
		GemsPack02,
		GemsPack03,
		ManagerCaretaker,
		ManagerSecretary,
		ManagerFinancier,
		ManagerCommandor,
		NumOfRealGoods
	}

	public enum VirtualGoods
	{
		CoinsPack01,
		CoinsPack02,
		CoinsPack03,
		ScrollsSkills01,
		ScrollsHero01,
		ScrollsSkillsHero01,
		EquipmentWarriorPack,
		EquipmentRangerPack,
		EquipmentSaboteurPack,
		RefreshHeroShopGoods,
		NewSlot,
		RefreshNewMetaQuests,
		CompleteFailQuest,
		ForceCompleteQuest,
		RefreshFreeTrades,
		PaidTrade,
		RefreshRoulette,
		FreeGems,
		InvitePeople,
		FillEnergy,
		IncreaseProfitX2,
		OfflineRewardX2,
		QuestRewardX2,
		QuestConvince,
		MetaQuestConvince,
		MetaQuestRewardX2,
		NumOfVirtualGoods,
		DailyGems
	}

	public enum AdsGoods
	{
		InvitePeople,
		FillEnergy,
		OfflineRewardX2,
		QuestRewardX2,
		QuestConvince,
		EquipmentForge,
		EquipmentTrade,
		CompleteFailQuest,
		ForceCompleteQuest,
		MetaQuestConvince,
		MetaQuestRewardX2,
		MetaQuestReject,
		RefreshFreeTrades,
		PaidTrade,
		IncreaseProfitX2,
		ContinueMiniGame,
		RouletteSpin,
		CaravanSellX2,
		NumOfAdsGoods,
		RefreshDailyTask
	}

	private AnalyticsService _analytics;

	private GameSave _gameSave;

	private ConfigManager _configManager;

	private int index;

	public event Action<RealGoods, bool> OnPurchasingRealGoodsFinished;

	public event Action<VirtualGoods, bool> OnPurchasingVirtualGoodsFinished;

	public event Action<AdsGoods, bool> OnPurchasingAdsGoodsFinished;

	[Inject]
	public PurchaseManager(AnalyticsService analytics, GameSave gameSave, ConfigManager configManager)
	{
		_analytics = analytics;
		_gameSave = gameSave;
		_configManager = configManager;
	}

	public bool RestorePurchases()
	{
		return false;
	}

	public void Purchase(RealGoods value)
	{
		InternalPurchase(value);
	}

	public void OnPurchaseFailed(RealGoods value)
	{
		OnPurchasingRealGoodsFinished?.Invoke(value, arg2: false);
	}

	private void InternalPurchase(RealGoods value)
	{
		if ((uint)(value - 3) <= 3u)
		{
			_gameSave.SimpleValues.SetPurchaseState(value, value: true);
			if (value == RealGoods.ManagerFinancier)
			{
				_configManager.LoadConfigs(2);
			}
		}
		if ((uint)value <= 6u)
		{
			OnPurchasingRealGoodsFinished?.Invoke(value, arg2: true);
		}
	}

	public void Purchase(VirtualGoods value)
	{
		if ((uint)value <= 25u || value == VirtualGoods.DailyGems)
		{
			_analytics.SendPurchaseVirtualGoodsEvent(value);
			OnPurchasingVirtualGoodsFinished?.Invoke(value, arg2: true);
		}
	}

	public void Purchase(AdsGoods value)
	{
		OnPurchasingAdsGoodsFinished?.Invoke(value, arg2: true);
	}

	public string GetRealGoodsID(RealGoods value)
	{
		return value switch
		{
			RealGoods.GemsPack01 => "fun.agames.idlequestgiver.gems01", 
			RealGoods.GemsPack02 => "fun.agames.idlequestgiver.gems02", 
			RealGoods.GemsPack03 => "fun.agames.idlequestgiver.gems03", 
			RealGoods.ManagerCaretaker => "fun.agames.idlequestgiver.manager01", 
			RealGoods.ManagerSecretary => "fun.agames.idlequestgiver.manager02", 
			RealGoods.ManagerFinancier => "fun.agames.idlequestgiver.manager03", 
			RealGoods.ManagerCommandor => "fun.agames.idlequestgiver.manager04", 
			_ => "", 
		};
	}

	public RealGoods GetRealGoodsEnum(string value)
	{
		for (int i = 0; i < 7; i++)
		{
			if (value.Equals(GetRealGoodsID((RealGoods)i)))
			{
				return (RealGoods)i;
			}
		}
		return RealGoods.NumOfRealGoods;
	}

	public string GetLocalizedPrice(RealGoods value)
	{
		return "";
	}

	public float GetPrice(RealGoods value)
	{
		return 0f;
	}

	public RealGoods GetRealGoods(SteamPurchaseManager.SteamItems steamItems)
	{
		RealGoods result = RealGoods.NumOfRealGoods;
		switch (steamItems)
		{
		case SteamPurchaseManager.SteamItems.GemsPack01:
			result = RealGoods.GemsPack01;
			break;
		case SteamPurchaseManager.SteamItems.GemsPack02:
			result = RealGoods.GemsPack02;
			break;
		case SteamPurchaseManager.SteamItems.GemsPack03:
			result = RealGoods.GemsPack03;
			break;
		case SteamPurchaseManager.SteamItems.ManagerCaretaker:
			result = RealGoods.ManagerCaretaker;
			break;
		case SteamPurchaseManager.SteamItems.ManagerSecretary:
			result = RealGoods.ManagerSecretary;
			break;
		case SteamPurchaseManager.SteamItems.ManagerFinancier:
			result = RealGoods.ManagerFinancier;
			break;
		case SteamPurchaseManager.SteamItems.ManagerCommandor:
			result = RealGoods.ManagerCommandor;
			break;
		}
		return result;
	}
}
