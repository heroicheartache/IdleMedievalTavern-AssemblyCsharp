using System.Numerics;

public interface ISignalSkillScrollsChanged
{
	BigInteger Delta { get; }

	BigInteger Quantity { get; }
}
