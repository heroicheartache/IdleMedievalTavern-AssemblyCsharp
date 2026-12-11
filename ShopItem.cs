using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
	[SerializeField]
	private Button button;

	[SerializeField]
	private TextMeshProUGUI reward;

	[SerializeField]
	private TextMeshProUGUI reward2;

	[SerializeField]
	private TextMeshProUGUI cost;

	[SerializeField]
	private GameObject alreadyBoughtIcon;

	public bool IsEnoughCurrency = true;

	public bool IsAlreadyBought;

	public void Init(string _reward, string _cost, bool isActive = true, bool isAlreadyBought = false)
	{
		if (reward != null && !string.IsNullOrEmpty(_reward))
		{
			reward.text = _reward;
		}
		cost.text = _cost;
		IsEnoughCurrency = isActive;
		IsAlreadyBought = isAlreadyBought;
		button.gameObject.SetActive(!IsAlreadyBought);
		if (alreadyBoughtIcon != null)
		{
			alreadyBoughtIcon.SetActive(IsAlreadyBought);
		}
	}

	public void Init(string _reward, string _reward2, string _cost, bool isActive = true, bool isAlreadyBought = false)
	{
		if (reward != null && !string.IsNullOrEmpty(_reward))
		{
			reward.text = _reward;
		}
		if (reward2 != null && !string.IsNullOrEmpty(_reward2))
		{
			reward2.text = _reward2;
		}
		cost.text = _cost;
		IsEnoughCurrency = isActive;
		IsAlreadyBought = isAlreadyBought;
		button.gameObject.SetActive(!IsAlreadyBought);
		if (alreadyBoughtIcon != null)
		{
			alreadyBoughtIcon.SetActive(IsAlreadyBought);
		}
	}
}
