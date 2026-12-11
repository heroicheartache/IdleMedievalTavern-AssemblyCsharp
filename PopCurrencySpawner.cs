using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class PopCurrencySpawner : MonoBehaviour
{
	[SerializeField]
	private UIEffectsLayer uiEffectsLayer;

	[SerializeField]
	private Transform ratingVFXTarget;

	[SerializeField]
	private Transform energyVFXTarget;

	[SerializeField]
	private Transform coinsVFXTarget;

	[SerializeField]
	private Transform gemsVFXTarget;

	[SerializeField]
	private Transform skillScrollsVFXTarget;

	[SerializeField]
	private Transform heroScrollsVFXTarget;

	[SerializeField]
	private Sprite ratingIcon;

	[SerializeField]
	private Sprite energyIcon;

	[SerializeField]
	private Sprite coinsIcon;

	[SerializeField]
	private Sprite gemsIcon;

	[SerializeField]
	private Sprite skillsScrollsIcon;

	[SerializeField]
	private Sprite heroScrollsIcon;

	private PopCurrencyParticles.MemoryPool _popCurrencyParticlesPool;

	private SignalBus _signalBus;

	[Inject]
	public void Construct(PopCurrencyParticles.MemoryPool popCurrencyParticlesPool, SignalBus signalBus)
	{
		_popCurrencyParticlesPool = popCurrencyParticlesPool;
		_signalBus = signalBus;
		_signalBus.Subscribe<SignalTavernTaskClaimed>(SignalTavernTaskClaimed);
		_signalBus.Subscribe<SignalMetaQuestClaimed>(SignalMetaQuestClaimed);
	}

	private void SignalTavernTaskClaimed(SignalTavernTaskClaimed args)
	{
		List<(CurrencyType, BigInteger)> list = new List<(CurrencyType, BigInteger)>();
		if (args.RewardCoins > 0L)
		{
			list.Add((CurrencyType.Coins, args.RewardCoins));
		}
		if (args.RewardGems > 0L)
		{
			list.Add((CurrencyType.Gems, args.RewardGems));
		}
		if (list.Count > 0)
		{
			CreateEffect(list[0].Item1);
		}
	}

	private void SignalMetaQuestClaimed(SignalMetaQuestClaimed args)
	{
		foreach (var reward in args.Rewards)
		{
			if (reward.Item1 == CurrencyType.Coins)
			{
				CreateEffect(CurrencyType.Coins);
				break;
			}
			if (reward.Item1 == CurrencyType.Gems)
			{
				CreateEffect(CurrencyType.Gems);
				break;
			}
		}
	}

	public void CreateEffect(CurrencyType currencyType)
	{
		Transform target = currencyType switch
		{
			CurrencyType.Rating => ratingVFXTarget, 
			CurrencyType.Energy => energyVFXTarget, 
			CurrencyType.Coins => coinsVFXTarget, 
			CurrencyType.Gems => gemsVFXTarget, 
			CurrencyType.SkillScrolls => skillScrollsVFXTarget, 
			CurrencyType.HeroScrolls => heroScrollsVFXTarget, 
			_ => null, 
		};
		Sprite icon = currencyType switch
		{
			CurrencyType.Rating => ratingIcon, 
			CurrencyType.Energy => energyIcon, 
			CurrencyType.Coins => coinsIcon, 
			CurrencyType.Gems => gemsIcon, 
			CurrencyType.SkillScrolls => skillsScrollsIcon, 
			CurrencyType.HeroScrolls => heroScrollsIcon, 
			_ => null, 
		};
		PopCurrencyParticles popCurrencyParticles = _popCurrencyParticlesPool.Spawn();
		popCurrencyParticles.SetIcon(icon);
		StartCoroutine(PlayPopCurrencyParticles(popCurrencyParticles, target));
	}

	private IEnumerator PlayPopCurrencyParticles(PopCurrencyParticles popCurrencyParticles, Transform target)
	{
		yield return popCurrencyParticles.Play(uiEffectsLayer, target.transform.position);
		_popCurrencyParticlesPool.Despawn(popCurrencyParticles);
	}
}
