using UnityEngine;

namespace HitTheKnife;

public class ExplosiveTarget : MonoBehaviour
{
	[SerializeField]
	private Rigidbody2D[] segmentsRigibody;

	[SerializeField]
	private float explosiveSpeed = 10f;

	private void Start()
	{
		for (int i = 0; i < segmentsRigibody.Length; i++)
		{
			segmentsRigibody[i].AddForce(new Vector2(Random.Range(-100, 100), Random.Range(-100, 100)) * explosiveSpeed);
			segmentsRigibody[i].AddTorque(Random.Range(-360, 360));
		}
		TweenSpriteAlpha.Begin(gameObject, 2f, 0f);
		Object.Destroy(gameObject, 2f);
	}
}
