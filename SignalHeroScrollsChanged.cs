using System.Numerics;

public class SignalHeroScrollsChanged : ISignalCurrencyChanged, ISignalHeroScrollsChanged
{
	public CurrencyType Type => CurrencyType.HeroScrolls;

	public BigInteger Delta { get; }

	public BigInteger Quantity { get; }

	public SignalHeroScrollsChanged(BigInteger delta, BigInteger quantity)
	{
		Delta = delta;
		Quantity = quantity;
	}
}
