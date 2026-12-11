using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
	[SerializeField]
	private float updateInterval = 0.5f;

	[SerializeField]
	private TextMeshProUGUI text;

	[SerializeField]
	private Color lowFPSColor;

	[SerializeField]
	private Color midFPSColor;

	[SerializeField]
	private Color highFPSColor;

	private float _accum;

	private int _frames;

	private float _timeLeft;

	private float _fps;

	private string _fpsFormat;

	private void Start()
	{
		_timeLeft = 0f;
	}

	private void Update()
	{
		_timeLeft -= Time.deltaTime;
		_accum += Time.timeScale / Time.deltaTime;
		_frames++;
		if ((double)_timeLeft <= 0.0)
		{
			_fps = _accum / (float)_frames;
			_fpsFormat = $"{_fps:F2} FPS";
			_timeLeft = updateInterval;
			_accum = 0f;
			_frames = 0;
		}
		text.color = highFPSColor;
		if (_fps < 30f)
		{
			text.color = lowFPSColor;
		}
		else if (_fps < 45f)
		{
			text.color = midFPSColor;
		}
		text.text = _fpsFormat;
	}
}
