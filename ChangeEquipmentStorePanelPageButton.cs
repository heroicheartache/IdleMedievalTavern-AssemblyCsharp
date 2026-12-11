using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeEquipmentStorePanelPageButton : MonoBehaviour
{
	public delegate void ButtonClickDelegate(ChangeEquipmentStorePanelPageButton button);

	[SerializeField]
	private Button button;

	[SerializeField]
	private TextMeshProUGUI numberText;

	public int PageNumber { get; private set; }

	public event ButtonClickDelegate OnPageButtonClick;

	private void Start()
	{
		button.onClick.AddListener(OnButtonPageClicked);
	}

	public void Init(int pageNumber)
	{
		PageNumber = pageNumber;
		numberText.text = pageNumber.ToString();
	}

	private void OnButtonPageClicked()
	{
		OnPageButtonClick?.Invoke(this);
	}
}
