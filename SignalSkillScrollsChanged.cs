using System.Numerics;

public class SignalSkillScrollsChanged : ISignalCurrencyChanged, ISignalSkillScrollsChanged
{
	public CurrencyType Type => CurrencyType.SkillScrolls;

	public BigInteger Delta { get; }

	public BigInteger Quantity { get; }

	public SignalSkillScrollsChanged(BigInteger delta, BigInteger quantity)
	{
		Delta = delta;
		Quantity = quantity;
	}
}
