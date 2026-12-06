using System;
using static System.Console;
using System.Globalization;
public class classifiedAd
{
	public string Category;
	public int numOfWords;
	public const double PRICE = 0.09; 
}

class TestClassifiedAd
{
	static void Main()
	{
		classifiedAd ad = new classifiedAd();

		ad.Category = "Lead Singer";
		ad.numOfWords = 81;

		Console.WriteLine($"The classified ad with {ad.numOfWords} words in category {ad.Category} costs {(ad.numOfWords * classifiedAd.PRICE):C}");

		ad.Category = "Pyro Tech";
		ad.numOfWords = 100;

		Console.WriteLine($"The classified ad with {ad.numOfWords} words in category {ad.Category} costs {(ad.numOfWords * classifiedAd.PRICE):C}");

	}
}