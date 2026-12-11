using System;
using System.Numerics;
using UnityEngine;

public static class BigIntegerExtensions
{
	public static double Divide(this BigInteger dividend, BigInteger divisor)
	{
		return Math.Exp(BigInteger.Log(dividend) - BigInteger.Log(divisor));
	}

	public static BigInteger Clamp(this BigInteger current, BigInteger min, BigInteger max)
	{
		if (!(current > max))
		{
			if (!(current < min))
			{
				return current;
			}
			return min;
		}
		return max;
	}

	public static string Format(this BigInteger number, string prefix = "")
	{
		BigInteger bigInteger = number;
		string[] array = new string[30]
		{
			"K", "M", "B", "T", "AA", "BB", "CC", "DD", "EE", "FF",
			"GG", "HH", "II", "JJ", "KK", "LL", "MM", "NN", "OO", "PP",
			"QQ", "RR", "SS", "TT", "UU", "VV", "WW", "XX", "YY", "ZZ"
		};
		bool flag = false;
		BigInteger bigInteger2 = 1000;
		int num = -1;
		string text;
		if (bigInteger >= bigInteger2)
		{
			flag = true;
			while (bigInteger >= bigInteger2)
			{
				bigInteger2 *= (BigInteger)1000;
				num++;
			}
			bigInteger /= bigInteger2 / 1000;
			text = array[Mathf.Clamp(num, 0, array.Length - 1)];
		}
		else
		{
			text = "";
		}
		BigInteger bigInteger3 = (flag ? 100 : 10);
		BigInteger bigInteger4 = bigInteger * bigInteger3 / bigInteger3;
		BigInteger bigInteger5;
		if (!flag)
		{
			bigInteger5 = bigInteger4;
			return prefix + bigInteger5.ToString() + text;
		}
		int num2 = (int)BigInteger.Log10(bigInteger4) + 1;
		string text2 = number.ToString();
		if (text2.Length > num2)
		{
			string text3 = text2.Substring(num2, 1);
			if (text3 != "0")
			{
				string[] array2 = new string[5] { prefix, null, null, null, null };
				bigInteger5 = bigInteger4;
				array2[1] = bigInteger5.ToString();
				array2[2] = ".";
				array2[3] = text3;
				array2[4] = text;
				return string.Concat(array2);
			}
		}
		bigInteger5 = bigInteger4;
		return prefix + bigInteger5.ToString() + text;
	}
}
