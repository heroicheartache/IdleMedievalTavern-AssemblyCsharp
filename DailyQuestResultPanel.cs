using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Zenject;

public class DailyQuestResultPanel : MetaQuestRewardPanel
{
	private PopCurrencySpawner _popCurrencySpawner;

	private PurchaseManager _purchaseManager;

	private PopItemSpawner _popItemSpawner;

	private MetaGameHelper _metaGameHelper;

	private SignalBus _signalBus;

	private GameSave _gameSave;

	[Inject]
	public void Construct(PopCurrencySpawner popCurrencySpawner, PurchaseManager purchaseManager, MetaGameHelper metaGameHelper, PopItemSpawner popItemSpawner, SignalBus signalBus, GameSave gameSave)
	{
		_popCurrencySpawner = popCurrencySpawner;
		_purchaseManager = purchaseManager;
		_metaGameHelper = metaGameHelper;
		_popItemSpawner = popItemSpawner;
		_signalBus = signalBus;
		_gameSave = gameSave;
	}

	protected override void OnButtonCloseClick()
	{
		Close();
	}

	protected override void OnButtonClaimClick()
	{
		Close();
	}

	private void Close()
	{
		_gameSave.DailyTask.IsTakeReward = true;
		_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingVirtualGoodsFinished;
		_purchaseManager.Purchase(PurchaseManager.VirtualGoods.DailyGems);
	}

	private void OnPurchasingVirtualGoodsFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnPurchasingVirtualGoodsFinished;
		_uiService.PopPanel();
		if (isSuccess)
		{
			_signalBus.Fire(new SignalEnableNotificationDotDailyTask(state: false));
			Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetReward(value, ref reward);
			_metaGameHelper.AddCurrencies(reward.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_popCurrencySpawner.CreateEffect(CurrencyType.Gems);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.Gems, UnityEngine.Vector2.zero, $"+{(int)reward[CurrencyType.Gems]}");
		}
	}
}
