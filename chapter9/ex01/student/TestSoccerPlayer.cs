using System;
using static System.Console;
using System.Globalization;
using System.Runtime.CompilerServices;

public class SoccerPlayer
{
	public string name = "Gerard Way";
	public int jerseyNum = 1;
	public int goals = 4;
	public int assists = 999;
}
class TestSoccerPlayer
{
	static void Main()
	{
		SoccerPlayer myPlayer = new SoccerPlayer();

		Console.WriteLine(myPlayer.name);
		Console.WriteLine(myPlayer.jerseyNum);
		Console.WriteLine(myPlayer.goals);
		Console.WriteLine(myPlayer.assists);
	}
}