using UnityEngine;
using UnityEngine.AI;

namespace CraftingAnims;

public class CrafterNavigation : MonoBehaviour
{
	[HideInInspector]
	public CrafterController crafterController;

	[HideInInspector]
	public NavMeshAgent navMeshAgent;

	[HideInInspector]
	public GameObject nav;

	public bool isNavigating;

	private void Awake()
	{
		crafterController = GetComponent<CrafterController>();
		gameObject.AddComponent<NavMeshAgent>();
		navMeshAgent = GetComponent<NavMeshAgent>();
		navMeshAgent.enabled = false;
		navMeshAgent.speed = crafterController.walkSpeed;
		navMeshAgent.baseOffset = -0.05f;
		navMeshAgent.acceleration = 80f;
		nav = GameObject.Find("Nav");
		nav.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
		nav.transform.GetChild(0).GetChild(0).GetComponent<MeshRenderer>()
			.enabled = false;
	}

	private void Update()
	{
		if (crafterController.navMeshNavigation)
		{
			nav.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
			nav.transform.GetChild(0).GetChild(0).GetComponent<MeshRenderer>()
				.enabled = true;
			if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo, 100f))
			{
				nav.transform.position = hitInfo.point;
				if (Input.GetMouseButtonDown(0))
				{
					MeshNavToPoint(hitInfo.point);
				}
			}
			if (isNavigating)
			{
				Navigating();
			}
		}
		else
		{
			nav.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
			nav.transform.GetChild(0).GetChild(0).GetComponent<MeshRenderer>()
				.enabled = false;
			StopNavigating();
		}
	}

	private void Navigating()
	{
		RotateTowardsMovementDir();
		if (navMeshAgent.velocity.sqrMagnitude > 0f)
		{
			crafterController.animator.SetBool("Moving", value: true);
			if (crafterController.navMeshRun)
			{
				navMeshAgent.speed = crafterController.runSpeed;
				crafterController.animator.SetFloat("Velocity Y", 1f);
			}
			else
			{
				navMeshAgent.speed = crafterController.walkSpeed;
				crafterController.animator.SetFloat("Velocity Y", 0.5f);
			}
		}
		else
		{
			crafterController.animator.SetFloat("Velocity Y", 0f);
		}
		if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance && (!navMeshAgent.hasPath || navMeshAgent.velocity.sqrMagnitude == 0f))
		{
			StopNavigating();
		}
	}

	public void MeshNavToPoint(Vector3 destination)
	{
		navMeshAgent.enabled = true;
		isNavigating = true;
		navMeshAgent.SetDestination(destination);
	}

	public void StopNavigating()
	{
		isNavigating = false;
		navMeshAgent.enabled = false;
	}

	private void RotateTowardsMovementDir()
	{
		if (navMeshAgent.velocity.magnitude > 0.01f)
		{
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(navMeshAgent.velocity), Time.deltaTime * navMeshAgent.angularSpeed);
		}
	}
}
