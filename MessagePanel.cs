using TMPro;
using UnityEngine;

public class MessagePanel : UIPanel
{
	[SerializeField]
	private TextMeshProUGUI message;

	public void SetMessageText(string value)
	{
		message.text = value;
	}

	public override void OnButtonCloseClicked()
	{
	}

	public void OnCloseClick()
	{
		_uiService.HidePanelBypassStack<MessagePanel>();
	}
}
