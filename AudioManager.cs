using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using Zenject;

[ComVisible(false)]
public class AudioManager : MonoBehaviour
{
	public enum TypesAudioSource
	{
		Music,
		Sfx
	}

	private class Data
	{
		public string path = string.Empty;

		public AudioSource source;

		public bool additional;

		public TypesAudioSource type = TypesAudioSource.Sfx;

		private AudioManager _audioManager;

		public Data(AudioManager audioManager, string newPath, AudioSource newsource, bool newFlag, TypesAudioSource type)
		{
			_audioManager = audioManager;
			path = newPath;
			source = newsource;
			additional = newFlag;
			this.type = type;
		}

		public void UpdateVolume()
		{
			if (source != null)
			{
				source.volume = ((type == TypesAudioSource.Music) ? _audioManager.VolumeMusic : _audioManager.VolumeSounds);
			}
		}
	}

	public static float SOUNDS_VOLUME = 1f;

	public static float MUSIC_VOLUME = 0.5f;

	private List<Data> m_sounds = new List<Data>();

	protected float m_volume = 1f;

	protected float m_volumeSounds = SOUNDS_VOLUME;

	protected float m_volumeMusic = MUSIC_VOLUME;

	private GameSave _gameSave;

	public virtual float Volume
	{
		get
		{
			return m_volume;
		}
		set
		{
			m_volume = Mathf.Clamp01(value);
			AudioListener.volume = m_volume;
		}
	}

	public virtual float VolumeSounds
	{
		get
		{
			return m_volumeSounds;
		}
		set
		{
			m_volumeSounds = Mathf.Clamp01(value);
			UpdateVolume();
		}
	}

	public virtual float VolumeMusic
	{
		get
		{
			return m_volumeMusic;
		}
		set
		{
			m_volumeMusic = Mathf.Clamp01(value);
			m_volumeMusic = Mathf.Min(m_volumeMusic, MUSIC_VOLUME);
			UpdateVolume();
		}
	}

	public bool IsPaused => AudioListener.pause;

	[Inject]
	public void Construct(GameSave gameSave)
	{
		_gameSave = gameSave;
		_gameSave.OnSavesLoaded += OnSavesLoaded;
	}

	private void OnSavesLoaded()
	{
		VolumeMusic = ((_gameSave.Settings.MusicVolume >= 0f) ? _gameSave.Settings.MusicVolume : MUSIC_VOLUME);
		VolumeSounds = ((_gameSave.Settings.SoundVolume >= 0f) ? _gameSave.Settings.SoundVolume : 1f);
	}

	private void Start()
	{
		Volume = 1f;
		VolumeMusic = MUSIC_VOLUME;
		VolumeSounds = SOUNDS_VOLUME;
	}

	public void Play()
	{
		AudioListener.pause = false;
	}

	public void Pause()
	{
		AudioListener.pause = true;
	}

	public bool PlaySound(string path, bool is3D, TypesAudioSource type = TypesAudioSource.Sfx, bool doLoop = false)
	{
		if (m_sounds.Any((Data data3) => data3.path == path && !data3.source.isPlaying))
		{
			Data data = m_sounds.First((Data data3) => data3.path == path && !data3.source.isPlaying);
			data.source.loop = doLoop;
			data.source.Play();
			return true;
		}
		AudioClip audioClip = Resources.Load(path) as AudioClip;
		if (audioClip == null)
		{
			Debug.LogWarning($"Звук '{path}' не найден.");
			return false;
		}
		AudioSource audioSource = GetComponents<AudioSource>().FirstOrDefault((AudioSource source) => source.clip == null);
		bool flag;
		if (audioSource == null)
		{
			audioSource = gameObject.AddComponent<AudioSource>();
			flag = true;
		}
		else
		{
			flag = false;
		}
		audioSource.clip = audioClip;
		audioSource.volume = ((type == TypesAudioSource.Music) ? VolumeMusic : VolumeSounds);
		audioSource.loop = doLoop;
		audioSource.spatialBlend = (is3D ? 0.75f : 0f);
		Data data2 = new Data(this, path, audioSource, flag, type);
		m_sounds.Add(data2);
		audioSource.Play();
		if (flag && !doLoop)
		{
			StartCoroutine(WaitUnilFinished(data2));
		}
		return true;
	}

	public bool PlaySound(AudioClip clip, bool is3D, TypesAudioSource type = TypesAudioSource.Sfx, bool doLoop = false)
	{
		if (clip == null)
		{
			Debug.LogWarning("Sound not found.");
			return false;
		}
		if (m_sounds.Any((Data data3) => data3.source.clip == clip && !data3.source.isPlaying))
		{
			Data data = m_sounds.First((Data data3) => data3.source.clip == clip && !data3.source.isPlaying);
			data.source.loop = doLoop;
			data.source.Play();
			return true;
		}
		AudioSource audioSource = GetComponents<AudioSource>().FirstOrDefault((AudioSource source) => source.clip == null);
		bool flag;
		if (audioSource == null)
		{
			audioSource = gameObject.AddComponent<AudioSource>();
			flag = true;
		}
		else
		{
			flag = false;
		}
		audioSource.clip = clip;
		audioSource.volume = ((type == TypesAudioSource.Music) ? VolumeMusic : VolumeSounds);
		audioSource.loop = doLoop;
		audioSource.spatialBlend = (is3D ? 0.75f : 0f);
		Data data2 = new Data(this, "", audioSource, flag, type);
		m_sounds.Add(data2);
		audioSource.Play();
		if (flag && !doLoop)
		{
			StartCoroutine(WaitUnilFinished(data2));
		}
		return true;
	}

