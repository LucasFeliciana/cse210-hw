using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();

            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");

            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    SaveGoals();
                    break;

                case "4":
                    LoadGoals();
                    break;

                case "5":
                    RecordEvent();
                    break;

                case "6":
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
   public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {GetLevel()} - {GetLevelTitle()}");

        DisplayProgressBar();
    }
    private int GetLevel()
    {
        if (_score >= 8000)
            return 6;
        else if (_score >= 4000)
            return 5;
        else if (_score >= 2000)
            return 4;
        else if (_score >= 1000)
            return 3;
        else if (_score >= 500)
            return 2;
        else
            return 1;
    }
    private string GetLevelTitle()
    {
        switch (GetLevel())
        {
            case 1:
                return "Beginner";
            case 2:
                return "Explorer";
            case 3:
                return "Achiever";
            case 4:
                return "Champion";
            case 5:
                return "Master";
            case 6:
                return "Legend";
            default:
                return "Unknown";
        }
    }

    private int GetNextLevelPoints()
    {
        switch (GetLevel())
        {
            case 1:
                return 500;
            case 2:
                return 1000;
            case 3:
                return 2000;
            case 4:
                return 4000;
            case 5:
                return 8000;
            default:
                return 8000;
        }
    }

    private void DisplayProgressBar()
    {
        if (GetLevel() == 6)
        {
            Console.WriteLine("[####################] 100%");
            Console.WriteLine("Maximum level reached!");
            return;
        }

        int[] levelThresholds = { 0, 500, 1000, 2000, 4000, 8000 };

        int currentLevelPoints = levelThresholds[GetLevel() - 1];
        int nextLevelPoints = GetNextLevelPoints();

        double progress = (double)(_score - currentLevelPoints) /
                        (nextLevelPoints - currentLevelPoints);

        int filled = (int)(progress * 20);
        int empty = 20 - filled;

        string progressBar = new string('#', filled) +
                            new string('-', empty);

        Console.WriteLine($"[{progressBar}] {progress:P0}");

        Console.WriteLine($"{nextLevelPoints - _score} points until the next level.");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet.");
            return;
        }

        Console.WriteLine("\nThe goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");

        Console.Write("Which type of goal would you like to create? ");
        string goalType = Console.ReadLine();

        if (goalType != "1" && goalType != "2" && goalType != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");

        if (!int.TryParse(Console.ReadLine(), out int points) || points <= 0)
        {
            Console.WriteLine("Invalid amount of points.");
            return;
        }

        switch (goalType)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;

            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;

            case "3":
                Console.Write("How many times does this goal need to be accomplished? ");

                if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
                {
                    Console.WriteLine("Invalid target.");
                    return;
                }

                Console.Write("What is the bonus for accomplishing it? ");

                if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
                {
                    Console.WriteLine("Invalid bonus.");
                    return;
                }

                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet.");
            return;
        }

        Console.WriteLine("\nThe goals are:");
        ListGoalNames();

        Console.Write("Which goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int choice) ||
            choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal.");
            return;
        }

        Goal selectedGoal = _goals[choice - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal is already completed.");
            return;
        }

        int previousLevel = GetLevel();

        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine($"Congratulations! You have earned {earnedPoints} points!");

        if (GetLevel() > previousLevel)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\n************************************");
            Console.WriteLine("            LEVEL UP!");
            Console.WriteLine($"You are now Level {GetLevel()} - {GetLevelTitle()}!");
            Console.WriteLine("************************************\n");

            Console.ResetColor();
        }

        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved successfully!");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            int loadedScore = int.Parse(lines[0]);

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split("~|~");

                string goalType = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                switch (goalType)
                {
                    case "SimpleGoal":
                        bool isComplete = bool.Parse(parts[4]);

                        loadedGoals.Add(new SimpleGoal(
                            name, description, points, isComplete
                        ));
                        break;

                    case "EternalGoal":
                        loadedGoals.Add(new EternalGoal(
                            name, description, points
                        ));
                        break;

                    case "ChecklistGoal":
                        int target = int.Parse(parts[4]);
                        int bonus = int.Parse(parts[5]);
                        int amountCompleted = int.Parse(parts[6]);

                        loadedGoals.Add(new ChecklistGoal(
                            name, description, points,
                            target, bonus, amountCompleted
                        ));
                        break;

                    default:
                        throw new FormatException("Invalid goal type.");
                }
            }

            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine("Goals loaded successfully!");
        }
        catch (Exception)
        {
            Console.WriteLine("Error loading goals. Invalid file format.");
        }
    }
}