using System.Numerics;

public interface ISignalCoinsChanged
{
	BigInteger Delta { get; }

	BigInteger Quantity { get; }
}
