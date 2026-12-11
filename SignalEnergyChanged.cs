using System.Numerics;

public class SignalEnergyChanged : ISignalCurrencyChanged, ISignalEnergyChanged
{
	public CurrencyType Type => CurrencyType.Energy;

	public BigInteger Quantity { get; }

	public SignalEnergyChanged(BigInteger quantity)
	{
		Quantity = quantity;
	}
}
