using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace HitTheKnife;

public class LobbyLevelItem : MonoBehaviour
{
	[SerializeField]
	private GameObject completedState;

	[SerializeField]
	private GameObject uncompletedState;

	[SerializeField]
	private Button claimButton;

	[SerializeField]
	private Image[] shilds;

	private KnifeMinigameService knifeMinigameService;

	private UIService uiService;

	private AnalyticsService analytics;

	private List<string> items;

	private List<(CurrencyType, BigInteger)> currecies;

	[field: SerializeField]
	public int level { get; private set; }

	[Inject]
	public void Construct(KnifeMinigameService _knifeMinigameService, UIService _UIService, AnalyticsService _analytics)
	{
		knifeMinigameService = _knifeMinigameService;
		uiService = _UIService;
		analytics = _analytics;
	}

	private void Start()
	{
		claimButton.onClick.AddListener(Claim);
	}

	public void Init(bool isCompleted, bool isClaimed)
	{
		if (isCompleted & isClaimed)
		{
			gameObject.SetActive(value: false);
		}
		else if (isCompleted && !isClaimed)
		{
			completedState.SetActive(value: true);
			uncompletedState.SetActive(value: false);
		}
		else
		{
			completedState.SetActive(value: false);
			uncompletedState.SetActive(value: true);
		}
	}

	public void HideShild(int currentMinilevel)
	{
		for (int i = 0; i < currentMinilevel; i++)
		{
			shilds[i].gameObject.SetActive(value: false);
		}
	}

	public void ShowShild()
	{
		for (int i = 0; i < shilds.Length; i++)
		{
			shilds[i].gameObject.SetActive(value: true);
		}
	}

	public void Claim()
	{
		knifeMinigameService.ClaimRewards(level, out currecies, out items);
		KnifeMinigameRewardPanel panel = uiService.GetPanel<KnifeMinigameRewardPanel>();
		panel.SetClaimButtonActive(active: true);
		panel.SetReward(items, currecies);
		uiService.PushPanel<KnifeMinigameRewardPanel>();
		gameObject.SetActive(value: false);
		uiService.GetPanel<LobbyPanel>().UpdateItemsCanvas();
	}

	public void HidePanel()
	{
		completedState.SetActive(value: false);
		uncompletedState.SetActive(value: false);
	}
}
