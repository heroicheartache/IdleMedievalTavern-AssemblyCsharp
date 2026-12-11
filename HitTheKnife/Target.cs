using System;
using System.Collections;
using UnityEngine;
using Zenject;

namespace HitTheKnife;

[RequireComponent(typeof(SpriteRenderer))]
public class Target : MonoBehaviour
{
	[SerializeField]
	private AnimationCurve speedCurve;

	[SerializeField]
	private AnimationCurve startAnimationCurve;

	[SerializeField]
	private ExplosiveTarget explosiveTarget;

	[SerializeField]
	private float speed = 100f;

	private SpriteRenderer parentImage;

	private Vector3 rotation = Vector3.zero;

	private AudioWrapper audioWrapper;

	private SignalBus signalBus;

	private float time;

	private float maxTime;

	private float animationTime;

	private float minimalTargetSize = 0.001f;

	private float delayLoseAnimation = 0.3f;

	[field: SerializeField]
	public int Lives { get; private set; }

	public static TargetState currentState { get; private set; }

	public event Action NextMiniLevel;

	public void Construct(AudioWrapper _audioWrapper, SignalBus _signalBus)
	{
		audioWrapper = _audioWrapper;
		signalBus = _signalBus;
	}

	private void Start()
	{
		maxTime = speedCurve.keys[speedCurve.keys.Length - 1].time;
		animationTime = startAnimationCurve.keys[startAnimationCurve.keys.Length - 1].time;
		parentImage = GetComponent<SpriteRenderer>();
		StartCoroutine(CreateAnimation());
	}

	private void Update()
	{
		float num = speedCurve.Evaluate(time);
		time += Time.deltaTime;
		if (time >= maxTime)
		{
			time -= maxTime;
		}
		rotation = gameObject.transform.eulerAngles;
		rotation.z += Time.deltaTime * num * speed;
		gameObject.transform.eulerAngles = rotation;
	}

	public void TakeDamage(ref Knife knife)
	{
		knife = null;
		Lives--;
		signalBus.Fire<SignalRemoveKnifeToPanel>();
		if (Lives <= 0)
		{
			audioWrapper.PlaySfx("target_broken", is3D: false);
			DieTarget();
			NextMiniLevel?.Invoke();
		}
	}

	private void DieTarget()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			if (transform.GetChild(i).TryGetComponent<Knife>(out var component))
			{
				component.transform.parent = null;
				component.KnifeHit();
			}
		}
		UnityEngine.Object.Instantiate(explosiveTarget, transform.position, transform.rotation, null);
		currentState = TargetState.Destroy;
		UnityEngine.Object.Destroy(gameObject);
	}

	private IEnumerator CreateAnimation()
	{
		if (currentState == TargetState.Destroy)
		{
			transform.localScale = new Vector3(minimalTargetSize, minimalTargetSize, minimalTargetSize);
			yield return new WaitForSecondsRealtime(0.5f);
			currentState = TargetState.Spawning;
		}
		float times = 0f;
		while (animationTime >= times)
		{
			times += Time.deltaTime;
			TweenScale.Begin(gameObject, times, new Vector3(startAnimationCurve.Evaluate(times), startAnimationCurve.Evaluate(times), startAnimationCurve.Evaluate(times)));
			yield return new WaitForSecondsRealtime(Time.deltaTime);
		}
		currentState = TargetState.Redy;
		yield return null;
	}

	public void NextLevelState()
	{
		currentState = TargetState.Redy;
	}

	public IEnumerator LoseAnimation()
	{
		yield return new WaitForSecondsRealtime(delayLoseAnimation);
		parentImage.color = Color.clear;
		for (int i = 0; i < transform.childCount; i++)
		{
			TweenSpriteAlpha.Begin(transform.GetChild(i).gameObject, 0.3f, 0f);
		}
		UnityEngine.Object.Destroy(gameObject);
	}
}
