public interface IWorldInputObject
{
	int InputPriority { get; }

	void HandleInput();
}
