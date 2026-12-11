using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ShopHeroInfoPanel : BaseHeroInfoPanel
{
	public delegate void BuyButtonClickDelegate();

	[SerializeField]
	private Button buyButton;

	[SerializeField]
	private GameObject buyCoinsCostBlock;

	[SerializeField]
	private TextMeshProUGUI buyCoinsCostEnoughText;

	[SerializeField]
	private TextMeshProUGUI buyCoinsCostNotEnoughText;

	[SerializeField]
	private GameObject buyScrollsCostBlock;

	[SerializeField]
	private TextMeshProUGUI buyScrollsCostEnoughText;

	[SerializeField]
	private TextMeshProUGUI buyScrollsCostNotEnoughText;

	[SerializeField]
	private GameObject buyGemsCostBlock;

	[SerializeField]
	private TextMeshProUGUI buyGemsCostEnoughText;

	[SerializeField]
	private TextMeshProUGUI buyGemsCostNotEnoughText;

	private SteamAchievments _steamAchievments;

	public BuyButtonClickDelegate OnBuyButtonClick;

	[Inject]
	private void Construct(SteamAchievments steamAchievments)
	{
		_steamAchievments = steamAchievments;
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalOpenHeroInfoPanelShop>();
		_signalBus.Fire<SignalScrollsCurrenciesShow>();
	}

	public override void Hide()
	{
		base.Hide();
	}

	protected override void SubscribeOptionalCallbacks()
	{
		buyButton.onClick.AddListener(OnButtonBuyClick);
	}

	public void UpdateShopView(List<(CurrencyType, BigInteger)> price)
	{
		BigInteger item = price.FirstOrDefault(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2;
		BigInteger item2 = price.FirstOrDefault(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.HeroScrolls).Item2;
		BigInteger item3 = price.FirstOrDefault(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Gems).Item2;
		buyCoinsCostBlock.SetActive(item > 0L);
		buyScrollsCostBlock.SetActive(item2 > 0L);
		buyGemsCostBlock.SetActive(item3 > 0L);
		buyCoinsCostEnoughText.gameObject.SetActive(_metaGameHelper.GetCoins() >= item);
		buyCoinsCostNotEnoughText.gameObject.SetActive(_metaGameHelper.GetCoins() < item);
		buyCoinsCostEnoughText.text = item.Format();
		buyCoinsCostNotEnoughText.text = item.Format();
		buyScrollsCostEnoughText.gameObject.SetActive(_metaGameHelper.GetHeroScrolls() >= item2);
		buyScrollsCostNotEnoughText.gameObject.SetActive(_metaGameHelper.GetHeroScrolls() < item2);
		buyScrollsCostEnoughText.text = item2.Format();
		buyScrollsCostNotEnoughText.text = item2.Format();
		buyGemsCostEnoughText.gameObject.SetActive(value: true);
		buyGemsCostNotEnoughText.gameObject.SetActive(value: false);
		buyGemsCostEnoughText.text = item3.Format();
		buyGemsCostNotEnoughText.text = item3.Format();
	}

	private void OnButtonBuyClick()
	{
		_steamAchievments.UpdateAchievment("award_hire_hero", 1);
		OnBuyButtonClick?.Invoke();
	}
}
