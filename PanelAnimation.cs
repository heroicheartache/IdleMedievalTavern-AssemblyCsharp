using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PanelAnimation : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup shadow;

	[SerializeField]
	private Image winPanel;

	[SerializeField]
	private Image[] buttons;

	[SerializeField]
	private AnimationCurve startAnimationCurve;

	[SerializeField]
	private float speedAnimation = 0.01f;

	[SerializeField]
	private float startDelay;

	private float minimalTargetSize = 0.0001f;

	private float animationTime;

	private void Start()
	{
		animationTime = startAnimationCurve.keys[startAnimationCurve.keys.Length - 1].time;
		gameObject.SetActive(value: false);
	}

	public IEnumerator CreateAnimation()
	{
		shadow.alpha = 0f;
		winPanel.transform.localScale = new Vector3(minimalTargetSize, minimalTargetSize, minimalTargetSize);
		yield return new WaitForSecondsRealtime(startDelay);
		TweenAlpha.Begin(shadow.gameObject, 0.3f, 1f);
		yield return new WaitForSecondsRealtime(0.4f);
		for (float times = 0f; times <= animationTime; times += speedAnimation)
		{
			TweenScale.Begin(winPanel.gameObject, times, new Vector3(startAnimationCurve.Evaluate(times), startAnimationCurve.Evaluate(times), startAnimationCurve.Evaluate(times)));
			yield return new WaitForSecondsRealtime(Time.deltaTime);
		}
		yield return new WaitForSecondsRealtime(0.5f);
	}
}
