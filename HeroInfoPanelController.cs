using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ModestTree;
using Zenject;

public class HeroInfoPanelController
{
	private readonly UIService _uiService;

	private readonly LocalizationManager _localizationManager;

	private readonly ConfigManager _configManager;

	private readonly HeroShopService _heroShopService;

	private readonly CustomHeroService _customHeroService;

	private readonly MetaQuestsService _metaQuestsService;

	private readonly HeroEquipmentService _heroEquipmentService;

	private readonly MetaGameHelper _metaGameHelper;

	private readonly HeroAbilityService _heroAbilityService;

	private readonly CustomHeroComparer _customHeroComparer;

	private HeroShopGoods _shopCurrentHeroGoods;

	private PurchaseHeroUIDelegate _shopPurchaseHeroCallback;

	private CustomHero _playerCurrentHero;

	private MetaQuest _questCurrent;

	private int _questRequirementIndex;

	private CustomHero _questCurrentHero;

	private SelectHeroUIDelegate _questSelectHeroCallback;

	[Inject]
	public HeroInfoPanelController(SignalBus signalBus, UIService uiService, LocalizationManager localizationManager, ConfigManager configManager, HeroShopService heroShopService, CustomHeroService customHeroService, MetaQuestsService metaQuestsService, HeroEquipmentService heroEquipmentService, MetaGameHelper metaGameHelper, HeroAbilityService heroAbilityService)
	{
		_uiService = uiService;
		_localizationManager = localizationManager;
		_configManager = configManager;
		_heroShopService = heroShopService;
		_customHeroService = customHeroService;
		_metaQuestsService = metaQuestsService;
		_heroEquipmentService = heroEquipmentService;
		_metaGameHelper = metaGameHelper;
		_heroAbilityService = heroAbilityService;
		_customHeroComparer = new CustomHeroComparer(_customHeroService);
		signalBus.Subscribe<ISignalCurrencyChanged>(SignalCurrencyChanged);
		signalBus.Subscribe<SignalHeroAbilityBought>(SignalHeroAbilityBought);
		signalBus.Subscribe<SignalHeroAbilityUpgraded>(SignalHeroAbilityUpgraded);
		signalBus.Subscribe<SignalHeroUpgraded>(SignalHeroUpgraded);
		signalBus.Subscribe<SignalHeroEquipmentChanged>(SignalHeroEquipmentChanged);
	}

	private void SignalCurrencyChanged()
	{
		if (_uiService.IsPanelOpen<PlayerHeroInfoPanel>() && _playerCurrentHero != null)
		{
			bool flag = _customHeroService.IsHeroMaxLevel(_playerCurrentHero);
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateAbilitySlotsView(_playerCurrentHero);
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateHeroLevelUpgradeView(!flag);
		}
		if (_uiService.IsPanelOpen<ShopHeroInfoPanel>() && _shopCurrentHeroGoods != null)
		{
			_uiService.GetPanel<ShopHeroInfoPanel>().UpdateShopView(_heroShopService.GetGoodsPrice(_shopCurrentHeroGoods));
		}
	}

	private void SignalHeroAbilityBought()
	{
		if (_uiService.IsPanelOpen<PlayerHeroInfoPanel>() && _playerCurrentHero != null)
		{
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateAbilitySlotsView(_playerCurrentHero);
		}
	}

	private void SignalHeroAbilityUpgraded()
	{
		if (_uiService.IsPanelOpen<PlayerHeroInfoPanel>() && _playerCurrentHero != null)
		{
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateAbilitySlotsView(_playerCurrentHero);
		}
	}

	private void SignalHeroUpgraded()
	{
		if (_uiService.IsPanelOpen<PlayerHeroInfoPanel>() && _playerCurrentHero != null)
		{
			_metaQuestsService.IsHeroOnQuest(_playerCurrentHero);
			bool flag = _customHeroService.IsHeroMaxLevel(_playerCurrentHero);
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateBaseView(_playerCurrentHero);
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateHeroLevelUpgradeView(!flag);
		}
	}

