using System;
using static System.Console;
using System.Globalization;
class TestSoccerPlayer
{
	string name = "Patrick Stump";
	int jerseyNum = 1;
	int goals = 13;
	int assisits = 240;
	static void Main()
	{
		TestSoccerPlayer SoccerPlayer = new TestSoccerPlayer();
		Console.WriteLine(SoccerPlayer.name);
		Console.WriteLine(SoccerPlayer.jerseyNum);
		Console.WriteLine(SoccerPlayer.goals);
		Console.WriteLine(SoccerPlayer.assisits);

	}
}