using System.Collections.Generic;
using System.Numerics;

public class BedroomConfig
{
	public class Furniture
	{
		public string Id;

		public List<BigInteger> RatingNeed;

		public List<BigInteger> CoinsNeed;

		public List<BigInteger> RatingAdd;

		public List<BigInteger> Profit;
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

	public List<Furniture> Furnitures;

	public List<Speed> Speeds;

	public List<Place> Places;

	public List<QueuePlace> QueuePlaces;

	public BedroomConfig(List<Furniture> furnitures, List<Speed> speeds, List<Place> places, List<QueuePlace> queuePlaces)
	{
		Furnitures = furnitures;
		Speeds = speeds;
		Places = places;
		QueuePlaces = queuePlaces;
	}
}