	private void SignalHeroEquipmentChanged()
	{
		if (_uiService.IsPanelOpen<PlayerHeroInfoPanel>() && _playerCurrentHero != null)
		{
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateParamsView(_playerCurrentHero.characteristics);
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateAbilitySlotsView(_playerCurrentHero);
			_uiService.GetPanel<PlayerHeroInfoPanel>().UpdateEquipmentSlotsView(_playerCurrentHero.characteristics);
		}
		if (_uiService.IsPanelOpen<ShopHeroInfoPanel>() && _shopCurrentHeroGoods != null)
		{
			_uiService.GetPanel<ShopHeroInfoPanel>().UpdateParamsView(_shopCurrentHeroGoods.customHero.characteristics);
			_uiService.GetPanel<ShopHeroInfoPanel>().UpdateEquipmentSlotsView(_shopCurrentHeroGoods.customHero.characteristics);
		}
	}

	public void OpenShopHeroInfoPanel(int heroGoodsIndex, PurchaseHeroUIDelegate callback)
	{
		List<HeroShopGoods> list = _heroShopService.GetList();
		if (list.Count != 0)
		{
			OpenShopHeroInfoPanel(list[heroGoodsIndex], callback);
		}
	}

	private void OpenShopHeroInfoPanel(HeroShopGoods heroShopGoods, PurchaseHeroUIDelegate callback)
	{
		_shopCurrentHeroGoods = heroShopGoods;
		_shopPurchaseHeroCallback = callback;
		ShopHeroInfoPanel panel = _uiService.GetPanel<ShopHeroInfoPanel>();
		panel.OnEquipmentSlotButtonClick = Shop_OnEquipmentSlotButtonClick;
		panel.OnAbilitySlotButtonClick = Shop_OnAbilitySlotButtonClick;
		panel.OnGoLeftButtonClick = Shop_OnGoLeftButtonClick;
		panel.OnGoRightButtonClick = Shop_OnGoRightButtonClick;
		panel.OnBuyButtonClick = Shop_OnBuyButtonClick;
		panel.UpdateBaseView(_shopCurrentHeroGoods.customHero);
		panel.UpdateShopView(_heroShopService.GetGoodsPrice(_shopCurrentHeroGoods));
		_uiService.PushPanel<ShopHeroInfoPanel>();
	}

	private void Shop_OnEquipmentSlotButtonClick(int slotViewIndex, GameItemPartId slotPartId)
	{
		if (slotPartId != GameItemPartId.legs && slotPartId != GameItemPartId.hands)
		{
			HeroEquipmentSlot heroEquipmentSlot = _shopCurrentHeroGoods.customHero.characteristics.equipmentSlots.First((HeroEquipmentSlot x) => x.partId == slotPartId);
			if (!string.IsNullOrEmpty(heroEquipmentSlot.itemUUID))
			{
				GameItemEquipment rightItem = new GameItemEquipment
				{
					itemId = heroEquipmentSlot.itemUUID,
					uuid = heroEquipmentSlot.itemUUID,
					quantity = 1
				};
				_uiService.GetPanel<EquipmentInfoPanel>().Init(null, rightItem, putOnButtonEnabled: false, takeOffButtonEnabled: false, addButtonEnabled: false, removeButtonEnabled: false, changeButtonEnabled: false, getButtonEnabled: false, closePanelButtonEnabled: true);
				_uiService.PushPanel<EquipmentInfoPanel>();
			}
		}
	}

	private void Shop_OnAbilitySlotButtonClick(int slotIndex)
	{
		List<HeroAbilityInfo> allInfo = _heroAbilityService.GetAllInfo(_shopCurrentHeroGoods.customHero.characteristics.heroClass, anyClassInclude: false);
		HeroAbilitySlot heroAbilitySlot = _shopCurrentHeroGoods.customHero.characteristics.abilitySlots[slotIndex];
		HeroAbility ability = heroAbilitySlot.ability ?? _heroAbilityService.GetNewHeroAbility(allInfo[slotIndex].Id);
		_uiService.GetPanel<SkillInfoPanel>().SetData(_shopCurrentHeroGoods.customHero, heroAbilitySlot, ability, 1, justForInfo: true);
		_uiService.PushPanel<SkillInfoPanel>();
	}

