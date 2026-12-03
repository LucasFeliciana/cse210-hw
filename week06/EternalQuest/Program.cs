// Exceeding requirements:
// I added a level system based on the player's score.Each level has a different title.I also added a progress bar to show how close the player
// is to the next level. When the player levels up, the program displays a special message in green.
using System;
class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}