using System;
using static System.Console;
using System.Globalization;
using System.Runtime.CompilerServices;

public class SoccerPlayer
{
	public string Name = "Gerard Way";
	public int JerseyNum = 1;
	public int Goals = 4;
	public int Assists = 999;
}
class TestSoccerPlayer
{
	static void Main()
	{
		SoccerPlayer myPlayer = new SoccerPlayer();

		Console.WriteLine(myPlayer.Name);
		Console.WriteLine(myPlayer.JerseyNum);
		Console.WriteLine(myPlayer.Goals);
		Console.WriteLine(myPlayer.Assists);
	}
}