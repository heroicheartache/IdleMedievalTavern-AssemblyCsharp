using System.Collections;
using UnityEngine;
using Zenject;

namespace HitTheKnife;

public class KnifeIndicatorGroup : UIPanel
{
	[SerializeField]
	private KnifeIndicator[] knifesIndecator;

	[SerializeField]
	private CanvasGroup group;

	[SerializeField]
	private float waitAnimationTime = 0.1f;

	[SerializeField]
	private float AnimationTime = 0.5f;

	private SignalBus signalBus;

	private int currentNubmerKnifes;

	[Inject]
	public void Construct(SignalBus _signalBus)
	{
		signalBus = _signalBus;
	}

	private void Start()
	{
		signalBus.Subscribe<SignalRemoveKnifeToPanel>(UseIndicator);
		group.alpha = 0f;
	}

	public void ShowKnifePanel(Target currentTarget)
	{
		group.alpha = 0f;
		currentNubmerKnifes = currentTarget.Lives;
		for (int i = 0; i < currentNubmerKnifes; i++)
		{
			knifesIndecator[i].ActiveIndicator();
		}
		for (int j = currentNubmerKnifes; j < knifesIndecator.Length; j++)
		{
			knifesIndecator[j].Disable();
		}
	}

	private void UseIndicator()
	{
		currentNubmerKnifes--;
		knifesIndecator[currentNubmerKnifes].Use();
	}

	public void HideGroup()
	{
		new TweenAlpha();
		TweenAlpha.Begin(gameObject, AnimationTime, 0f);
	}

	private void ShowGroup()
	{
		TweenAlpha.Begin(gameObject, AnimationTime, 1f);
	}

	public IEnumerator KnifeIndicationGroupAnimation()
	{
		HideGroup();
		yield return new WaitForSecondsRealtime(waitAnimationTime);
		ShowGroup();
	}
}
