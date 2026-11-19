using System;
// I added a retry method in Scripture.cs and an input here in Program.cs so that the user can start over in case they might forget the word/s while memorizing it.
class Program
{
    static void Main(string[] args)
    {
        Reference chapter = new Reference("Moroni", 7, 42, 43);
        Scripture verse = new Scripture(chapter, "Wherefore, if a man have faith he must needs have hope; for without faith there cannot be any hope. And again, behold I say unto you that he cannot have faith and hope, save he shall be meek, and lowly of heart.");

        Random random = new Random();

        while (true)
        {
            Console.Clear();
            Console.WriteLine(verse.GetDisplayText());

            if (verse.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine();
            Console.WriteLine("Press Enter to continue, type 'retry' to start over, or 'quit' to finish.");
            string input = Console.ReadLine().ToLower();

            if (input == "quit")
            {
                break;
            }
            
            // What i've done to exceed the requirements
            if (input == "retry")
            {
                verse.Reset();
                continue;
            }

            int numberToHide = random.Next(1, 4);
            verse.HideRandomWords(numberToHide);
        }
    }
}