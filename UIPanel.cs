using UnityEngine;
using Zenject;

public class UIPanel : MonoBehaviour
{
	protected UIService _uiService;

	protected AudioWrapper _audioWrapper;

	[Inject]
	private void Construct(UIService uiService, AudioWrapper audioWrapper)
	{
		_uiService = uiService;
		_audioWrapper = audioWrapper;
	}

	public virtual void Show()
	{
		gameObject.SetActive(value: true);
		_audioWrapper.PlaySfx("buttonclick", is3D: false);
	}

	public virtual void Hide()
	{
		_audioWrapper.PlaySfx("panel_disappear", is3D: false);
		gameObject.SetActive(value: false);
	}

	public virtual void OnButtonCloseClicked()
	{
		Debug.Log("OnButtonCloseClicked: " + name);
	}
}
