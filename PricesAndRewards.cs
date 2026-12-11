using System.Collections.Generic;
using System.Numerics;

public static class PricesAndRewards
{
	public static void GetPrice(PurchaseManager.VirtualGoods value, ref Dictionary<CurrencyType, BigInteger> price)
	{
		price.Clear();
		switch (value)
		{
		case PurchaseManager.VirtualGoods.CoinsPack01:
			price.Add(CurrencyType.Gems, 80);
			break;
		case PurchaseManager.VirtualGoods.CoinsPack02:
			price.Add(CurrencyType.Gems, 120);
			break;
		case PurchaseManager.VirtualGoods.CoinsPack03:
			price.Add(CurrencyType.Gems, 200);
			break;
		case PurchaseManager.VirtualGoods.ScrollsSkills01:
			price.Add(CurrencyType.Gems, 50);
			break;
		case PurchaseManager.VirtualGoods.ScrollsHero01:
			price.Add(CurrencyType.Gems, 50);
			break;
		case PurchaseManager.VirtualGoods.ScrollsSkillsHero01:
			price.Add(CurrencyType.Gems, 100);
			break;
		case PurchaseManager.VirtualGoods.EquipmentWarriorPack:
			price.Add(CurrencyType.Gems, 120);
			break;
		case PurchaseManager.VirtualGoods.EquipmentRangerPack:
			price.Add(CurrencyType.Gems, 120);
			break;
		case PurchaseManager.VirtualGoods.EquipmentSaboteurPack:
			price.Add(CurrencyType.Gems, 120);
			break;
		case PurchaseManager.VirtualGoods.RefreshHeroShopGoods:
			price.Add(CurrencyType.Gems, 20);
			break;
		case PurchaseManager.VirtualGoods.NewSlot:
			price.Add(CurrencyType.Gems, 20);
			break;
		case PurchaseManager.VirtualGoods.RefreshNewMetaQuests:
			price.Add(CurrencyType.Gems, 20);
			break;
		case PurchaseManager.VirtualGoods.CompleteFailQuest:
			price.Add(CurrencyType.Gems, 20);
			break;
		case PurchaseManager.VirtualGoods.ForceCompleteQuest:
			price.Add(CurrencyType.Gems, 5);
			break;
		case PurchaseManager.VirtualGoods.RefreshFreeTrades:
			price.Add(CurrencyType.Gems, 10);
			break;
		case PurchaseManager.VirtualGoods.PaidTrade:
			price.Add(CurrencyType.Gems, 3);
			break;
		case PurchaseManager.VirtualGoods.RefreshRoulette:
			price.Add(CurrencyType.Gems, 10);
			break;
		case PurchaseManager.VirtualGoods.InvitePeople:
			price.Add(CurrencyType.Gems, 4);
			break;
		case PurchaseManager.VirtualGoods.FillEnergy:
			price.Add(CurrencyType.Gems, 5);
			break;
		case PurchaseManager.VirtualGoods.IncreaseProfitX2:
			price.Add(CurrencyType.Gems, 15);
			break;
		case PurchaseManager.VirtualGoods.OfflineRewardX2:
			price.Add(CurrencyType.Gems, 10);
			break;
		case PurchaseManager.VirtualGoods.QuestRewardX2:
			price.Add(CurrencyType.Gems, 2);
			break;
		case PurchaseManager.VirtualGoods.QuestConvince:
			price.Add(CurrencyType.Gems, 4);
			break;
		case PurchaseManager.VirtualGoods.MetaQuestConvince:
			price.Add(CurrencyType.Gems, 4);
			break;
		case PurchaseManager.VirtualGoods.MetaQuestRewardX2:
			price.Add(CurrencyType.Gems, 2);
			break;
		case PurchaseManager.VirtualGoods.FreeGems:
			break;
		}
	}

	public static void GetReward(PurchaseManager.VirtualGoods value, ref Dictionary<CurrencyType, BigInteger> reward)
	{
		reward.Clear();
		if (RoomsHolder.I == null)
		{
			reward.Add(CurrencyType.Coins, 0);
			return;
		}
		switch (value)
		{
		case PurchaseManager.VirtualGoods.CoinsPack01:
			reward.Add(CurrencyType.Coins, RoomsHolder.I.GetProfitFromAllRooms() * 60);
			break;
		case PurchaseManager.VirtualGoods.CoinsPack02:
			reward.Add(CurrencyType.Coins, RoomsHolder.I.GetProfitFromAllRooms() * 120);
			break;
		case PurchaseManager.VirtualGoods.CoinsPack03:
			reward.Add(CurrencyType.Coins, RoomsHolder.I.GetProfitFromAllRooms() * 240);
			break;
		case PurchaseManager.VirtualGoods.ScrollsSkills01:
			reward.Add(CurrencyType.SkillScrolls, 500);
			break;
		case PurchaseManager.VirtualGoods.ScrollsHero01:
			reward.Add(CurrencyType.HeroScrolls, 500);
			break;
		case PurchaseManager.VirtualGoods.ScrollsSkillsHero01:
			reward.Add(CurrencyType.SkillScrolls, 750);
			reward.Add(CurrencyType.HeroScrolls, 750);
			break;
		case PurchaseManager.VirtualGoods.FreeGems:
			reward.Add(CurrencyType.Gems, 5);
			break;
		case PurchaseManager.VirtualGoods.DailyGems:
			reward.Add(CurrencyType.Gems, 20);
			break;
		case PurchaseManager.VirtualGoods.InvitePeople:
			reward.Add(CurrencyType.People, 4);
			break;
		case PurchaseManager.VirtualGoods.FillEnergy:
			reward.Add(CurrencyType.Energy, 10);
			break;
		}
	}

	public static void GetReward(PurchaseManager.RealGoods value, ref Dictionary<CurrencyType, BigInteger> reward)
	{
		reward.Clear();
		switch (value)
		{
		case PurchaseManager.RealGoods.GemsPack01:
			reward.Add(CurrencyType.Gems, 80);
			break;
		case PurchaseManager.RealGoods.GemsPack02:
			reward.Add(CurrencyType.Gems, 500);
			break;
		case PurchaseManager.RealGoods.GemsPack03:
			reward.Add(CurrencyType.Gems, 1200);
			break;
		}
	}

	public static void GetReward(PurchaseManager.AdsGoods value, ref Dictionary<CurrencyType, BigInteger> reward)
	{
		reward.Clear();
		switch (value)
		{
		case PurchaseManager.AdsGoods.InvitePeople:
			reward.Add(CurrencyType.People, 4);
			break;
		case PurchaseManager.AdsGoods.FillEnergy:
			reward.Add(CurrencyType.Energy, 10);
			break;
		}
	}
}
