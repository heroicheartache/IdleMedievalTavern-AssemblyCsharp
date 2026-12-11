using System.Numerics;

public class SignalGemsChanged : ISignalCurrencyChanged, ISignalGemsChanged
{
	public CurrencyType Type => CurrencyType.Gems;

	public BigInteger Delta { get; }

	public BigInteger Quantity { get; }

	public SignalGemsChanged(BigInteger delta, BigInteger quantity)
	{
		Delta = delta;
		Quantity = quantity;
	}
}
