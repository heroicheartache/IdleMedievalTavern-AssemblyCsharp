using System.Collections.Generic;
using System.Numerics;

public class AxeThrowingRoomConfig
{
	public class Price
	{
		public int Level;

		public BigInteger RatingNeed;

		public BigInteger CoinsNeed;

		public BigInteger RatingAdd;

		public BigInteger Profit;
	}

	public class Speed
	{
		public int Level;

		public BigInteger RatingNeed;

		public BigInteger CoinsNeed;

		public BigInteger RatingAdd;

		public float Sec;
	}

	public class Place
	{
		public int Chair;

		public BigInteger RatingNeed;

		public BigInteger CoinsNeed;

		public BigInteger RatingAdd;
	}

	public class QueuePlace
	{
		public int Place;

		public BigInteger RatingNeed;

		public BigInteger CoinsNeed;

		public BigInteger RatingAdd;
	}

	public BigInteger RatingNeed;

	public BigInteger CoinsNeed;

	public BigInteger RatingAdd;

	public List<Price> Prices;

	public List<Speed> Speeds;

	public List<Place> Places;

	public List<QueuePlace> QueuePlaces;

	public AxeThrowingRoomConfig(List<Price> prices, List<Speed> speeds, List<Place> places, List<QueuePlace> queuePlaces)
	{
		Prices = prices;
		Speeds = speeds;
		Places = places;
		QueuePlaces = queuePlaces;
	}
}
