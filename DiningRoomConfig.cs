using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public class DiningRoomConfig : ICaravanConfig
{
	public class Food : ICaravanContent
	{
		public string Id;

		public List<BigInteger> RatingNeed;

		public List<BigInteger> CoinsNeed;

		public List<BigInteger> RatingAdd;

		public List<BigInteger> Profit;

		List<BigInteger> ICaravanContent.Profit => Profit;

		string ICaravanContent.ID => Id;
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

	public List<Food> Foods;

	public List<Speed> Speeds;

	public List<Place> Places;

	public List<QueuePlace> QueuePlaces;

	public List<ICaravanContent> Content => ((IEnumerable<Food>)Foods).Select((Func<Food, ICaravanContent>)((Food x) => x)).ToList();

	public DiningRoomConfig(List<Food> foods, List<Speed> speeds, List<Place> places, List<QueuePlace> queuePlaces)
	{
		Foods = foods;
		Speeds = speeds;
		Places = places;
		QueuePlaces = queuePlaces;
	}
}