	public bool PlaySound(AudioClip clip, bool is3D, float volume, float pitch, Vector3 position)
	{
		if (clip == null)
		{
			Debug.LogWarning("Sound not found.");
			return false;
		}
		if (m_sounds.Any((Data data3) => data3.source.clip == clip && !data3.source.isPlaying))
		{
			Data data = m_sounds.First((Data data3) => data3.source.clip == clip && !data3.source.isPlaying);
			data.source.loop = false;
			data.source.Play();
			return true;
		}
		AudioSource audioSource = GetComponents<AudioSource>().FirstOrDefault((AudioSource source) => source.clip == null);
		bool flag;
		if (audioSource == null)
		{
			audioSource = gameObject.AddComponent<AudioSource>();
			flag = true;
		}
		else
		{
			flag = false;
		}
		audioSource.clip = clip;
		audioSource.volume = VolumeSounds * volume;
		audioSource.pitch = pitch;
		audioSource.transform.position = position;
		audioSource.spatialBlend = (is3D ? 0.75f : 0f);
		audioSource.loop = false;
		Data data2 = new Data(this, "", audioSource, flag, TypesAudioSource.Sfx);
		m_sounds.Add(data2);
		audioSource.Play();
		if (flag)
		{
			StartCoroutine(WaitUnilFinished(data2));
		}
		return true;
	}

	public bool StopSound(string path, float time = 0f)
	{
		foreach (Data sound in m_sounds)
		{
			if (!(sound.path != path) && sound.source.isPlaying)
			{
				if (time > 0f)
				{
					StartCoroutine(SoundFadeOut(sound, time));
				}
				else
				{
					sound.source.Stop();
				}
			}
		}
		return true;
	}

	public bool StopSound(AudioClip clip, float time = 0f)
	{
		if (clip == null)
		{
			Debug.LogWarning("Sound not found.");
			return false;
		}
		foreach (Data sound in m_sounds)
		{
			if (!(sound.source.clip != clip) && sound.source.isPlaying)
			{
				if (time > 0f)
				{
					StartCoroutine(SoundFadeOut(sound, time));
				}
				else
				{
					sound.source.Stop();
				}
			}
		}
		return true;
	}

	public bool IsPlaying(string path)
	{
		return m_sounds.Any((Data data) => data.path == path && data.source.isPlaying);
	}

	public bool IsPlaying(AudioClip clip)
	{
		return m_sounds.Any((Data data) => data.source.clip == clip && data.source.isPlaying);
	}

	public float GetPlayTime(AudioClip clip)
	{
		IEnumerable<Data> enumerable = m_sounds.Where((Data d) => d.source.clip == clip && d.source.isPlaying);
		float num = float.MaxValue;
		foreach (Data item in enumerable)
		{
			if (num > item.source.time)
			{
				num = item.source.time;
			}
		}
		return num;
	}

	private IEnumerator SoundFadeOut(Data data, float timeDelay)
	{
		AudioSource l_audioSource = data.source;
		float l_stopTime;
		if (data.additional && !l_audioSource.loop && l_audioSource.time + timeDelay > l_audioSource.clip.length)
		{
			timeDelay = l_audioSource.clip.length - l_audioSource.time - Time.deltaTime;
			l_stopTime = Time.time + timeDelay;
		}
		else
		{
			l_stopTime = Time.time + timeDelay;
		}
		float l_volumeDelayAspect = ((data.type == TypesAudioSource.Music) ? VolumeMusic : (VolumeSounds / timeDelay));
		while (!Mathf.Approximately(l_audioSource.volume, 0f))
		{
			l_audioSource.volume = l_volumeDelayAspect * (l_stopTime - Time.time);
			yield return null;
		}
		l_audioSource.Stop();
		l_audioSource.volume = ((data.type == TypesAudioSource.Music) ? VolumeMusic : VolumeSounds);
	}

	private IEnumerator WaitUnilFinished(Data data)
	{
		while (!HasFinishedPlaying(data.source))
		{
			yield return null;
		}
		Remove(data);
	}

	private bool HasFinishedPlaying(AudioSource source)
	{
		if (source.clip == null)
		{
			return true;
		}
		if (!source.isPlaying)
		{
			return source.time == 0f;
		}
		return false;
	}

	private void Remove(Data audioData)
	{
		m_sounds.Remove(audioData);
		Object.Destroy(audioData.source);
	}

	private void UpdateVolume()
	{
		int count = m_sounds.Count;
		for (int i = 0; i < count; i++)
		{
			if (m_sounds[i] != null)
			{
				m_sounds[i].UpdateVolume();
			}
		}
	}
}
