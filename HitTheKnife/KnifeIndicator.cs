using UnityEngine;
using UnityEngine.UI;

namespace HitTheKnife;

public class KnifeIndicator : MonoBehaviour
{
	[SerializeField]
	private Image knifeSprite;

	[SerializeField]
	private Color onColor;

	[SerializeField]
	private Color offColor;

	public void ActiveIndicator()
	{
		gameObject.SetActive(value: true);
		knifeSprite.color = onColor;
	}

	public void Disable()
	{
		gameObject.SetActive(value: false);
	}

	public void Use()
	{
		knifeSprite.color = offColor;
	}
}
