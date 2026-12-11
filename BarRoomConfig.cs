using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public class BarRoomConfig : ICaravanConfig
{
	public class Drink : ICaravanContent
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

	public List<Drink> Drinks;

	public List<Speed> Speeds;

	public List<Place> Places;

	public List<QueuePlace> QueuePlaces;

	public List<ICaravanContent> Content => ((IEnumerable<Drink>)Drinks).Select((Func<Drink, ICaravanContent>)((Drink x) => x)).ToList();

	public BarRoomConfig(List<Drink> drinks, List<Speed> speeds, List<Place> places, List<QueuePlace> queuePlaces)
	{
		Drinks = drinks;
		Speeds = speeds;
		Places = places;
		QueuePlaces = queuePlaces;
	}
}
