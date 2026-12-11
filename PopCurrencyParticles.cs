using System.Collections;
using UnityEngine;
using Zenject;

public class PopCurrencyParticles : MonoBehaviour
{
	public class MemoryPool : MonoMemoryPool<PopCurrencyParticles>
	{
	}

	[SerializeField]
	private ParticleSystem currencyParticleSystem;

	[SerializeField]
	private float baseDuration;

	[SerializeField]
	private float baseSpeed;

	[SerializeField]
	private float moveDuration;

	[SerializeField]
	private float moveSpeed;

	private ParticleSystem.Particle[] _particles;

	public void SetIcon(Sprite sprite)
	{
		currencyParticleSystem.GetComponent<UIParticleSystem>().ParticleImage = sprite.texture;
	}

	public IEnumerator Play(UIEffectsLayer layer, Vector3 moveTo)
	{
		transform.SetParent(layer.transform);
		transform.localScale = Vector3.one;
		GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		ParticleSystem.MainModule main = currencyParticleSystem.main;
		main.startSpeed = baseSpeed;
		_particles = new ParticleSystem.Particle[main.maxParticles];
		UITweener[] componentsInChildren = GetComponentsInChildren<UITweener>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].PlayForward();
		}
		yield return new WaitForSeconds(baseDuration);
		float timeDown = moveDuration;
		while (timeDown > 0f)
		{
			int particles = currencyParticleSystem.GetParticles(_particles);
			for (int j = 0; j < particles; j++)
			{
				float z = _particles[j].position.z;
				_particles[j].velocity = Vector3.zero;
				_particles[j].position = Vector3.Lerp(_particles[j].position, moveTo, Time.deltaTime * moveSpeed);
				_particles[j].position = new Vector3(_particles[j].position.x, _particles[j].position.y, z);
			}
			currencyParticleSystem.SetParticles(_particles);
			timeDown -= Time.deltaTime;
			yield return null;
		}
		componentsInChildren = GetComponentsInChildren<UITweener>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ResetToBeginning();
		}
	}
}
