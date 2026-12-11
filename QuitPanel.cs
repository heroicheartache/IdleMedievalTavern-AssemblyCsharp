using UnityEngine;

public class QuitPanel : UIPanel
{
	public override void OnButtonCloseClicked()
	{
		OnCloseClick();
	}

	public void OnCloseClick()
	{
		_uiService.PopPanel();
	}

	public void OnQuitClick()
	{
		Application.Quit();
	}
}
