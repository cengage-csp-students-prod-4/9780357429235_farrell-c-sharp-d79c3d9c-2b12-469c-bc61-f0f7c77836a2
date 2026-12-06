using System;
using static System.Console;
using System.Globalization;
public class ClassifiedAd
{
	public string Category {get; set;}
	public int NumberOfWords {get; set;}
	public double PRICE{get {return NumberOfWords * 0.09;} }
}

class TestClassifiedAd
{
	static void Main()
	{
		ClassifiedAd ad1 = new ClassifiedAd();

		ad1.Category = "Lead Singer";
		ad1.NumberOfWords = 81;

		Console.WriteLine($"The classified ad with {ad1.NumberOfWords} words in category {ad1.Category} costs {ad1.PRICE:C}");		
		
		ClassifiedAd ad2 = new ClassifiedAd();

		ad2.Category = "Pyro Tech";
		ad2.NumberOfWords = 100;

		Console.WriteLine($"The classified ad with {ad2.NumberOfWords} words in category {ad2.Category} costs {ad2.PRICE:C}");

	}
}