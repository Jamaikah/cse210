public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    public GoalManager()
    {
        _score = 0;
    }

    public void Start()
    {
        int choice = 0;

        while (choice != 6)
        {
            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("   1. Create New Goal");
            Console.WriteLine("   2. List Goals");
            Console.WriteLine("   3. Save Goals");
            Console.WriteLine("   4. Load Goals");
            Console.WriteLine("   5. Record Event");
            Console.WriteLine("   6. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                CreateGoal();
            }

            else if (choice == 2)
            {
                ListGoalDetails();
            }

            else if (choice == 3)
            {
                SaveGoals();
            }

            else if (choice == 4)
            {
                LoadGoals();
            }

            else if (choice == 5)
            {
                RecordEvent();
            }

            else if (choice == 6)
            {
                break;
            }

            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }

        }
    }

    public void DisplayPlayerInfo()
    {
        string title = "Seeker";
        string rankDescription = "You have begun your journey. Every step counts.";
        string quote = "Start small, start today.";

        if (_score >= 5000)
        {
            title = "Faithful Servant";
            rankDescription = "Congratulations! You have endured to the end and serve with a full heart.";
            quote = "Keep going. The journey is the reward.";
        }
        else if (_score >= 3000)
        {
            title = "Covenant Keeper";
            rankDescription = "Your promises are steady, and your commitment is clear.";
            quote = "Faithfulness is built one day at a time.";
        }
        else if (_score >= 1500)
        {
            title = "Steward";
            rankDescription = "You carry your responsibilities with care and consistency.";
            quote = "Small efforts, repeated, become great things.";
        }
        else if (_score >= 700)
        {
            title = "Pathfinder";
            rankDescription = "Keep up! You have found your direction and are making real progress.";
            quote = "Progress beats perfection.";
        }
        else if (_score >= 250)
        {
            title = "Disciple";
            rankDescription = "Nice! You are building habits that will carry you forward.";
            quote = "Consistency is your quiet strength.";
        }

        Console.WriteLine($"You have {_score} points. Rank: {title}");
        Console.WriteLine(rankDescription);
        Console.WriteLine($"\"{quote}\"");
    }

    public void ListGoalNames()
    {
        int goalNumber = 1;
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{goalNumber}. {goal.GetDetailsString()}");
            goalNumber++;
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        int goalNumber = 1;
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{goalNumber}. {goal.GetDetailsString()}");
            goalNumber++;
        }

        Console.WriteLine();
    }

    public void CreateGoal()
    {
        Console.WriteLine("The type of Goals are:");
        Console.WriteLine("   1. Simple Goal");
        Console.WriteLine("   2. Eternal Goal");
        Console.WriteLine("   3. Checklist Goal");
        Console.WriteLine("   4. Return");
        Console.Write("Which type of goal would you like to create? ");
        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("What is the amount of points associated with this goal? ");
            string points = Console.ReadLine();
            Console.WriteLine();

            SimpleGoal goal = new SimpleGoal(name, description, points);
            _goals.Add(goal);
        }

        else if (choice == 2)
        {
            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("What is the amount of points associated with this goal? ");
            string points = Console.ReadLine();
            Console.WriteLine();

            EternalGoal goal = new EternalGoal(name, description, points);
            _goals.Add(goal);
        }

        else if (choice == 3)
        {
            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine();

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine();

            Console.Write("What is the amount of points associated with this goal? ");
            string points = Console.ReadLine();

            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it many times? ");
            int bonus = int.Parse(Console.ReadLine());
            Console.WriteLine();

            ChecklistGoal goal = new ChecklistGoal(name, description, points, target, bonus);
            _goals.Add(goal);
        }

        else if (choice == 4)
        {
            return;
        }

        else
        {
            Console.WriteLine("Invalid choice. Please try again.");
        }
    }

    public void RecordEvent()
    {
        Console.WriteLine("The goals are:");
        int goalNumber = 1;
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{goalNumber}. {goal.GetDetailsString()}");
            goalNumber++;

        }

        Console.WriteLine();

        Console.Write("Which goal did you accomplish? ");
        int number = int.Parse(Console.ReadLine()) - 1;
        Console.WriteLine();

        Goal accomplished = _goals[number];

        if (accomplished.IsComplete())
        {
            Console.WriteLine("That goal is already complete. No points awarded");
            return;
        }

        accomplished.RecordEvent();
        int pointsEarned = accomplished.GetPointsEarned();
        _score += pointsEarned;

        Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();
        Console.WriteLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();
        Console.WriteLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("That file was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];

            if (line == "")
            {
                continue;
            }

            string[] parts = line.Split(":", 2);
            string goalType = parts[0];
            string[] fields = parts[1].Split("|");



            if (goalType == "SimpleGoal")
            {
                bool isComplete = bool.Parse(fields[3]);
                _goals.Add(new SimpleGoal(fields[0], fields[1], fields[2], isComplete));
            }
            else if (goalType == "EternalGoal")
            {
                _goals.Add(new EternalGoal(fields[0], fields[1], fields[2]));
            }
            else if (goalType == "ChecklistGoal")
            {
                int bonus = int.Parse(fields[3]);
                int target = int.Parse(fields[4]);
                int amountCompleted = int.Parse(fields[5]);
                _goals.Add(new ChecklistGoal(fields[0], fields[1], fields[2], target, bonus, amountCompleted));
            }
        }
    }

}