using System.Numerics;

public interface ISignalArmorScrollsChanged
{
	BigInteger Delta { get; }

	BigInteger Quantity { get; }
}
