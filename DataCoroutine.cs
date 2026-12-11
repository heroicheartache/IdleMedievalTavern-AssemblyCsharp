using System.Collections;

public class DataCoroutine<T>
{
	private T _result;

	private object _current;

	private IEnumerator _target;

	public T Result => _result;

	public DataCoroutine(IEnumerator target)
	{
		_target = target;
	}

	public IEnumerator Run()
	{
		while (_target.MoveNext())
		{
			if (_target.Current is T result)
			{
				_result = result;
			}
			_current = _target.Current;
			yield return _current;
		}
	}
}
