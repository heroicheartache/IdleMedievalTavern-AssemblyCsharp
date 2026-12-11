using System.Collections;
using System.IO;
using UnityEngine;

public class Recording : MonoBehaviour
{
	[SerializeField]
	private Camera camera;

	private RenderTexture rt;

	private Texture2D tempPng;

	private int index;

	private IEnumerator Start()
	{
		rt = new RenderTexture(1536, 1536, 24);
		camera.targetTexture = rt;
		tempPng = new Texture2D(1536, 1536, TextureFormat.ARGB32, mipChain: false);
		while (true)
		{
			RenderTexture.active = rt;
			Texture2D texture2D = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, mipChain: false);
			texture2D.ReadPixels(new Rect(0f, 0f, rt.width, rt.height), 0, 0);
			RenderTexture.active = null;
			byte[] bytes = texture2D.EncodeToPNG();
			File.WriteAllBytes(Path.Combine(Application.streamingAssetsPath, "screenshot_" + index + ".png"), bytes);
			index++;
			yield return 0;
		}
	}
}
