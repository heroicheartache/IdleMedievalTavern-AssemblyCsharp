using UnityEngine;
using Zenject;

namespace HitTheKnife;

public class LocationInstaller : MonoInstaller
{
	[SerializeField]
	private GameManager gameManager;

	[SerializeField]
	private UIService uiService;

	public override void InstallBindings()
	{
		Container.Bind<GameManager>().FromInstance(gameManager).AsSingle();
		Container.Bind<UIService>().FromInstance(uiService).AsSingle();
	}
}
