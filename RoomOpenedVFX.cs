using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoomOpenedVFX : MonoBehaviour
{
	[SerializeField]
	private GameObject effectUnitTemplate;

	[SerializeField]
	private Transform effectUnitContent;

	[SerializeField]
	private Vector3 size;

	[SerializeField]
	private float duration;

	[SerializeField]
	private float rateOverTime;

	[SerializeField]
	private int rateAmount;

	private bool _isPlay;

	private List<ParticleSystem> _emittedEffectUnits;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			Play();
		}
	}

	public void Play()
	{
		if (!_isPlay)
		{
			_isPlay = true;
			StartCoroutine(PlayCoroutine());
		}
	}

	private IEnumerator PlayCoroutine()
	{
		_emittedEffectUnits = new List<ParticleSystem>();
		float timeDown = duration;
		float timeToEmit = 0f;
		while (timeDown > 0f)
		{
			if (timeToEmit <= 0f)
			{
				for (int i = 0; i < rateAmount; i++)
				{
					GameObject gameObject = Object.Instantiate(effectUnitTemplate, effectUnitContent);
					gameObject.transform.position = transform.position + GetRandomPointInsideBox();
					ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
					component.Play(withChildren: true);
					timeToEmit = 1f / rateOverTime;
					_emittedEffectUnits.Add(component);
				}
			}
			yield return null;
			timeToEmit -= Time.deltaTime;
			timeDown -= Time.deltaTime;
		}
		while (_emittedEffectUnits.Any((ParticleSystem x) => x.isPlaying))
		{
			yield return null;
		}
		StopAndClear();
	}

	public void StopAndClear()
	{
		if (!_isPlay)
		{
			return;
		}
		_isPlay = false;
		foreach (Transform item in effectUnitContent)
		{
			Object.Destroy(item.gameObject);
		}
	}

	private Vector3 GetRandomPointInsideBox()
	{
		return new Vector3(Random.Range(size.x / -2f, size.x / 2f), Random.Range(size.x / -2f, size.y / 2f), Random.Range(size.x / -2f, size.z / 2f));
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.magenta;
		Gizmos.DrawWireCube(transform.position, size);
	}
}
