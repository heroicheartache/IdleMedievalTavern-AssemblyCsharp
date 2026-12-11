using System;
using System.Collections;
using System.Threading.Tasks;
using GameAnalyticsSDK;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class SplashScene : MonoBehaviour
{
	[SerializeField]
	private GameObject loadingText;

	[SerializeField]
	private GameObject privacyPanel;

	[SerializeField]
	private GameObject forceUpdatePanel;

	[SerializeField]
	private Image loadingProgress;

	private GameSave _gameSave;

	private TavernSwitchService _tavernSwitchService;

	private SteamPurchaseManager _steamPurchaseManager;

	[Inject]
	public void Construct(GameSave gameSave, TavernSwitchService tavernSwitchService, SteamPurchaseManager steamPurchaseManager)
	{
		_gameSave = gameSave;
		_tavernSwitchService = tavernSwitchService;
		_steamPurchaseManager = steamPurchaseManager;
	}

	private IEnumerator Start()
	{
		QualitySettings.vSyncCount = 1;
		Application.targetFrameRate = Screen.currentResolution.refreshRate;
		if (!GameAnalytics._hasInitializeBeenCalled)
		{
			GameAnalytics.Initialize();
		}
		if (SteamManager.Initialized)
		{
			_steamPurchaseManager.InitializePurchases();
			loadingProgress.fillAmount = 0f;
			_gameSave.Initialize();
			CleanGarbage();
			StartCoroutine(CheckTheConsent());
		}
		else
		{
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	private void CleanGarbage()
	{
		for (int i = 0; i < 3; i++)
		{
			GC.Collect();
		}
		Resources.UnloadUnusedAssets();
	}

	private IEnumerator CheckTheConsent()
	{
		while (privacyPanel.activeSelf)
		{
			yield return null;
		}
		StartCoroutine(_tavernSwitchService.SwitchTavernScene((float _) =>
		{
			loadingProgress.fillAmount = Mathf.Clamp01(loadingProgress.fillAmount + 0.1f);
		}));
	}

	public void OnButtonContinueClick()
	{
		SceneManager.LoadScene("TestLevel");
	}

	public void OnButtonNewGameClick()
	{
		PlayerPrefs.DeleteAll();
		SceneManager.LoadScene("TestLevel");
	}

	public async void OnButtonUserConsentClicked()
	{
		PlayerPrefs.SetInt("user_consent", 1);
		PlayerPrefs.Save();
		loadingText.SetActive(value: true);
		privacyPanel.SetActive(value: false);
		await Task.Delay(1000);
		SceneManager.LoadScene("TestLevel");
	}

	public void OnButtonUpdateCLick()
	{
	}

	public void OnButtonTermsOfServiceClicked()
	{
		Application.OpenURL("https://www.a-games.fun/terms-of-service");
	}

	public void OnButtonPrivacyPolicyClicked()
	{
		Application.OpenURL("https://www.a-games.fun/privacy-policy");
	}
}
