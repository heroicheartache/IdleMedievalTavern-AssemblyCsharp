using UnityEngine;

[ExecuteAlways]
public class SkinnedMeshBonesDebugger : MonoBehaviour
{
	[ReadOnly]
	[SerializeField]
	private string rootBone;

	[ReadOnly]
	[SerializeField]
	private string[] bones;

	private void Start()
	{
		SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
		rootBone = (component.rootBone ? component.rootBone.name : "null");
		bones = new string[component.bones.Length];
		for (int i = 0; i < bones.Length; i++)
		{
			bones[i] = (component.bones[i] ? component.bones[i].name : "null");
		}
	}
}
