using UnityEngine;

public class ScreenshotManager : MonoBehaviour
{
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
			ScreenCapture.CaptureScreenshot("screenshot.png");
		}
	}
}
