using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class FreeGemsPanel : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _timeText;

	[SerializeField]
	private GameObject _panelTime;

	[SerializeField]
	private Button _claimButton;

	private ShopService _shopService;

	private SignalBus _signalBus;

	private PurchaseManager _purchaseManager;

	private UIService _uiService;

	private MetaGameHelper _metaGameHelper;

	private PopCurrencySpawner _popCurrencySpawner;

	private PopItemSpawner _popItemSpawner;

	private GameSave _gameSave;

	[Inject]
	public void Construct(ShopService shopService, SignalBus signalBus, PurchaseManager purchaseManager, UIService uIService, MetaGameHelper metaGameHelper, PopCurrencySpawner popCurrencySpawner, PopItemSpawner popItemSpawner, GameSave gameSave)
	{
		_shopService = shopService;
		_signalBus = signalBus;
		_purchaseManager = purchaseManager;
		_uiService = uIService;
		_metaGameHelper = metaGameHelper;
		_popCurrencySpawner = popCurrencySpawner;
		_popItemSpawner = popItemSpawner;
		_gameSave = gameSave;
		_signalBus.Subscribe<SignalClaimFreeGemes>(ShowClaimButton);
	}

	private void OnEnable()
	{
		_panelTime.SetActive(!_gameSave.ShopContext.TimePanelIsOpened);
		_claimButton.onClick.AddListener(Claim);
	}

	private void ShowClaimButton(SignalClaimFreeGemes signalClaimFreeGemes)
	{
		_panelTime.gameObject.SetActive(!_gameSave.ShopContext.TimePanelIsOpened);
	}

	private void Claim()
	{
		_uiService.OpenPanelBypassStack<SpinnerPanel>();
		_purchaseManager.OnPurchasingVirtualGoodsFinished += OnPurchasingVirtualGoodsFinished;
		_purchaseManager.Purchase(PurchaseManager.VirtualGoods.FreeGems);
	}

	private async void OnPurchasingVirtualGoodsFinished(PurchaseManager.VirtualGoods value, bool isSuccess)
	{
		await Task.Delay(500);
		_purchaseManager.OnPurchasingVirtualGoodsFinished -= OnPurchasingVirtualGoodsFinished;
		_uiService.HidePanelBypassStack<SpinnerPanel>();
		if (isSuccess)
		{
			Dictionary<CurrencyType, BigInteger> reward = new Dictionary<CurrencyType, BigInteger>();
			PricesAndRewards.GetReward(value, ref reward);
			_metaGameHelper.AddCurrencies(reward.Select((KeyValuePair<CurrencyType, BigInteger> x) => (Key: x.Key, Value: x.Value)).ToList());
			_popCurrencySpawner.CreateEffect(CurrencyType.Gems);
			_popItemSpawner.CreatePopCurrency2D(CurrencyType.Gems, UnityEngine.Vector2.zero, $"+{(int)reward[CurrencyType.Gems]}");
			_panelTime.SetActive(value: false);
			_gameSave.ShopContext.TimePanelIsOpened = false;
			_signalBus.Fire(new SignalClaimFreeGemes());
			_signalBus.Fire(new SignalEnableNotificationDot(state: false, NotificationDotType.ShopButton));
		}
	}

	private void Update()
	{
		_timeText.text = _shopService.GetTimeToReload();
	}

	private void OnDisable()
	{
		_claimButton.onClick.RemoveAllListeners();
	}
}
