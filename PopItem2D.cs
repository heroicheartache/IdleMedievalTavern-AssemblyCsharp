using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class PopItem2D : MonoBehaviour
{
	public class MemoryPool : MonoMemoryPool<PopItem2D>
	{
	}

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private TextMeshProUGUI valueText;

	[SerializeField]
	private float lifetime;

	[SerializeField]
	private bool moveOut;

	[SerializeField]
	private Vector3 moveOffset;

	[SerializeField]
	private Vector3 moveDirection;

	[SerializeField]
	private float moveSpeed;

	[SerializeField]
	private bool fadeOut;

	public void SetIcon(Sprite sprite)
	{
		iconImage.sprite = sprite;
	}

	public void SetText(string text)
	{
		valueText.text = text;
	}

	public IEnumerator Run()
	{
		float lifetimeDown = lifetime;
		if (moveOut)
		{
			transform.position += moveOffset;
		}
		while (lifetimeDown > 0f)
		{
			if (moveOut)
			{
				transform.position += moveDirection * moveSpeed * Time.deltaTime;
			}
			if (fadeOut)
			{
				Color color = iconImage.color;
				color.a = lifetimeDown / lifetime;
				color.a = ((color.a > 0.4f) ? 1f : color.a);
				iconImage.color = color;
				Color color2 = valueText.color;
				color2.a = lifetimeDown / lifetime;
				color2.a = ((color2.a > 0.4f) ? 1f : color2.a);
				valueText.color = color2;
			}
			yield return null;
			lifetimeDown -= Time.deltaTime;
		}
	}
}
