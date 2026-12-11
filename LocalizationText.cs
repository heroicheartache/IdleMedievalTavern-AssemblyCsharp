using TMPro;
using UnityEngine;
using Zenject;

public class LocalizationText : MonoBehaviour
{
	[SerializeField]
	private string id;

	private LocalizationManager _localizationManager;

	private TextMeshProUGUI _text;

	private TextMeshProUGUI Text
	{
		get
		{
			if (_text == null)
			{
				_text = GetComponent<TextMeshProUGUI>();
			}
			return _text;
		}
	}

	[Inject]
	public void Construct(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;
	}

	private void OnEnable()
	{
		if (_localizationManager != null)
		{
			_localizationManager.OnLocalizationLoad += OnLocalizationLoad;
			UpdateText();
		}
	}

	private void OnDestroy()
	{
		if (_localizationManager != null)
		{
			_localizationManager.OnLocalizationLoad -= OnLocalizationLoad;
		}
	}

	public void UpdateText()
	{
		if (Text != null)
		{
			Text.text = _localizationManager.GetText(id);
		}
	}

	private void OnLocalizationLoad(string language)
	{
		UpdateText();
	}
}
