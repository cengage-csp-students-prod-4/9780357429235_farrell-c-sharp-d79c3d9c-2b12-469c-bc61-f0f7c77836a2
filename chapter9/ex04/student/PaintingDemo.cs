using System;
using static System.Console;
using System.Globalization;
using System.Formats.Asn1;

public class Room
{
public int length;
public int width;
public int height;
public int area;
public int gallons;

public Room(int length, int width, int height)
	{
		area = Area(length,width,height);
		gallons = Gallons(area);

		Console.WriteLine($"You need {gallons} gallon(s) of paint for this {area} area room");
	}

private int Area(int length, int width, int height)
	{
		return (length*height*2) + (width*height*2);
	}

private int Gallons(int area)
	{
		return (int)Math.Ceiling(area / 350.0);
	}


}
class PaintingDemo
{
	static void Main()
	{
		Room[] rooms = new Room[8];

		rooms[0] = new Room(12, 10, 9);
		rooms[1] = new Room(125, 10, 5);
		rooms[2] = new Room(2, 10, 91);
		rooms[3] = new Room(5, 5, 5);
		rooms[4] = new Room(11, 10, 9);
		rooms[5] = new Room(12, 142, 9);
		rooms[6] = new Room(12, 8, 9);
		rooms[7] = new Room(12, 10, 6);

	}
}