using System.Collections;
using UnityEngine;

public class DummyLoading : MonoBehaviour
{
	[SerializeField]
	private GameObject canvasDummyLoading;

	private IEnumerator Start()
	{
		canvasDummyLoading.SetActive(value: true);
		yield return new WaitForSeconds(3f);
		canvasDummyLoading.SetActive(value: false);
	}
}
