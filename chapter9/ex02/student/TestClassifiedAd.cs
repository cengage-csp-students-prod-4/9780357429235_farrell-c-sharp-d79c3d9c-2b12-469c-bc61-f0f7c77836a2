using System;
using static System.Console;
using System.Globalization;
public class AdOne
{
	public string Category = "Used Car";
	public int numOfWords = 1000;
	public const double PRICE = 0.09; 
}
public class AdTwo
{
	public string Category = "Lead Singer";
	public int numOfWords = 80;
	public const double PRICE = 0.09; 
}

class TestClassifiedAd
{
	static void Main()
	{
		AdOne firstAd = new AdOne();

		Console.WriteLine($"The classified ad with {firstAd.numOfWords} words in category {firstAd.Category} cost {(firstAd.numOfWords * AdOne.PRICE):C}");



		AdTwo secAd = new AdTwo();

		Console.WriteLine($"The classified ad with {secAd.numOfWords} words in category {secAd.Category} cost {(secAd.numOfWords * AdTwo.PRICE):C}");


	}
}