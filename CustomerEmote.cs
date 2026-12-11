using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CustomerEmote : MonoBehaviour
{
	[SerializeField]
	private Image emoteImage;

	[SerializeField]
	private Sprite angryEmoteSprite;

	[SerializeField]
	private Sprite happyEmoteSprite;

	public void ShowAngry(float duration)
	{
		gameObject.SetActive(value: true);
		emoteImage.sprite = angryEmoteSprite;
		StopAllCoroutines();
		StartCoroutine(IEHide(duration));
	}

	public void ShowHappy(float duration)
	{
		gameObject.SetActive(value: true);
		emoteImage.sprite = happyEmoteSprite;
		StopAllCoroutines();
		StartCoroutine(IEHide(duration));
	}

	private void Hide()
	{
		gameObject.SetActive(value: false);
	}

	private IEnumerator IEHide(float delay)
	{
		yield return new WaitForSeconds(delay);
		Hide();
	}
}
