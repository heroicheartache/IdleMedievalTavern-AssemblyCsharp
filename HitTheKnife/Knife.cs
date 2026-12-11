using System;
using UnityEngine;

namespace HitTheKnife;

public class Knife : MonoBehaviour
{
	[SerializeField]
	private float speed = 40f;

	[SerializeField]
	private float maxY = 0.8f;

	[SerializeField]
	private float explosiveSpeed = 4f;

	[SerializeField]
	private Rigidbody2D knifeRigidbody;

	[SerializeField]
	private Collider2D knifeCollider;

	[SerializeField]
	private float timeToDie = 2f;

	private Vector2 pointContact;

	private Vector2 normalContact;

	private bool isMoving;

	private Vector3 currPosition = Vector3.zero;

	public event Action<int> OnTriggerEnter;

	public void StartMoving()
	{
		isMoving = true;
	}

	private void Update()
	{
		if (isMoving)
		{
			currPosition = gameObject.transform.position;
			currPosition.y += speed * Time.deltaTime;
			currPosition.y = Mathf.Min(currPosition.y, maxY);
			gameObject.transform.position = currPosition;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (isMoving)
		{
			currPosition.y = maxY;
			gameObject.transform.position = currPosition;
			isMoving = false;
			pointContact = collision.contacts[0].point;
			normalContact = collision.contacts[0].normal;
			OnTriggerEnter?.Invoke(collision.gameObject.layer);
		}
	}

	public void KnifeHit(float force = 0f)
	{
		knifeRigidbody.bodyType = RigidbodyType2D.Dynamic;
		knifeRigidbody.isKinematic = false;
		knifeRigidbody.AddTorque(UnityEngine.Random.Range(-360, 360));
		if (force == 0f)
		{
			knifeRigidbody.AddForce(new Vector2(UnityEngine.Random.Range(-100, 100), UnityEngine.Random.Range(-100, 100)) * explosiveSpeed);
		}
		else
		{
			Debug.DrawRay(pointContact, -normalContact * force * 1000f, Color.red);
			knifeRigidbody.AddForceAtPosition(-normalContact * force, pointContact);
		}
		TweenSpriteAlpha.Begin(gameObject, 2f, 0f);
		knifeCollider.enabled = false;
		UnityEngine.Object.Destroy(gameObject, timeToDie);
	}
}
