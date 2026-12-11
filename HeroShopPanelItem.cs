using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroShopPanelItem : MonoBehaviour
{
	public delegate void OnItemClickDelegate(HeroShopPanelItem item);

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image classImage;

	[SerializeField]
	private Image tavernAbilityImage;

	[SerializeField]
	private RawImage heroPreviewImage;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private TextMeshProUGUI powerText;

	[SerializeField]
	private GameObject coinsCostBlock;

	[SerializeField]
	private TextMeshProUGUI coinsCostEnoughText;

	[SerializeField]
	private TextMeshProUGUI coinsCostNotEnoughText;

	[SerializeField]
	private GameObject gemsCostBlock;

	[SerializeField]
	private TextMeshProUGUI gemsCostEnoughText;

	[SerializeField]
	private TextMeshProUGUI gemsCostNotEnoughText;

	[SerializeField]
	private GameObject costPanel;

	[SerializeField]
	private GameObject hiredBlocker;

	[SerializeField]
	private TextMeshProUGUI hiredText;

	[SerializeField]
	private GameObject disabledCostImage;

	[SerializeField]
	private Image enabledCostImage;

	private ResourceLoader _resourceLoader;

	private HeroNamesService _heroNamesService;

	private HeroAvatarService _heroAvatarService;

	private CustomHeroService _customHeroService;

	private HeroShopService _heroShopService;

	private MetaGameHelper _metaGameHelper;

	private GameSave _gameSave;

	private LocalizationManager _localizationManager;

	public HeroShopGoods Goods { get; private set; }

	public event OnItemClickDelegate OnHeroTeamPanelPlayerHeroItemClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonClick);
	}

	public void SetResourceLoader(ResourceLoader resourceLoader)
	{
		_resourceLoader = resourceLoader;
	}

	public void SetHeroNamesService(HeroNamesService heroNamesService)
	{
		_heroNamesService = heroNamesService;
	}

	public void SetHeroAvatarService(HeroAvatarService heroAvatarService)
	{
		_heroAvatarService = heroAvatarService;
	}

	public void SetCustomHeroService(CustomHeroService customHeroService)
	{
		_customHeroService = customHeroService;
	}

	public void SetGameSavingSystem(GameSave gameSave)
	{
		_gameSave = gameSave;
	}

	public void SetHeroShopService(HeroShopService heroShopService)
	{
		_heroShopService = heroShopService;
	}

	public void SetMetaGameHelper(MetaGameHelper metaGameHelper)
	{
		_metaGameHelper = metaGameHelper;
	}

	public void SetLocalizationManaher(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;
	}

	public void SetData(HeroShopGoods goods)
	{
		Goods = goods;
	}

	public void UpdateView()
	{
		CustomHero customHero = Goods.customHero;
		CustomHeroCharacteristics characteristics = customHero.characteristics;
		classImage.sprite = _resourceLoader.GetHeroClassIconSprite(characteristics.heroClass);
		tavernAbilityImage.sprite = _resourceLoader.GetHeroTavernAbilitySprite(characteristics.tavernAbility);
		nameText.text = _heroNamesService.GetLocalizedHeroName(characteristics.nameIndex, characteristics.gender);
		UpdatePreview(customHero);
		UpdateParams(characteristics);
		UpdateCostView(Goods);
		costPanel.SetActive(!Goods.hired);
		hiredText.text = _localizationManager.GetText("lbl_hired");
		hiredBlocker.SetActive(Goods.hired);
	}

	public void UpdatePreview(CustomHero customHero)
	{
		heroPreviewImage.texture = _heroAvatarService.GetAvatar(customHero);
	}

	public void UpdateParams(CustomHeroCharacteristics characteristics)
	{
		levelText.text = characteristics.level.ToString();
		powerText.text = _customHeroService.GetFinalHeroPower(characteristics.equipmentSlots, characteristics.basePower, characteristics.level).ToString();
	}

	public void UpdateCostView(HeroShopGoods goods)
	{
		List<(CurrencyType, BigInteger)> goodsPrice = _heroShopService.GetGoodsPrice(goods);
		BigInteger item = goodsPrice.FirstOrDefault(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Coins).Item2;
		BigInteger item2 = goodsPrice.FirstOrDefault(((CurrencyType, BigInteger) x) => x.Item1 == CurrencyType.Gems).Item2;
		coinsCostBlock.SetActive(value: false);
		gemsCostBlock.SetActive(value: false);
		if (item > 0L)
		{
			coinsCostBlock.SetActive(value: true);
			coinsCostEnoughText.text = item.Format();
			coinsCostNotEnoughText.text = item.Format();
			coinsCostEnoughText.gameObject.SetActive(_metaGameHelper.IsEnoughCurrencies(goodsPrice));
			coinsCostNotEnoughText.gameObject.SetActive(!_metaGameHelper.IsEnoughCurrencies(goodsPrice));
			enabledCostImage.enabled = _metaGameHelper.IsEnoughCurrencies(goodsPrice);
			disabledCostImage.SetActive(!_metaGameHelper.IsEnoughCurrencies(goodsPrice));
		}
		else if (item2 > 0L)
		{
			gemsCostBlock.SetActive(value: true);
			gemsCostEnoughText.text = item2.Format();
			gemsCostNotEnoughText.text = item2.Format();
			gemsCostEnoughText.gameObject.SetActive(value: true);
			gemsCostNotEnoughText.gameObject.SetActive(value: false);
			enabledCostImage.enabled = true;
			disabledCostImage.SetActive(value: false);
		}
	}

	private void OnButtonClick()
	{
		OnHeroTeamPanelPlayerHeroItemClick?.Invoke(this);
	}
}
