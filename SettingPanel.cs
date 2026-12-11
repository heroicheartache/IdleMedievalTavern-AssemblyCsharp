using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class SettingPanel : UIPanel
{
	[SerializeField]
	private Slider soundSlider;

	[SerializeField]
	private Slider musicSlider;

	[SerializeField]
	private GameObject fullscreenOFFButton;

	[SerializeField]
	private GameObject cursorOFFButton;

	[SerializeField]
	private GameObject fullscreenONButton;

	[SerializeField]
	private GameObject cursorONButton;

	[SerializeField]
	private GameObject restorePurchasesButton;

	[SerializeField]
	private TMP_Dropdown languageDropdown;

	[SerializeField]
	private GameObject cheatClickableArea;

	[SerializeField]
	private GameObject cheatsButton;

	[SerializeField]
	private GameObject cheatsPanel;

	[SerializeField]
	private TextMeshProUGUI versionText;

	private GameSave _gameSave;

	private LocalizationManager _localization;

	private AudioManager _audioManager;

	private MetaGameHelper _metaGameHelper;

	private CustomerSpawner _customerSpawner;

	private ConfigManager _configManager;

	private AnalyticsService _analytics;

	private CheatService _cheatService;

	private PurchaseManager _purchaseManager;

	private int cheatAreaClickCount;

	private bool uiShowed = true;

	private GameObject[] uiObjects;

	[Inject]
	public void Construct(GameSave gameSave, LocalizationManager localization, AudioManager audioManager, MetaGameHelper metaGameHelper, CustomerSpawner customerSpawner, ConfigManager configManager, AnalyticsService analytics, CheatService cheatService, PurchaseManager purchaseManager)
	{
		_gameSave = gameSave;
		_localization = localization;
		_audioManager = audioManager;
		_metaGameHelper = metaGameHelper;
		_customerSpawner = customerSpawner;
		_configManager = configManager;
		_analytics = analytics;
		_cheatService = cheatService;
		_purchaseManager = purchaseManager;
		soundSlider.onValueChanged.AddListener((float value) =>
		{
			_audioManager.VolumeSounds = value * AudioManager.SOUNDS_VOLUME;
			_gameSave.Settings.SoundVolume = _audioManager.VolumeSounds;
		});
		musicSlider.onValueChanged.AddListener((float value) =>
		{
			_audioManager.VolumeMusic = value * AudioManager.MUSIC_VOLUME;
			_gameSave.Settings.MusicVolume = _audioManager.VolumeMusic;
		});
	}

	public override void Show()
	{
		base.Show();
		restorePurchasesButton.SetActive(value: false);
		versionText.text = Application.version;
		UpdateCheatsUI();
		UpdateFullscreenButton();
		UpdateCursorButton();
		UpdateVolumeSliders();
		UpdateLanguageDropbox();
		languageDropdown.onValueChanged.AddListener(OnLanguageChanged);
	}

	public override void Hide()
	{
		base.Hide();
		languageDropdown.onValueChanged.RemoveAllListeners();
	}

	public override void OnButtonCloseClicked()
	{
		_uiService.PopPanel();
	}

	public void OnButtonFullscreenClicked(bool value)
	{
		_gameSave.Settings.IsFullScreen = !_gameSave.Settings.IsFullScreen;
		UpdateFullscreenButton();
	}

	public void OnButtonCursorClicked(bool value)
	{
		_gameSave.Settings.IsSystemCoursor = !_gameSave.Settings.IsSystemCoursor;
		UpdateCursorButton();
	}

	public void OnButtonGiveFeedbackClicked()
	{
	}

	public void OnButtonEmailUsClicked()
	{
		string text = "contact@a-games.fun";
		string text2 = EscapeUrlForEmail("Idle Quest Giver");
		Application.OpenURL("mailto:" + text + "?subject=" + text2);
	}

	public void OnButtonTermsOfServiceClicked()
	{
		Application.OpenURL("https://www.a-games.fun/terms-of-service");
	}

	public void OnButtonPrivacyPolicyClicked()
	{
		Application.OpenURL("https://www.a-games.fun/privacy-policy");
	}

	public void OnButtonRestorePurchasesClicked()
	{
		_purchaseManager.RestorePurchases();
	}

	public void OnButtonQuitCLicked()
	{
		_uiService.OpenPanel<QuitPanel>();
	}

	private void UpdateFullscreenButton()
	{
		fullscreenOFFButton.gameObject.SetActive(!_gameSave.Settings.IsFullScreen);
		fullscreenONButton.gameObject.SetActive(_gameSave.Settings.IsFullScreen);
	}

	private void UpdateCursorButton()
	{
		cursorOFFButton.gameObject.SetActive(!_gameSave.Settings.IsSystemCoursor);
		cursorONButton.gameObject.SetActive(_gameSave.Settings.IsSystemCoursor);
	}

	private void UpdateVolumeSliders()
	{
		soundSlider.value = _gameSave.Settings.SoundVolume / AudioManager.SOUNDS_VOLUME;
		musicSlider.value = _gameSave.Settings.MusicVolume / AudioManager.MUSIC_VOLUME;
	}

	private void UpdateLanguageDropbox()
	{
		if (_localization.CurrentLanguage.Equals("ru"))
		{
			languageDropdown.value = 1;
		}
		else if (_localization.CurrentLanguage.Equals("br"))
		{
			languageDropdown.value = 2;
		}
		else if (_localization.CurrentLanguage.Equals("it"))
		{
			languageDropdown.value = 3;
		}
		else if (_localization.CurrentLanguage.Equals("es"))
		{
			languageDropdown.value = 4;
		}
		else if (_localization.CurrentLanguage.Equals("fr"))
		{
			languageDropdown.value = 5;
		}
		else if (_localization.CurrentLanguage.Equals("de"))
		{
			languageDropdown.value = 6;
		}
		else if (_localization.CurrentLanguage.Equals("zh"))
		{
			languageDropdown.value = 7;
		}
		else
		{
			languageDropdown.value = 0;
		}
	}

	private void OnLanguageChanged(int value)
	{
		switch (value)
		{
		case 1:
			_localization.LoadLocalization("ru");
			break;
		case 2:
			_localization.LoadLocalization("br");
			break;
		case 3:
			_localization.LoadLocalization("it");
			break;
		case 4:
			_localization.LoadLocalization("es");
			break;
		case 5:
			_localization.LoadLocalization("fr");
			break;
		case 6:
			_localization.LoadLocalization("de");
			break;
		case 7:
			_localization.LoadLocalization("zh");
			break;
		default:
			_localization.LoadLocalization("en");
			break;
		}
	}

	private string EscapeUrlForEmail(string url)
	{
		return UnityWebRequest.EscapeURL(url).Replace("+", "%20");
	}

	public void OnCheatAreaClicked()
	{
		cheatAreaClickCount++;
		if (cheatAreaClickCount >= 11)
		{
			_gameSave.SimpleValues.CheatsEnabled = true;
			cheatClickableArea.SetActive(value: false);
			UpdateCheatsUI();
		}
		StopAllCoroutines();
		StartCoroutine(IE_CheatClickAreaCulldown());
	}

	private IEnumerator IE_CheatClickAreaCulldown()
	{
		yield return new WaitForSecondsRealtime(1f);
		cheatAreaClickCount = 0;
	}

	private void UpdateCheatsUI()
	{
		cheatsButton.SetActive(value: false);
		cheatClickableArea.SetActive(value: false);
	}

	public void OnButtonCheatsOpenClicked()
	{
		cheatsPanel.SetActive(value: true);
	}

	public void OnButtonCheatsCloseClicked()
	{
		cheatsPanel.SetActive(value: false);
	}

	public void OnButtonCheatsAddCoinsClicked()
	{
		_cheatService.AddCoins();
	}

	public void OnButtonCheatsAddCoins2Clicked()
	{
		_cheatService.AddCoins2();
	}

	public void OnButtonCheatsAddRatingClicked()
	{
		_cheatService.AddRating();
	}

	public void OnButtonCheatsAddEnergyClicked()
	{
		_cheatService.AddEnergy();
	}

	public void OnButtonCheatsAddGemsClicked()
	{
		_cheatService.AddGems();
	}

	public void OnButtonCheatsAddGuestsClicked()
	{
		_cheatService.AddGuests();
	}

	public void OnButtonCheatsAddArtefactsClicked()
	{
		_cheatService.AddArtefacts();
	}

	public void OnButtonCheatsAddEquipmentClicked()
	{
		_cheatService.AddEquipment();
	}

	public void OnButtonCheatsAddScrollsClicked()
	{
		_cheatService.AddScrolls();
	}

	public void OnButtonCheatsTurnSpeedModeClicked()
	{
		_cheatService.TurnSpeedMode();
	}

	public void OnButtonCheatsTurnAdsShowingModeClicked()
	{
		_cheatService.TurnShowingAdsMode();
	}

	public void OnButtonShowAdsDebuggerClicked()
	{
	}

	public void OnButtonNewGameClick()
	{
		_gameSave.ClearAll();
		SceneManager.LoadScene("Splash");
	}

	public void OnButtonResetTavernClick()
	{
		_gameSave.ClearTavern(_gameSave.SimpleValues.TavernNumber);
		SceneManager.LoadScene("Splash");
	}

	public void OnButtonShowHideUIClick()
	{
		if (uiShowed)
		{
			uiObjects = GameObject.FindGameObjectsWithTag("UI");
		}
		uiShowed = !uiShowed;
		GameObject[] array = uiObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(uiShowed);
		}
	}
}
