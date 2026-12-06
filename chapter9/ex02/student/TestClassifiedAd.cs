using System;
using static System.Console;
using System.Globalization;
public class ClassifiedAd
{
	public string Category {get; set;}
	public int Words {get; set;}
	public double Price{get {return Words * 0.09;} }
}

class TestClassifiedAd
{
	static void Main()
	{
		ClassifiedAd ad1 = new ClassifiedAd();

		ad1.Category = "Help Wanted";
		ad1.Words = 60;

		Console.WriteLine($"The classified ad with {ad1.Words} words in category {ad1.Category} costs "+ ad1.Price.ToString("C", CultureInfo.GetCultureInfo("en-US")));		
	
		ClassifiedAd ad2 = new ClassifiedAd();

		ad2.Category = "Used Car";
		ad2.Words = 100;

		Console.WriteLine($"The classified ad with {ad2.Words} words in category {ad2.Category} costs " + ad2.Price.ToString("C", CultureInfo.GetCultureInfo("en-US")));

	}
}