	private void Shop_OnGoLeftButtonClick()
	{
		List<HeroShopGoods> list = new List<HeroShopGoods>(_heroShopService.GetList());
		list.RemoveAll((HeroShopGoods x) => x.hired);
		int num = list.FindIndex((HeroShopGoods x) => x.uuid == _shopCurrentHeroGoods.uuid) - 1;
		if (num < 0)
		{
			num = list.Count - 1;
		}
		_shopCurrentHeroGoods = list[num];
		ShopHeroInfoPanel panel = _uiService.GetPanel<ShopHeroInfoPanel>();
		panel.UpdateBaseView(_shopCurrentHeroGoods.customHero);
		panel.UpdateShopView(_heroShopService.GetGoodsPrice(_shopCurrentHeroGoods));
	}

	private void Shop_OnGoRightButtonClick()
	{
		List<HeroShopGoods> list = new List<HeroShopGoods>(_heroShopService.GetList());
		list.RemoveAll((HeroShopGoods x) => x.hired);
		int num = list.FindIndex((HeroShopGoods x) => x.uuid == _shopCurrentHeroGoods.uuid) + 1;
		if (num >= list.Count)
		{
			num = 0;
		}
		_shopCurrentHeroGoods = list[num];
		ShopHeroInfoPanel panel = _uiService.GetPanel<ShopHeroInfoPanel>();
		panel.UpdateBaseView(_shopCurrentHeroGoods.customHero);
		panel.UpdateShopView(_heroShopService.GetGoodsPrice(_shopCurrentHeroGoods));
	}

	private async void Shop_OnBuyButtonClick()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		await Task.Delay(500);
		int goodsIndex = _heroShopService.GetList().FindIndex((HeroShopGoods x) => x.uuid == _shopCurrentHeroGoods.uuid);
		var (buyCustomHeroResultType, hero) = await _heroShopService.BuyCustomHero(goodsIndex);
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		switch (buyCustomHeroResultType)
		{
		case BuyCustomHeroResultType.NotEnoughEmptySlots:
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localizationManager.GetText("msg_error_no_empty_slots"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
			break;
		case BuyCustomHeroResultType.NotEnoughCurrenciesCoins:
			_uiService.GetPanel<MessagePanel>().SetMessageText(_localizationManager.GetText("msg_error_no_coins"));
			_uiService.OpenPanelBypassStack<MessagePanel>();
			break;
		case BuyCustomHeroResultType.NotEnoughCurrenciesGems:
			_uiService.OpenPanelBypassStack<FastGemsShopPanel>();
			break;
		case BuyCustomHeroResultType.Success:
			if (_shopPurchaseHeroCallback != null)
			{
				_shopPurchaseHeroCallback(hero);
				break;
			}
			_uiService.GetPanel<HeroTeamPanel>().UpdateView(forceUpdate: true);
			_uiService.PopPanel();
			_uiService.HidePanelBypassStack<HeroShopPanel>();
			break;
		}
	}

	public void OpenPlayerCustomHeroesPanel(string heroUUID)
	{
		List<CustomHero> list = new List<CustomHero>(_customHeroService.GetList());
		list.RemoveAll((CustomHero x) => _metaQuestsService.IsHeroOnQuest(x));
		list.Sort(_customHeroComparer);
		list.Reverse();
		if (list.Count != 0)
		{
			int num = list.FindIndex((CustomHero x) => x.uuid == heroUUID);
			if (num < 0)
			{
				num = 0;
			}
			OpenPlayerCustomHeroesPanel(list[num]);
		}
	}

