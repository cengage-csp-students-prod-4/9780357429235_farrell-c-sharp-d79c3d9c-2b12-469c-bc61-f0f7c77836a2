using System;
using static System.Console;
using System.Globalization;
using System.Formats.Asn1;

public class Room
{
private int length;
private int width;
private int height;
private int area;
private int gallons;

public Room(int length, int width, int height)
	{
		this.length = length;
		this.width = width;
		this.height = height;


		area = calcArea(length,width,height);
		gallons = calcGallons(area);

	}

private int calcArea(int length, int width, int height)
	{
		return (length*height*2) + (width*height*2);
	}

private int calcGallons(int area)
	{
		return (int)Math.Ceiling(area / 350.0);
	}


public int Area
	{
		get {return area;}
	}
public int Gallons
	{
		get {return gallons;}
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


		for (int i = 0; i < 8; i++){
			Console.WriteLine(rooms[i].Area);
			Console.WriteLine(rooms[i].Gallons);
		}

	}
}