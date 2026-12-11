using Zenject;

public class MetaQuestResultPanel : MetaQuestRewardPanel
{
	private SignalBus _signalBus;

	private MetaQuestsService _metaQuestsService;

	private MetaQuestInProgress _questInProgress;

	private SteamAchievments _steamAchievments;

	private bool _forceSuccess;

	[Inject]
	public void Construct(SignalBus signalBus, MetaQuestsService metaQuestsService, SteamAchievments steamAchievments)
	{
		_signalBus = signalBus;
		_metaQuestsService = metaQuestsService;
		_steamAchievments = steamAchievments;
	}

	public override void Show()
	{
		base.Show();
		_signalBus.Fire<SignalOpenMetaQuestResultPanel>();
	}

	public void SetQuest(MetaQuestInProgress questInProgress, bool forceSuccess)
	{
		SetReward(questInProgress.quest);
		_questInProgress = questInProgress;
		_forceSuccess = forceSuccess;
	}

	public override void OnButtonCloseClicked()
	{
		OnButtonCloseClick();
	}

	protected override void OnButtonCloseClick()
	{
		base.OnButtonCloseClick();
		_steamAchievments.UpdateAchievment("award_meta_quests", 1);
		_metaQuestsService.ClaimQuest(_questInProgress, _forceSuccess);
	}

	protected override void OnButtonClaimClick()
	{
		_uiService.PopPanel();
		_steamAchievments.UpdateAchievment("award_meta_quests", 1);
		_metaQuestsService.ClaimQuest(_questInProgress, _forceSuccess);
	}
}
