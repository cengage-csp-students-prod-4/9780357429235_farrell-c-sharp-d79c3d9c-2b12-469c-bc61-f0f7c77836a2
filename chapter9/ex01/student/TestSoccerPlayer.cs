using System;
using static System.Console;
using System.Globalization;
class SoccerPlayer
{
	string name = "Patrick Stump";
	int jerseyNum = 1;
	int goals = 13;
	int assisits = 240;
	static void Main()
	{
		SoccerPlayer player = new SoccerPlayer();
		Console.WriteLine(player.name);
		Console.WriteLine(player.jerseyNum);
		Console.WriteLine(player.goals);
		Console.WriteLine(player.assisits);

	}
}