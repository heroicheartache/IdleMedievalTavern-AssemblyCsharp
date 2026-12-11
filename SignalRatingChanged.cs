using System.Numerics;

public class SignalRatingChanged : ISignalCurrencyChanged, ISignalRatingChanged
{
	public CurrencyType Type => CurrencyType.Rating;

	public BigInteger Quantity { get; }

	public SignalRatingChanged(BigInteger quantity)
	{
		Quantity = quantity;
	}
}
