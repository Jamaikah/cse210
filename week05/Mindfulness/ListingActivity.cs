using System.Collections;
using System.Diagnostics;

public class ListingActivity : Activity
{
    protected int _count;
    protected List<string> _prompts = new List<string>()
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?",
    };

    public ListingActivity() : base("Listing", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.", 0)
    {
    }

    public void Run()
    {
        Console.Clear();

        DisplayStartingMessage();

        GetRandomPrompt();

        List<string> lists = GetListFromUser();
        _count = lists.Count;
        Console.WriteLine($"You listed {_count} items!");

        Console.WriteLine();
        
        DisplayEndingMessage();

        Console.Clear();
    }

    public void GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($"---- {_prompts[index]} ----");

        Console.WriteLine("You may begin in: ");
        ShowCountDown(5);
    }
    
    public List<string> GetListFromUser()
    {
        List<string> lists = new List<string>();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string list = Console.ReadLine();
            lists.Add(list);
        }

        return lists;
    }
}