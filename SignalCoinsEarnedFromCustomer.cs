using System.Numerics;
using UnityEngine;

public class SignalCoinsEarnedFromCustomer : ISignalCurrencyChanged, ISignalCoinsChanged
{
	public UnityEngine.Vector3 WorldPosition { get; }

	public CurrencyType Type => CurrencyType.Coins;

	public BigInteger Delta { get; }

	public BigInteger Quantity { get; }

	public SignalCoinsEarnedFromCustomer(UnityEngine.Vector3 worldPosition, BigInteger quantity)
	{
		WorldPosition = worldPosition;
		Delta = quantity;
		Quantity = quantity;
	}
}
