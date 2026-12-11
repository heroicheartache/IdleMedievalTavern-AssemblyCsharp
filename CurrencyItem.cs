using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class CurrencyItem : MonoBehaviour
{
	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private TextMeshProUGUI quantityText;

	[SerializeField]
	private Sprite ratingIcon;

	[SerializeField]
	private Sprite energyIcon;

	[SerializeField]
	private Sprite coinsIcon;

	[SerializeField]
	private Sprite gemsIcon;

	private ResourceLoader _resourceLoader;

	[Inject]
	public void Construct(ResourceLoader resourceLoader)
	{
		_resourceLoader = resourceLoader;
	}

	public void Init(CurrencyType type, BigInteger value)
	{
		iconImage.sprite = GetCurrencyIcon(type);
		quantityText.text = value.Format();
	}

	private Sprite GetCurrencyIcon(CurrencyType type)
	{
		return _resourceLoader.GetCurrencySprite(type);
	}
}
