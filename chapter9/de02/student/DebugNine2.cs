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
      Breakfast special = new Breakfast("French toast", 4.99);
      //Display the info about breakfast
      WriteLine(Breakfast.INFO);
      // then display today's special
      WriteLine($"Today we are having {special.Name} for " + special.Price.ToString("C2", CultureInfo.GetCultureInfo("en-US")));
  }
}
public class Breakfast
{
   public const string INFO = 
   "Breakfast is the most important meal of the day.";
   public string Name {get; set;}
   public double Price {get; set;}
   // Breakfast constructor requires a
   // name, e.g "French toast", and a price
   public Breakfast(string name, double price)
   {
       this.Name = name;
       this.Price = price;

   }
}
