using System.Numerics;
using TMPro;
using UnityEngine;
using Zenject;

public class RoomSellSticker : MonoBehaviour
{
	[SerializeField]
	private TextMeshPro titleText;

	[SerializeField]
	private TextMeshPro[] coinValues;

	[SerializeField]
	private TextMeshPro ratingValue;

	[SerializeField]
	private TextMeshPro ratingAddValue;

	[SerializeField]
	private GameObject stickerEnabled;

	[SerializeField]
	private GameObject stickerDisabled;

	[SerializeField]
	private GameObject coinsCost;

	[SerializeField]
	private GameObject coinsCostNotEnough;

	[SerializeField]
	private GameObject ratingCost;

	[SerializeField]
	private GameObject ratingAdd;

	private SignalBus _signalBus;

	private MetaGameHelper _metaGameHelper;

	private LocalizationManager _localizationManager;

	private BigInteger _coinsCost;

	private BigInteger _ratingCost;

	private BigInteger _ratingAdd;

	private string _titleKey;

	[Inject]
	public void Construct(SignalBus signalBus, MetaGameHelper metaGameHelper, LocalizationManager localizationManager)
	{
		_signalBus = signalBus;
		_metaGameHelper = metaGameHelper;
		_localizationManager = localizationManager;
		_localizationManager.OnLocalizationLoad += OnLocalizationLoad;
		_signalBus.Subscribe<ISignalCoinsChanged>(OnCoinsChanged);
		_signalBus.Subscribe<ISignalRatingChanged>(OnRatingChanged);
	}

	private void OnLocalizationLoad(string language)
	{
		UpdateTitle();
	}

	public void Init(BigInteger coinsCost, BigInteger ratingCost, BigInteger ratingAdd, string titleKey)
	{
		_coinsCost = coinsCost;
		_ratingCost = ratingCost;
		_ratingAdd = ratingAdd;
		_titleKey = titleKey;
		UpdateTitle();
		TextMeshPro[] array = coinValues;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = _coinsCost.Format();
		}
		ratingValue.text = _ratingCost.Format();
		ratingAddValue.text = _ratingAdd.Format("+");
		UpdateSticker();
	}

	public bool Buy()
	{
		if (_metaGameHelper.GetRating() >= _ratingCost && _metaGameHelper.GetCoins() >= _coinsCost)
		{
			_metaGameHelper.AddCoins(-_coinsCost);
			_metaGameHelper.AddRating(_ratingAdd);
			return true;
		}
		return false;
	}

	private void UpdateTitle()
	{
		titleText.text = _localizationManager.GetText(_titleKey);
	}

	private void UpdateSticker()
	{
		stickerEnabled.SetActive(_metaGameHelper.GetRating() >= _ratingCost && _metaGameHelper.GetCoins() >= _coinsCost);
		stickerDisabled.SetActive(_metaGameHelper.GetRating() < _ratingCost || _metaGameHelper.GetCoins() < _coinsCost);
		coinsCost.SetActive(_metaGameHelper.GetRating() >= _ratingCost && _metaGameHelper.GetCoins() >= _coinsCost);
		ratingAdd.SetActive(_metaGameHelper.GetRating() >= _ratingCost && _metaGameHelper.GetCoins() >= _coinsCost);
		coinsCostNotEnough.SetActive(_metaGameHelper.GetRating() >= _ratingCost && _metaGameHelper.GetCoins() < _coinsCost);
		ratingCost.SetActive(_metaGameHelper.GetRating() < _ratingCost);
	}

	private void OnCoinsChanged()
	{
		UpdateSticker();
	}

	private void OnRatingChanged()
	{
		UpdateSticker();
	}
}
