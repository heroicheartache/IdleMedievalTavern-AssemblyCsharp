using UnityEngine;
using Zenject;

public class LongPressButtonClickSfx : MonoBehaviour
{
	[SerializeField]
	private LongPressButton button;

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
			button = GetComponent<LongPressButton>();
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