	private void OpenPlayerCustomHeroesPanel(CustomHero customHero)
	{
		_playerCurrentHero = customHero;
		bool flag = _customHeroService.IsHeroMaxLevel(customHero);
		_metaQuestsService.IsHeroOnQuest(customHero);
		PlayerHeroInfoPanel panel = _uiService.GetPanel<PlayerHeroInfoPanel>();
		panel.OnGoLeftButtonClick = Player_OnGoLeftButtonClick;
		panel.OnGoRightButtonClick = Player_OnGoRightButtonClick;
		panel.OnAbilitySlotButtonClick = Player_OnAbilitySlotButtonClick;
		panel.OnEquipmentSlotButtonClick = Player_OnEquipmentSlotButtonClick;
		panel.OnUpgradeButtonClick = Player_OnUpgradeButtonClick;
		panel.OnFireButtonClick = Player_OnFireButtonClick;
		panel.UpdateBaseView(_playerCurrentHero);
		panel.UpdateHeroLevelUpgradeView(!flag);
		_uiService.PushPanel<PlayerHeroInfoPanel>();
	}

	private void Player_OnGoLeftButtonClick()
	{
		List<CustomHero> list = new List<CustomHero>(_customHeroService.GetList());
		list.RemoveAll((CustomHero x) => _metaQuestsService.IsHeroOnQuest(x));
		list.Sort(_customHeroComparer);
		list.Reverse();
		int num = list.FindIndex((CustomHero x) => x.uuid == _playerCurrentHero.uuid) - 1;
		if (num < 0)
		{
			num = list.Count - 1;
		}
		_playerCurrentHero = list[num];
		bool flag = _customHeroService.IsHeroMaxLevel(_playerCurrentHero);
		_metaQuestsService.IsHeroOnQuest(_playerCurrentHero);
		PlayerHeroInfoPanel panel = _uiService.GetPanel<PlayerHeroInfoPanel>();
		panel.UpdateBaseView(_playerCurrentHero);
		panel.UpdateHeroLevelUpgradeView(!flag);
	}

	private void Player_OnGoRightButtonClick()
	{
		List<CustomHero> list = new List<CustomHero>(_customHeroService.GetList());
		list.RemoveAll((CustomHero x) => _metaQuestsService.IsHeroOnQuest(x));
		list.Sort(_customHeroComparer);
		list.Reverse();
		int num = list.FindIndex((CustomHero x) => x.uuid == _playerCurrentHero.uuid) + 1;
		if (num >= list.Count)
		{
			num = 0;
		}
		_playerCurrentHero = list[num];
		bool flag = _customHeroService.IsHeroMaxLevel(_playerCurrentHero);
		_metaQuestsService.IsHeroOnQuest(_playerCurrentHero);
		PlayerHeroInfoPanel panel = _uiService.GetPanel<PlayerHeroInfoPanel>();
		panel.UpdateBaseView(_playerCurrentHero);
		panel.UpdateHeroLevelUpgradeView(!flag);
	}

	private void Player_OnAbilitySlotButtonClick(int slotIndex)
	{
		List<HeroAbilityInfo> allInfo = _heroAbilityService.GetAllInfo(_playerCurrentHero.characteristics.heroClass, anyClassInclude: false);
		HeroAbilitySlot heroAbilitySlot = _playerCurrentHero.characteristics.abilitySlots[slotIndex];
		HeroAbility ability = heroAbilitySlot.ability ?? _heroAbilityService.GetNewHeroAbility(allInfo[slotIndex].Id);
		_uiService.GetPanel<SkillInfoPanel>().SetData(_playerCurrentHero, heroAbilitySlot, ability, 1, justForInfo: false);
		_uiService.PushPanel<SkillInfoPanel>();
	}

