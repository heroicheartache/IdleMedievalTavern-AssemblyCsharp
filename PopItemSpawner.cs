using System.Collections;
using UnityEngine;
using Zenject;

public class PopItemSpawner : MonoBehaviour
{
	[SerializeField]
	private Sprite ratingIcon;

	[SerializeField]
	private Sprite energyIcon;

	[SerializeField]
	private Sprite coinsIcon;

	[SerializeField]
	private Sprite gemsIcon;

	[SerializeField]
	private Sprite scrollSkillsIcon;

	[SerializeField]
	private Sprite scrollHeroIcon;

	[SerializeField]
	private UIEffectsLayer defaultEffectsLayer;

	private PopItem.MemoryPool _popItemMemoryPool;

	private PopItem2D.MemoryPool _popItemMemoryPool2D;

	private AudioWrapper _audioWrapper;

	private SignalBus _signalBus;

	[Inject]
	public void Construct(PopItem.MemoryPool popItemMemoryPool, PopItem2D.MemoryPool popItemMemoryPool2D, AudioWrapper audioWrapper, SignalBus signalBus)
	{
		_popItemMemoryPool = popItemMemoryPool;
		_popItemMemoryPool2D = popItemMemoryPool2D;
		_audioWrapper = audioWrapper;
		_signalBus = signalBus;
		_signalBus.Subscribe<SignalCoinsEarnedFromCustomer>(OnCoinsEarnedFromCustomer);
	}

	private void OnCoinsEarnedFromCustomer(SignalCoinsEarnedFromCustomer args)
	{
		CreatePopCurrency3D(CurrencyType.Coins, args.WorldPosition, args.Quantity.Format() ?? "");
		_audioWrapper.PlaySfx("money_collected", is3D: true, 2f, 1f, args.WorldPosition);
	}

	public void CreatePopCurrency3D(CurrencyType currencyType, Vector3 position, string valueText)
	{
		Sprite icon = currencyType switch
		{
			CurrencyType.Rating => ratingIcon, 
			CurrencyType.Energy => energyIcon, 
			CurrencyType.Coins => coinsIcon, 
			CurrencyType.Gems => gemsIcon, 
			CurrencyType.SkillScrolls => scrollSkillsIcon, 
			CurrencyType.HeroScrolls => scrollHeroIcon, 
			_ => null, 
		};
		PopItem popItem = _popItemMemoryPool.Spawn();
		popItem.transform.position = position;
		popItem.SetIcon(icon);
		popItem.SetText(valueText);
		StartCoroutine(RunPopItem(popItem));
	}

	public void CreatePopCurrency2D(CurrencyType currencyType, Vector2 anchoredPosition, string valueText)
	{
		Sprite icon = currencyType switch
		{
			CurrencyType.Rating => ratingIcon, 
			CurrencyType.Energy => energyIcon, 
			CurrencyType.Coins => coinsIcon, 
			CurrencyType.Gems => gemsIcon, 
			CurrencyType.SkillScrolls => scrollSkillsIcon, 
			CurrencyType.HeroScrolls => scrollHeroIcon, 
			_ => null, 
		};
		PopItem2D popItem2D = _popItemMemoryPool2D.Spawn();
		popItem2D.GetComponent<RectTransform>().SetParent(defaultEffectsLayer.transform);
		popItem2D.GetComponent<RectTransform>().localScale = Vector3.one;
		popItem2D.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
		popItem2D.SetIcon(icon);
		popItem2D.SetText(valueText);
		StartCoroutine(RunPopItem2D(popItem2D));
	}

	private IEnumerator RunPopItem(PopItem popItem)
	{
		yield return popItem.Run();
		_popItemMemoryPool.Despawn(popItem);
	}

	private IEnumerator RunPopItem2D(PopItem2D popItem)
	{
		yield return popItem.Run();
		_popItemMemoryPool2D.Despawn(popItem);
	}
}
