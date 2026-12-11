using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class AudioWrapper : MonoBehaviour
{
	private readonly List<string> _listMusic = new List<string> { "game_music_01", "knife_hit_music" };

	private ResourceLoader _resourceLoader;

	private AudioManager _audioManager;

	private IEnumerator _ieGameMusic;

	[Inject]
	public void Construct(ResourceLoader resourceLoader, AudioManager audioManager)
	{
		_resourceLoader = resourceLoader;
		_audioManager = audioManager;
	}

	private void Start()
	{
		PlaySimpleMusic("game_music_01");
	}

	public void StopOtherMusic(string exception = "", float time = 0.1f)
	{
		if (_ieGameMusic != null)
		{
			StopCoroutine(_ieGameMusic);
		}
		_ieGameMusic = null;
		StopAllCoroutines();
		foreach (string item in _listMusic)
		{
			if (!item.Equals(exception))
			{
				_audioManager.StopSound(_resourceLoader.GetMusic(item), time);
			}
		}
	}

	public void StopOtherMusic(List<string> exceptions, float time = 0.1f)
	{
		if (_ieGameMusic != null)
		{
			StopCoroutine(_ieGameMusic);
		}
		_ieGameMusic = null;
		StopAllCoroutines();
		foreach (string item in _listMusic)
		{
			if (!exceptions.Contains(item))
			{
				_audioManager.StopSound(_resourceLoader.GetMusic(item), time);
			}
		}
	}

	public void PlaySimpleMusic(string musicName, bool loop = true)
	{
		StopOtherMusic(musicName);
		if (!_audioManager.IsPlaying(_resourceLoader.GetMusic(musicName)))
		{
			_audioManager.PlaySound(_resourceLoader.GetMusic(musicName), is3D: false, AudioManager.TypesAudioSource.Music, loop);
		}
	}

	public void PlaySfx(string sfxName, bool is3D)
	{
		_audioManager.PlaySound(_resourceLoader.GetSfx(sfxName), is3D);
	}

	public void PlaySfx(string sfxName, bool is3D, float volume, float pitch, Vector3 position)
	{
		_audioManager.PlaySound(_resourceLoader.GetSfx(sfxName), is3D, volume, pitch, position);
	}
}
