using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class RoomPanelBuyBlock : MonoBehaviour
{
	public delegate void OnBuyClickDelegate(RoomPanelBuyBlock buyBlock);

	[SerializeField]
	private Button newButton;

	[SerializeField]
	private Button buyButton;

	[SerializeField]
	private GameObject[] profitGO;

	[SerializeField]
	private TextMeshProUGUI profitTextGO;

	[SerializeField]
	private GameObject ratingProfitGO;

	[SerializeField]
	private TextMeshProUGUI ratingProfitTextGO;

	[SerializeField]
	private GameObject coinsCostGO;

	[SerializeField]
	private TextMeshProUGUI coinsCostTextEnough;

	[SerializeField]
	private TextMeshProUGUI coinsCostTextNotEnough;

	[SerializeField]
	private GameObject ratingCostGO;

	[SerializeField]
	private TextMeshProUGUI ratingCostTextNotEnough;

	private MetaGameHelper _metaGameHelper;

	private BigInteger _coinsCost;

	private BigInteger _ratingCost;

	public event OnBuyClickDelegate OnBuyClick;

	[Inject]
	public void Construct(MetaGameHelper metaGameHelper)
	{
		_metaGameHelper = metaGameHelper;
	}

	private void Start()
	{
		buyButton.GetComponent<LongPressButton>().onClick.AddListener(HandleBuyButton);
		if (newButton != null)
		{
			newButton.GetComponent<LongPressButton>().onClick.AddListener(HandleBuyButton);
		}
	}

	public void Init(string profitText, string ratingProfitText, BigInteger coinsCost, BigInteger ratingCost, bool isNewButton)
	{
		_coinsCost = coinsCost;
		_ratingCost = ratingCost;
		GameObject[] array = profitGO;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(!string.IsNullOrEmpty(profitText) && !isNewButton);
		}
		profitTextGO.text = profitText;
		ratingProfitGO.SetActive(!string.IsNullOrEmpty(ratingProfitText));
		ratingProfitTextGO.text = ratingProfitText;
		if (newButton != null)
		{
			newButton.gameObject.SetActive(isNewButton);
		}
		UpdateCosts();
	}

	public void UpdateCosts()
	{
		buyButton.interactable = _metaGameHelper.GetCoins() >= _coinsCost && _metaGameHelper.GetRating() >= _ratingCost;
		if (newButton != null)
		{
			newButton.interactable = _metaGameHelper.GetCoins() >= _coinsCost && _metaGameHelper.GetRating() >= _ratingCost;
		}
		coinsCostGO.SetActive(_coinsCost > 0L && _metaGameHelper.GetRating() >= _ratingCost);
		coinsCostTextEnough.text = _coinsCost.Format();
		coinsCostTextEnough.gameObject.SetActive(_metaGameHelper.GetCoins() >= _coinsCost);
		coinsCostTextNotEnough.text = _coinsCost.Format();
		coinsCostTextNotEnough.gameObject.SetActive(_metaGameHelper.GetCoins() < _coinsCost);
		ratingCostGO.SetActive(_ratingCost > 0L && _metaGameHelper.GetRating() < _ratingCost);
		ratingCostTextNotEnough.text = _ratingCost.Format();
		ratingCostTextNotEnough.gameObject.SetActive(_metaGameHelper.GetRating() < _ratingCost);
	}

	private void HandleBuyButton()
	{
		OnBuyClick?.Invoke(this);
	}
}