	private void Player_OnEquipmentSlotButtonClick(int slotViewIndex, GameItemPartId slotPartId)
	{
		if (slotPartId == GameItemPartId.legs || slotPartId == GameItemPartId.hands)
		{
			return;
		}
		HeroEquipmentSlot slot = _playerCurrentHero.characteristics.equipmentSlots.First((HeroEquipmentSlot x) => x.partId == slotPartId);
		if (string.IsNullOrEmpty(slot.itemUUID))
		{
			_uiService.GetPanel<ChangeEquipmentStorePanel>().Init(_playerCurrentHero, slot);
			_uiService.PushPanel<ChangeEquipmentStorePanel>();
			return;
		}
		GameItemEquipment rightItem = (GameItemEquipment)_metaGameHelper.GetItems()[slot.itemUUID];
		EquipmentInfoPanel panel = _uiService.GetPanel<EquipmentInfoPanel>();
		panel.OnPutOnButtonClick = (GameItemEquipment newItem) =>
		{
			int slotIndex = MiscExtensions.IndexOf(_playerCurrentHero.characteristics.equipmentSlots, slot);
			_heroEquipmentService.ChangeEquipment(_playerCurrentHero, slotIndex, newItem);
			_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
		};
		panel.OnTakeOffButtonClick = () =>
		{
			int slotIndex = MiscExtensions.IndexOf(_playerCurrentHero.characteristics.equipmentSlots, slot);
			_heroEquipmentService.RemoveEquipment(_playerCurrentHero, slotIndex);
			_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
		};
		panel.OnChangeButtonClick = (GameItemEquipment newItem) =>
		{
			_uiService.GetPanel<ChangeEquipmentStorePanel>().Init(_playerCurrentHero, slot);
			_uiService.PushPanel<ChangeEquipmentStorePanel>();
			_uiService.HidePanelBypassStack<EquipmentInfoPanel>();
		};
		panel.Init(null, rightItem, putOnButtonEnabled: false, takeOffButtonEnabled: true, addButtonEnabled: false, removeButtonEnabled: false, changeButtonEnabled: true, getButtonEnabled: false, closePanelButtonEnabled: true);
		_uiService.PushPanel<EquipmentInfoPanel>();
	}

	private void Player_OnUpgradeButtonClick()
	{
		_uiService.GetPanel<HeroLevelPanel>().SetData(_playerCurrentHero, 1);
		_uiService.PushPanel<HeroLevelPanel>();
	}

	private async void Player_OnFireButtonClick()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		await Task.Delay(500);
		List<CustomHero> list = _customHeroService.GetList();
		int num = list.FindIndex((CustomHero x) => x.uuid == _playerCurrentHero.uuid);
		_customHeroService.FireHero(num);
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (list.Count <= 0)
		{
			_uiService.PopPanel();
			return;
		}
		if (num >= list.Count)
		{
			num = 0;
		}
		_playerCurrentHero = list[num];
		bool flag = _customHeroService.IsHeroMaxLevel(_playerCurrentHero);
		_metaQuestsService.IsHeroOnQuest(_playerCurrentHero);
		PlayerHeroInfoPanel panel = _uiService.GetPanel<PlayerHeroInfoPanel>();
		panel.UpdateBaseView(_playerCurrentHero);
		panel.UpdateHeroLevelUpgradeView(!flag);
	}

	public void OpenQuestCustomHeroesPanel(MetaQuest metaQuest, int requirementIndex, int heroIndex, SelectHeroUIDelegate callback)
	{
		throw new DeprecatedException();
	}

	private void OpenQuestCustomHeroesPanel(MetaQuest metaQuest, int requirementIndex, CustomHero customHero, SelectHeroUIDelegate callback)
	{
		throw new DeprecatedException();
	}

	private void Quest_OnGoLeftButtonClick()
	{
		throw new DeprecatedException();
	}

	private void Quest_OnGoRightButtonClick()
	{
		throw new DeprecatedException();
	}

	private void Quest_OnAbilitySlotButtonClick(int slotIndex)
	{
		throw new DeprecatedException();
	}

	private void Quest_OnUpgradeButtonClick()
	{
		throw new DeprecatedException();
	}

	private void Quest_OnSendToQuestButtonClick()
	{
		throw new DeprecatedException();
	}
}
