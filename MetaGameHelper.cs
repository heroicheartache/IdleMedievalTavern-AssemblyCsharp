using System;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class MetaGameHelper
{
	private readonly SignalBus _signalBus;

	private readonly GameSave _gameSave;

	private readonly ConfigManager _configManager;

	[Inject]
	public MetaGameHelper(SignalBus signalBus, GameSave gameSave, ConfigManager configManager)
	{
		_signalBus = signalBus;
		_gameSave = gameSave;
		_configManager = configManager;
	}

	public bool IsItemEnough(string itemUUID, BigInteger quantity)
	{
		if (!GetItems().ContainsKey(itemUUID))
		{
			return false;
		}
		return GetItems()[itemUUID].quantity >= quantity;
	}

	public bool IsItemsEnough(Dictionary<string, BigInteger> items)
	{
		foreach (string key in items.Keys)
		{
			if (!GetItems().ContainsKey(key))
			{
				return false;
			}
			if (GetItems()[key].quantity < items[key])
			{
				return false;
			}
		}
		return true;
	}

	public BigInteger GetItemQuantity(string id)
	{
		if (GetItems().ContainsKey(id))
		{
			return GetItems()[id].quantity;
		}
		return 0;
	}

	public GameItem AddSimpleItem(string itemId, BigInteger quantity)
	{
		if (string.IsNullOrEmpty(itemId))
		{
			return null;
		}
		if (quantity == 0L)
		{
			return null;
		}
		GameItem gameItem;
		if (GetItems().ContainsKey(itemId))
		{
			gameItem = GetItems()[itemId];
			GetItems()[itemId].quantity += quantity;
		}
		else
		{
			gameItem = new GameItem(itemId, itemId, quantity);
			GetItems().Add(itemId, gameItem);
		}
		_gameSave.Inventory.Items = GetItems();
		_signalBus.Fire<SignalGameItemsChanged>();
		return gameItem;
	}

	public void AddSimpleItems(Dictionary<string, BigInteger> itemsQuantity)
	{
		foreach (string key in itemsQuantity.Keys)
		{
			if (!string.IsNullOrEmpty(key) && !(itemsQuantity[key] == 0L))
			{
				if (GetItems().ContainsKey(key))
				{
					GetItems()[key].quantity += itemsQuantity[key];
				}
				else
				{
					GetItems().Add(key, new GameItem(key, key, itemsQuantity[key]));
				}
			}
		}
		_gameSave.Inventory.Items = GetItems();
		_signalBus.Fire<SignalGameItemsChanged>();
	}

	public GameItemEquipment AddEquipmentItem(string itemId)
	{
		if (string.IsNullOrEmpty(itemId))
		{
			return null;
		}
		GameItemEquipment gameItemEquipment;
		if (GetItems().ContainsKey(itemId))
		{
			gameItemEquipment = (GameItemEquipment)GetItems()[itemId];
			gameItemEquipment.quantity += (BigInteger)1;
		}
		else
		{
			gameItemEquipment = new GameItemEquipment(itemId, itemId, 1);
			GetItems().Add(gameItemEquipment.uuid, gameItemEquipment);
		}
		_gameSave.Inventory.Items = GetItems();
		_signalBus.Fire<SignalGameItemsChanged>();
		return gameItemEquipment;
	}

	public void AddEquipmentItems(List<string> itemIDs)
	{
		foreach (string itemID in itemIDs)
		{
			if (!string.IsNullOrEmpty(itemID))
			{
				if (GetItems().ContainsKey(itemID))
				{
					GetItems()[itemID].quantity += (BigInteger)1;
					continue;
				}
				GameItemEquipment gameItemEquipment = new GameItemEquipment(itemID, itemID, 1);
				GetItems().Add(gameItemEquipment.uuid, gameItemEquipment);
			}
		}
		_gameSave.Inventory.Items = GetItems();
		_signalBus.Fire<SignalGameItemsChanged>();
	}

	public void RemoveItem(string itemId, BigInteger quantity)
	{
		if (quantity == 0L)
		{
			return;
		}
		if (GetItems().ContainsKey(itemId))
		{
			GetItems()[itemId].quantity -= quantity;
			if (GetItems()[itemId].quantity <= 0L)
			{
				GetItems().Remove(itemId);
			}
		}
		_gameSave.Inventory.Items = GetItems();
		_signalBus.Fire<SignalGameItemsChanged>();
	}

	public void RemoveItems(Dictionary<string, BigInteger> itemsQuantity)
	{
		foreach (string key in itemsQuantity.Keys)
		{
			if (!(itemsQuantity[key] == 0L) && GetItems().ContainsKey(key))
			{
				GetItems()[key].quantity -= itemsQuantity[key];
				if (GetItems()[key].quantity <= 0L)
				{
					GetItems().Remove(key);
				}
			}
		}
		_gameSave.Inventory.Items = GetItems();
		_signalBus.Fire<SignalGameItemsChanged>();
	}

	public Dictionary<string, GameItem> GetItems()
	{
		return _gameSave.Inventory.Items;
	}

	public bool IsEnoughCurrencies(List<(CurrencyType, BigInteger)> currencies)
	{
		foreach (var currency in currencies)
		{
			if (GetCurrency(currency.Item1) < currency.Item2)
			{
				return false;
			}
		}
		return true;
	}

	public void AddCurrency(CurrencyType type, BigInteger quantity)
	{
		switch (type)
		{
		case CurrencyType.Rating:
			AddRating(quantity);
			break;
		case CurrencyType.Energy:
			AddEnergy(quantity);
			break;
		case CurrencyType.Coins:
			AddCoins(quantity);
			break;
		case CurrencyType.Gems:
			AddGems(quantity);
			break;
		case CurrencyType.ArmorScrolls:
			AddArmorScrolls(quantity);
			break;
		case CurrencyType.HeroScrolls:
			AddHeroScrolls(quantity);
			break;
		case CurrencyType.SkillScrolls:
			AddSkillScrolls(quantity);
			break;
		default:
			throw new NotImplementedException();
		}
	}

	public void AddCurrencies(List<(CurrencyType, BigInteger)> currencies)
	{
		foreach (var currency in currencies)
		{
			AddCurrency(currency.Item1, currency.Item2);
		}
	}

	public void RemoveCurrency(CurrencyType type, BigInteger quantity)
	{
		switch (type)
		{
		case CurrencyType.Energy:
			RemoveEnergy(quantity);
			break;
		case CurrencyType.Coins:
			RemoveCoins(quantity);
			break;
		case CurrencyType.Gems:
			RemoveGems(quantity);
			break;
		case CurrencyType.ArmorScrolls:
			RemoveArmorScrolls(quantity);
			break;
		case CurrencyType.HeroScrolls:
			RemoveHeroScrolls(quantity);
			break;
		case CurrencyType.SkillScrolls:
			RemoveSkillScrolls(quantity);
			break;
		default:
			throw new NotImplementedException();
		}
	}

	public void RemoveCurrencies(List<(CurrencyType, BigInteger)> currencies)
	{
		foreach (var currency in currencies)
		{
			RemoveCurrency(currency.Item1, currency.Item2);
		}
	}

	public BigInteger GetCurrency(CurrencyType type)
	{
		return type switch
		{
			CurrencyType.Rating => GetRating(), 
			CurrencyType.Energy => GetEnergy(), 
			CurrencyType.Coins => GetCoins(), 
			CurrencyType.Gems => GetGems(), 
			CurrencyType.ArmorScrolls => GetArmorScrolls(), 
			CurrencyType.HeroScrolls => GetHeroScrolls(), 
			CurrencyType.SkillScrolls => GetSkillScrolls(), 
			_ => throw new NotImplementedException(), 
		};
	}

	public void AddCoins(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger coins = GetCoins();
			BigInteger bigInteger = coins + quantity;
			_gameSave.Currencies.Coins = bigInteger;
			_signalBus.AbstractFire(new SignalCoinsChanged(bigInteger - coins, bigInteger));
		}
	}

	public void AddCoinsFromCustomer(UnityEngine.Vector3 worldPosition, BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger coins = GetCoins() + quantity;
			_gameSave.Currencies.Coins = coins;
			_signalBus.AbstractFire(new SignalCoinsEarnedFromCustomer(worldPosition, quantity));
		}
	}

	public void RemoveCoins(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			AddCoins(-quantity);
		}
	}

	public BigInteger GetCoins()
	{
		return _gameSave.Currencies.Coins;
	}

	public void AddGems(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger gems = GetGems();
			BigInteger bigInteger = gems + quantity;
			_gameSave.Currencies.Gems = bigInteger;
			_signalBus.AbstractFire(new SignalGemsChanged(bigInteger - gems, bigInteger));
		}
	}

	public void RemoveGems(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			AddGems(-quantity);
		}
	}

	public BigInteger GetGems()
	{
		return _gameSave.Currencies.Gems;
	}

	public void AddRating(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger bigInteger = _gameSave.Currencies.Rating + quantity;
			_gameSave.Currencies.Rating = bigInteger;
			_signalBus.AbstractFire(new SignalRatingChanged(bigInteger));
		}
	}

	public BigInteger GetRating()
	{
		return _gameSave.Currencies.Rating;
	}

	public void AddEnergy(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger bigInteger = (GetEnergy() + quantity).Clamp(0, _configManager.GetMetaConfig().MaxEnergy);
			_gameSave.Currencies.Energy = bigInteger;
			_signalBus.AbstractFire(new SignalEnergyChanged(bigInteger));
		}
	}

	public void RemoveEnergy(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger bigInteger = (GetEnergy() - quantity).Clamp(0, _configManager.GetMetaConfig().MaxEnergy);
			_gameSave.Currencies.Energy = bigInteger;
			_signalBus.AbstractFire(new SignalEnergyChanged(bigInteger));
		}
	}

	public BigInteger GetEnergy()
	{
		return _gameSave.Currencies.Energy;
	}

	public void AddArmorScrolls(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger armorScrolls = GetArmorScrolls();
			BigInteger bigInteger = armorScrolls + quantity;
			_gameSave.Currencies.ArmorScrolls = bigInteger;
			_signalBus.AbstractFire(new SignalArmorScrollsChanged(bigInteger - armorScrolls, bigInteger));
		}
	}

	public void RemoveArmorScrolls(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger armorScrolls = GetArmorScrolls();
			BigInteger bigInteger = armorScrolls - quantity;
			_gameSave.Currencies.ArmorScrolls = bigInteger;
			_signalBus.AbstractFire(new SignalArmorScrollsChanged(bigInteger - armorScrolls, bigInteger));
		}
	}

	public BigInteger GetArmorScrolls()
	{
		return _gameSave.Currencies.ArmorScrolls;
	}

	public void AddHeroScrolls(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger heroScrolls = GetHeroScrolls();
			BigInteger bigInteger = heroScrolls + quantity;
			_gameSave.Currencies.HeroScrolls = bigInteger;
			_signalBus.AbstractFire(new SignalHeroScrollsChanged(bigInteger - heroScrolls, bigInteger));
		}
	}

	public void RemoveHeroScrolls(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger heroScrolls = GetHeroScrolls();
			BigInteger bigInteger = heroScrolls - quantity;
			_gameSave.Currencies.HeroScrolls = bigInteger;
			_signalBus.AbstractFire(new SignalHeroScrollsChanged(bigInteger - heroScrolls, bigInteger));
		}
	}

	public BigInteger GetHeroScrolls()
	{
		return _gameSave.Currencies.HeroScrolls;
	}

	public void AddSkillScrolls(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger skillScrolls = GetSkillScrolls();
			BigInteger bigInteger = skillScrolls + quantity;
			_gameSave.Currencies.SkillScrolls = bigInteger;
			_signalBus.AbstractFire(new SignalSkillScrollsChanged(bigInteger - skillScrolls, bigInteger));
		}
	}

	public void RemoveSkillScrolls(BigInteger quantity)
	{
		if (!(quantity == 0L))
		{
			BigInteger skillScrolls = GetSkillScrolls();
			BigInteger bigInteger = skillScrolls - quantity;
			_gameSave.Currencies.SkillScrolls = bigInteger;
			_signalBus.AbstractFire(new SignalSkillScrollsChanged(bigInteger - skillScrolls, bigInteger));
		}
	}

	public BigInteger GetSkillScrolls()
	{
		return _gameSave.Currencies.SkillScrolls;
	}
}
