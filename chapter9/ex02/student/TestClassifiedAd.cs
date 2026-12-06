using System;
using static System.Console;
using System.Globalization;
public class ClassifiedAd
{
	public string Category;
	public int NumberOfWords;
	public const double PRICE = 0.09; 
}

class TestClassifiedAd
{
	static void Main()
	{
		ClassifiedAd ad = new ClassifiedAd();

		ad.Category = "Lead Singer";
		ad.NumberOfWords = 81;

		Console.WriteLine($"The classified ad with {ad.NumberOfWords} words in category {ad.Category} costs {(ad.NumberOfWords * ClassifiedAd.PRICE):C}");

		ad.Category = "Pyro Tech";
		ad.NumberOfWords = 100;

		Console.WriteLine($"The classified ad with {ad.NumberOfWords} words in category {ad.Category} costs {(ad.NumberOfWords * ClassifiedAd.PRICE):C}");

	}
}