using System.Numerics;

public class SignalArmorScrollsChanged : ISignalCurrencyChanged, ISignalArmorScrollsChanged
{
	public CurrencyType Type => CurrencyType.ArmorScrolls;

	public BigInteger Delta { get; }

	public BigInteger Quantity { get; }

	public SignalArmorScrollsChanged(BigInteger delta, BigInteger quantity)
	{
		Delta = delta;
		Quantity = quantity;
	}
}
