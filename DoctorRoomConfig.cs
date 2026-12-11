using System.Collections.Generic;
using System.Numerics;

public class DoctorRoomConfig
{
	public class Mixture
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

	public List<Mixture> Mixtures;

	public List<Speed> Speeds;

	public List<Place> Places;

	public List<QueuePlace> QueuePlaces;

	public DoctorRoomConfig(List<Mixture> mixtures, List<Speed> speeds, List<Place> places, List<QueuePlace> queuePlaces)
	{
		Mixtures = mixtures;
		Speeds = speeds;
		Places = places;
		QueuePlaces = queuePlaces;
	}
}
