using System.Numerics;

public class SignalCoinsChanged : ISignalCurrencyChanged, ISignalCoinsChanged
{
	public CurrencyType Type => CurrencyType.Coins;

	public BigInteger Delta { get; }

	public BigInteger Quantity { get; }

	public SignalCoinsChanged(BigInteger delta, BigInteger quantity)
	{
		Delta = delta;
		Quantity = quantity;
	}
}
