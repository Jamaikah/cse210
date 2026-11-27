using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.", 0)
    {
    }
    
    public void Run()
    {
        Console.Clear();

        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine("Breathe in...");
            ShowCountDown(4);
            Console.Write("\b \b");

            Console.WriteLine();

            Console.WriteLine("Breathe out...");
            ShowCountDown(6);
            Console.Write("\b \b");

            Console.WriteLine();
        }


        DisplayEndingMessage();

        Console.Clear();
    }
}