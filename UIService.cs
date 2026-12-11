using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class UIService : MonoBehaviour
{
	public delegate void OnPanelPopDelegate(UIPanel panel);

	private readonly Dictionary<string, UIPanel> _panels = new Dictionary<string, UIPanel>();

	private readonly List<UIPanel> _stack = new List<UIPanel>();

	public bool LockEsc;

	public event OnPanelPopDelegate OnPanelPop;

	[Inject]
	public void Construct()
	{
		UIPanel[] array = Object.FindObjectsOfType<UIPanel>(includeInactive: true);
		foreach (UIPanel uIPanel in array)
		{
			_panels.Add(uIPanel.GetType().Name, uIPanel);
		}
	}

	public T GetPanel<T>() where T : UIPanel
	{
		return (T)_panels[typeof(T).Name];
	}

	public void OpenPanelBypassStack<T>() where T : UIPanel
	{
		UIPanel panel = _panels[typeof(T).Name];
		panel.transform.SetAsLastSibling();
		panel.Show();
		_stack.RemoveAll((UIPanel x) => x == panel);
	}

	public void HidePanelBypassStack<T>() where T : UIPanel
	{
		UIPanel panel = _panels[typeof(T).Name];
		panel.Hide();
		_stack.RemoveAll((UIPanel x) => x == panel);
	}

	public void OpenPanel<T>() where T : UIPanel
	{
		ClearStack();
		PushPanel<T>();
	}

	public void PushPanel<T>() where T : UIPanel
	{
		UIPanel uIPanel = _panels[typeof(T).Name];
		_stack.Add(uIPanel);
		uIPanel.transform.SetAsLastSibling();
		uIPanel.Show();
	}

	public void PopPanel()
	{
		if (_stack.Count > 0)
		{
			UIPanel uIPanel = _stack[^1];
			_stack.Remove(uIPanel);
			uIPanel.Hide();
			OnPanelPop?.Invoke(uIPanel);
		}
	}

	public bool IsPanelOpen<T>() where T : UIPanel
	{
		return Enumerable.Count(_stack, (UIPanel x) => x.GetType().Name == typeof(T).Name) > 0;
	}

	public bool IsAnyPanelOpened()
	{
		return _stack.Count > 0;
	}

	public void PopAllPanels()
	{
		ClearStack();
	}

	private void ClearStack()
	{
		while (_stack.Count > 0)
		{
			UIPanel uIPanel = _stack[^1];
			_stack.Remove(uIPanel);
			uIPanel.Hide();
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && !LockEsc)
		{
			if (_stack.Count > 0)
			{
				_stack[^1].OnButtonCloseClicked();
			}
			else
			{
				PushPanel<SettingPanel>();
			}
		}
	}
}
