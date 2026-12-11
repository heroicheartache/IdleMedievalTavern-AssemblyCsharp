using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class HeroEquipmentService
{
	private readonly SignalBus _signalBus;

	private readonly GameSave _gameSave;

	private readonly ConfigManager _configManager;

	private readonly CustomHeroService _customHeroService;

	private readonly MetaGameHelper _metaGameHelper;

	[Inject]
	public HeroEquipmentService(SignalBus signalBus, GameSave gameSave, ConfigManager configManager, CustomHeroService customHeroService, MetaGameHelper metaGameHelper)
	{
		_signalBus = signalBus;
		_gameSave = gameSave;
		_configManager = configManager;
		_customHeroService = customHeroService;
		_metaGameHelper = metaGameHelper;
	}

	public BigInteger GetCountUsedEquipment(string itemUUID, List<CustomHero> customHeroes)
	{
		BigInteger result = 0;
		foreach (CustomHero customHero in customHeroes)
		{
			HeroEquipmentSlot[] equipmentSlots = customHero.characteristics.equipmentSlots;
			for (int i = 0; i < equipmentSlots.Length; i++)
			{
				if (equipmentSlots[i].itemUUID == itemUUID)
				{
					++result;
				}
			}
		}
		return result;
	}

	public BigInteger GetCountUnusedEquipment(string itemUUID, List<CustomHero> customHeroes)
	{
		return (_metaGameHelper.GetItems().ContainsKey(itemUUID) ? _metaGameHelper.GetItems()[itemUUID].quantity : ((BigInteger)0)) - GetCountUsedEquipment(itemUUID, customHeroes);
	}

	public void RemoveEquipment(CustomHero customHero, int slotIndex)
	{
		customHero.characteristics.equipmentSlots[slotIndex].itemUUID = string.Empty;
		_gameSave.CustomHeroes.Heroes = _customHeroService.GetList();
		_signalBus.Fire(new SignalHeroEquipmentChanged(customHero));
	}

	public void ChangeEquipment(CustomHero customHero, int slotIndex, GameItemEquipment item)
	{
		customHero.characteristics.equipmentSlots[slotIndex].itemUUID = item.uuid;
		_gameSave.CustomHeroes.Heroes = _customHeroService.GetList();
		_signalBus.Fire(new SignalHeroEquipmentChanged(customHero));
	}

	public void BreakEquipment(CustomHero customHero, out List<string> wornItems, out List<string> brokenItems)
	{
		wornItems = new List<string>();
		brokenItems = new List<string>();
		ItemsConfig itemsConfig = _configManager.GetItemsConfig();
		Dictionary<string, GameItem> items = _gameSave.Inventory.Items;
		HeroEquipmentSlot[] equipmentSlots = customHero.characteristics.equipmentSlots;
		foreach (HeroEquipmentSlot heroEquipmentSlot in equipmentSlots)
		{
			if (string.IsNullOrEmpty(heroEquipmentSlot.itemUUID))
			{
				continue;
			}
			GameItem gameItem = items[heroEquipmentSlot.itemUUID];
			float num = itemsConfig.AllItemInfos[gameItem.itemId].Rarity switch
			{
				GameItemRarity.Common => 1f, 
				GameItemRarity.Rare => 2f, 
				GameItemRarity.Legendary => 5f, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			if (UnityEngine.Random.Range(0f, 1f) > 0.33f / num)
			{
				continue;
			}
			_metaGameHelper.RemoveItem(gameItem.uuid, 1);
			heroEquipmentSlot.itemUUID = string.Empty;
			if (NeedToDeleteEquipment(gameItem))
			{
				brokenItems.Add(gameItem.itemId);
				continue;
			}
			string text = GetLowTierItemId(gameItem.itemId);
			if (!string.IsNullOrEmpty(text))
			{
				GameItemEquipment gameItemEquipment = _metaGameHelper.AddEquipmentItem(text);
				heroEquipmentSlot.itemUUID = gameItemEquipment.uuid;
				wornItems.Add(gameItemEquipment.itemId);
			}
		}
		_gameSave.CustomHeroes.Heroes = _customHeroService.GetList();
		_signalBus.Fire(new SignalHeroEquipmentChanged(customHero));
		string GetLowTierItemId(string itemId)
		{
			return itemsConfig.UpgradeChains.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == itemId).Key;
		}
		static bool NeedToDeleteEquipment(GameItem item)
		{
			return item.itemId.Substring(item.itemId.Length - 1, 1).Equals("1");
		}
	}
}
