using System.Numerics;

public interface ISignalGemsChanged
{
	BigInteger Delta { get; }

	BigInteger Quantity { get; }
}
