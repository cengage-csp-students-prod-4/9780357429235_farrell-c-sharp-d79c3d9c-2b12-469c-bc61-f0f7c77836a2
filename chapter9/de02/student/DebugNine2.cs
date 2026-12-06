// Creates a Breakfast class
// and instantiates an object
// Displays Breakfast special information
using System;
using static System.Console;
using System.Globalization;
class DebugNine2
{
   static void Main()
   {
      Breakfast special = new Breakfast("French Toast", 4.99);
      //Display the info about breakfast
      WriteLine(special.INFO);
      // then display today's special
      WriteLine($"Today we are having {special.name} for {special.price}",
         special.name, special.price.ToString("C2", CultureInfo.GetCultureInfo("en-US")));
  }
}
public class Breakfast
{
   public string INFO = "Breakfast is the most important meal of the day.";
   public string name {get; set;}
   public double price {get; set;}
   // Breakfast constructor requires a
   // name, e.g "French toast", and a price
   public Breakfast(string name, double price)
   {
       this.name = name;
       this.price = price;

   }
}
