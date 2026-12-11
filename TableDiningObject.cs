using UnityEngine;

public class TableDiningObject : TableObject
{
	[SerializeField]
	private GameObject[] foodPlates;

	private void Start()
	{
		GameObject[] array = foodPlates;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
	}

	public void ShowFoodPlate(int index)
	{
		foodPlates[index].SetActive(value: true);
	}

	public void HideFoodPlate(int index)
	{
		foodPlates[index].SetActive(value: false);
	}
}
