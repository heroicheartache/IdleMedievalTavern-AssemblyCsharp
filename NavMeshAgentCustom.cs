using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

public class NavMeshAgentCustom : MonoBehaviour
{
	[SerializeField]
	private float defaultStoppingDistance;

	[SerializeField]
	private float moveSpeed;

	[SerializeField]
	private float rotationSpeed;

	private GameTimeService _gameTimeService;

	private IEnumerator _movingCoroutine;

	private NavMeshPath _debugPath;

	private const float CorrectYPosition = 0.1f;

	[Inject]
	public void Construct(GameTimeService gameTimeService)
	{
		_gameTimeService = gameTimeService;
	}

	public IEnumerator MoveToAndWait(Vector3 destination, float stoppingDistance)
	{
		bool done = false;
		MoveTo(destination, stoppingDistance, () =>
		{
			done = true;
		});
		while (!done)
		{
			yield return null;
		}
	}

	public IEnumerator MoveToAndWait(Vector3 destination)
	{
		yield return MoveToAndWait(destination, defaultStoppingDistance);
	}

	public void MoveTo(Vector3 destination, float stoppingDistance, Action onFinish)
	{
		_movingCoroutine = MovingCoroutine(destination, stoppingDistance, onFinish);
		StartCoroutine(_movingCoroutine);
	}

	public void MoveTo(Vector3 destination, Action onFinish)
	{
		if (_movingCoroutine != null)
		{
			StopCoroutine(_movingCoroutine);
			_movingCoroutine = null;
		}
		_movingCoroutine = MovingCoroutine(destination, defaultStoppingDistance, onFinish);
		StartCoroutine(_movingCoroutine);
	}

	public void WarpTo(Vector3 destination)
	{
		transform.position = destination;
	}

	public void Stop()
	{
		StopCoroutine(_movingCoroutine);
		_movingCoroutine = null;
	}

	private IEnumerator MovingCoroutine(Vector3 destination, float stoppingDistance, Action onFinish)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(transform.position, destination, -1, navMeshPath);
		_debugPath = navMeshPath;
		if (navMeshPath.status == NavMeshPathStatus.PathInvalid && NavMesh.SamplePosition(transform.position, out var hit, float.MaxValue, -1) && NavMesh.SamplePosition(destination, out var hit2, float.MaxValue, -1))
		{
			NavMesh.CalculatePath(hit.position, hit2.position, -1, navMeshPath);
		}
		Vector3[] corners = navMeshPath.corners;
		foreach (Vector3 destination2 in corners)
		{
			yield return MoveToPositionCoroutine(destination2, stoppingDistance);
		}
		onFinish?.Invoke();
	}

	private IEnumerator MoveToPositionCoroutine(Vector3 destination, float stoppingDistance)
	{
		Vector3 distanceMask = new Vector3(1f, 0f, 1f);
		float correctYTime = 0f;
		while (Vector3.Distance(Vector3.Scale(transform.position, distanceMask), Vector3.Scale(destination, distanceMask)) > stoppingDistance)
		{
			correctYTime -= Time.deltaTime;
			Quaternion b = Quaternion.LookRotation(destination - transform.position);
			Quaternion quaternion = Quaternion.Lerp(transform.rotation, b, rotationSpeed * Time.deltaTime);
			transform.eulerAngles = new Vector3(transform.eulerAngles.x, quaternion.eulerAngles.y, transform.eulerAngles.z);
			transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * _gameTimeService.NavAgentMoveDeltaTime);
			if (correctYTime <= 0f)
			{
				if (NavMesh.SamplePosition(transform.position, out var hit, float.MaxValue, -1))
				{
					transform.position = new Vector3(transform.position.x, hit.position.y, transform.position.z);
				}
				correctYTime = 0.1f;
			}
			yield return null;
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (_debugPath == null)
		{
			return;
		}
		for (int i = 0; i < _debugPath.corners.Length; i++)
		{
			if (i > 0)
			{
				Gizmos.DrawLine(_debugPath.corners[i - 1], _debugPath.corners[i]);
				Gizmos.DrawSphere(_debugPath.corners[i], 0.1f);
			}
		}
	}
}
