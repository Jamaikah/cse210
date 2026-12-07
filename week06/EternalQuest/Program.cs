using System;

// For showing creativity and exceeding requirements, I added titles/ranks that change as the score grows.
// Each rank shows a short description and a motivational quote.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}