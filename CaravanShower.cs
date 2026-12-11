using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CaravanShower : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> _caravans;

	private SignalBus _signalBus;

	[Inject]
	public void Construct(SignalBus signalBus)
	{
		_signalBus = signalBus;
		_signalBus.Subscribe<SignalCaravanAppear>(ShowCaravan);
		_signalBus.Subscribe<SignalCaravanDisappear>(HideCaravan);
	}

	private void HideCaravan(SignalCaravanDisappear signalCaravanDisappear)
	{
		_caravans[signalCaravanDisappear._number].SetActive(value: false);
	}

	private void ShowCaravan(SignalCaravanAppear signalCaravanAppear)
	{
		_caravans[signalCaravanAppear._number].SetActive(value: true);
	}
}
