using System;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TavernsMapItem : MonoBehaviour
{
	[SerializeField]
	private Button buttonGo;

	[SerializeField]
	private GameObject imageIamHere;

	[SerializeField]
	private GameObject questCompletedDot;

	[SerializeField]
	private TextMeshProUGUI coinsValue;

	[SerializeField]
	private TextMeshProUGUI questsValue;

	[SerializeField]
	private GameObject shadow;

	private int _tavernNumber;

	public event Action<int> OnButtonClick;

	private void Start()
	{
		buttonGo.onClick.AddListener(OnButtonGoClick);
	}

	public void Init(int tavernNumber, bool isActive, bool isUserHere, BigInteger coins, int quests, bool isAnyQuestCompleted)
	{
		_tavernNumber = tavernNumber;
		buttonGo.gameObject.SetActive(isActive && !isUserHere);
		imageIamHere.SetActive(isActive & isUserHere);
		questCompletedDot.SetActive(isActive & isAnyQuestCompleted);
		coinsValue.text = coins.Format();
		questsValue.text = quests.ToString();
		shadow.SetActive(!isActive);
	}

	private void OnButtonGoClick()
	{
		OnButtonClick?.Invoke(_tavernNumber);
	}
}
