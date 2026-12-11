using Newtonsoft.Json;
using UnityEngine;

public class SettingsContext : IContext
{
	private float _musicVolume;

	private float _soundVolume;

	private bool _isSystemCoursor = true;

	private bool _isFullscreen = true;

	private string MusicVolumeKey => "game_save_settings_music_volume";

	private string SoundVolumeKey => "game_save_settings_sound_volume";

	private string SystemCoursorKey => "game_save_system_coursor_key";

	private string FullScreenKey => "game_save_fullscreen_key";

	public float MusicVolume
	{
		get
		{
			return _musicVolume;
		}
		set
		{
			_musicVolume = value;
			PlayerPrefs.SetFloat(MusicVolumeKey, _musicVolume);
			PlayerPrefs.Save();
		}
	}

	public float SoundVolume
	{
		get
		{
			return _soundVolume;
		}
		set
		{
			_soundVolume = value;
			PlayerPrefs.SetFloat(SoundVolumeKey, _soundVolume);
			PlayerPrefs.Save();
		}
	}

	public bool IsSystemCoursor
	{
		get
		{
			return _isSystemCoursor;
		}
		set
		{
			_isSystemCoursor = value;
			PlayerPrefs.SetInt(SystemCoursorKey, _isSystemCoursor ? 1 : 0);
			PlayerPrefs.Save();
			if (value)
			{
				Cursor.SetCursor(SteamManager.Coursore, Vector2.zero, CursorMode.Auto);
			}
			else
			{
				Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
			}
		}
	}

	public bool IsFullScreen
	{
		get
		{
			return _isFullscreen;
		}
		set
		{
			_isFullscreen = value;
			PlayerPrefs.SetInt(FullScreenKey, _isFullscreen ? 1 : 0);
			PlayerPrefs.Save();
			if (value)
			{
				Screen.SetResolution(Screen.resolutions[Screen.resolutions.Length - 1].width, Screen.resolutions[Screen.resolutions.Length - 1].height, fullscreen: true);
			}
			else
			{
				Screen.SetResolution(1024, 768, fullscreen: false);
			}
		}
	}

	public SettingsContext()
	{
		PreLoad();
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(MusicVolumeKey))
		{
			_musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey);
		}
		if (PlayerPrefs.HasKey(SoundVolumeKey))
		{
			_soundVolume = PlayerPrefs.GetFloat(SoundVolumeKey);
		}
		if (PlayerPrefs.HasKey(SystemCoursorKey))
		{
			IsSystemCoursor = PlayerPrefs.GetInt(SystemCoursorKey) == 1;
		}
		if (PlayerPrefs.HasKey(FullScreenKey))
		{
			IsFullScreen = PlayerPrefs.GetInt(FullScreenKey) == 1;
		}
	}

	public void SetDefaults()
	{
		_musicVolume = AudioManager.MUSIC_VOLUME;
		_soundVolume = AudioManager.SOUNDS_VOLUME;
		IsSystemCoursor = _isSystemCoursor;
		IsFullScreen = _isFullscreen;
	}

	public void ClearAll()
	{
		MusicVolume = AudioManager.MUSIC_VOLUME;
		SoundVolume = AudioManager.SOUNDS_VOLUME;
		IsSystemCoursor = _isSystemCoursor;
		IsFullScreen = _isFullscreen;
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			musicVolume = MusicVolume,
			soundVolume = SoundVolume,
			isSystemCoursor = IsSystemCoursor,
			isFullscreen = IsFullScreen
		});
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			musicVolume = 0f,
			soundVolume = 0f,
			isSystemCoursor = true,
			isFullscreen = true
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject);
		MusicVolume = anon.musicVolume;
		SoundVolume = anon.soundVolume;
		IsSystemCoursor = anon.isSystemCoursor;
		IsFullScreen = anon.isFullscreen;
	}

	private void PreLoad()
	{
		if (PlayerPrefs.HasKey(SystemCoursorKey))
		{
			_isSystemCoursor = PlayerPrefs.GetInt(SystemCoursorKey) == 1;
		}
		if (PlayerPrefs.HasKey(FullScreenKey))
		{
			_isFullscreen = PlayerPrefs.GetInt(FullScreenKey) == 1;
		}
	}
}
