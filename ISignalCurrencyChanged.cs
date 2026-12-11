using System.Numerics;

public interface ISignalCurrencyChanged
{
	CurrencyType Type { get; }

	BigInteger Quantity { get; }
}
