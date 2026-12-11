using UnityEngine;

public abstract class AxeThrowingPlaceObject : MonoBehaviour
{
	[SerializeField]
	protected GameObject characterPlace;

	public GameObject CharacterPlace => characterPlace;

	public virtual void Start()
	{
		ResetState();
	}

	public abstract void ResetState();

	public abstract void OnCustomerPlayingAnimationStart();

	public abstract void OnCustomerPlayingAnimationFinish();
}
