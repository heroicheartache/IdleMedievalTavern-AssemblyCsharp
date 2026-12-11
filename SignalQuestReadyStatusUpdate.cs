public class SignalQuestReadyStatusUpdate
{
	public int TableIndex { get; }

	public bool Ready { get; }

	public SignalQuestReadyStatusUpdate(int tableIndex, bool ready)
	{
		TableIndex = tableIndex;
		Ready = ready;
	}
}
