using UnityEngine;

public class GlobalAsyncProcessor : MonoBehaviour
{
	private void Awake()
	{
		Object.DontDestroyOnLoad(gameObject);
	}
}
