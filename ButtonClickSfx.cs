using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ButtonClickSfx : MonoBehaviour
{
	[SerializeField]
	private Button button;

	[SerializeField]
	private string sfxName = "buttonclick";

	private AudioWrapper _audioWrapper;

	[Inject]
	public void Construct(AudioWrapper audioWrapper)
	{
		_audioWrapper = audioWrapper;
	}

	private void Start()
	{
		if (button == null)
		{
			button = GetComponent<Button>();
		}
		if (button != null)
		{
			button.onClick.AddListener(OnButtonClick);
		}
	}

	private void OnButtonClick()
	{
		_audioWrapper.PlaySfx(sfxName, is3D: false);
	}
}
