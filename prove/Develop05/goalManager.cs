
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private int _nextAchievement;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _nextAchievement = 1000;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {_score} points.");
            Console.WriteLine($"Current Level: {GetLevel()}");

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoals();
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
                    running = false;
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    private int GetLevel()
    {
        return (_score / 1000) + 1;
    }

    private void AddPoints(int points)
    {
        _score += points;

        if (_score < 0)
        {
            _score = 0;
        }

        while (_score >= _nextAchievement)
        {
            Console.WriteLine();
            Console.WriteLine("********************************");
            Console.WriteLine("ACHIEVEMENT UNLOCKED!");
            Console.WriteLine($"You earned 100 bonus points!");
            Console.WriteLine("********************************");

            _score += 100;
            _nextAchievement += 1000;
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.WriteLine("4. Negative Goal");

        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        int points = ReadNumber("How many points is this goal worth? ", 1);

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;

            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;

            case "3":
                int target = ReadNumber("How many times must this goal be completed? ", 1);
                int bonus = ReadNumber("How many bonus points will you receive? ", 0);

                _goals.Add(
                    new ChecklistGoal(name, description, points, target, bonus)
                );
                break;

            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;

            default:
                Console.WriteLine("Invalid goal type. Goal was not created.");
                break;
        }
    }

    private int ReadNumber(string message, int minimum)
    {
        int number;

        Console.Write(message);

        while (!int.TryParse(Console.ReadLine(), out number) || number < minimum)
        {
            Console.Write($"Please enter a number of at least {minimum}: ");
        }

        return number;
    }

    private void ListGoals()
    {
        Console.WriteLine();
        Console.WriteLine("Your Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You haven't created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        ListGoals();

        if (_goals.Count == 0)
        {
            return;
        }

        int choice = ReadNumber("Which goal did you accomplish? ", 1);

        if (choice > _goals.Count)
        {
            Console.WriteLine("That goal does not exist.");
            return;
        }

        Goal goal = _goals[choice - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal has already been completed!");
            return;
        }

        int points = goal.RecordEvent();

        AddPoints(points);

        Console.WriteLine();
        Console.WriteLine($"You earned {points} points!");

        if (points < 0)
        {
            Console.WriteLine("Try again! You can get back on track.");
        }

        Console.WriteLine($"Your total score is now {_score}.");
    }

    private void SaveGoals()
    {
        using (StreamWriter output = new StreamWriter("goals.txt"))
        {
            output.WriteLine(_score);
            output.WriteLine(_nextAchievement);

            foreach (Goal goal in _goals)
            {
                output.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved successfully!");
    }

    private void LoadGoals()
    {
        if (!File.Exists("goals.txt"))
        {
            Console.WriteLine("No saved goals were found.");
            return;
        }

        string[] lines = File.ReadAllLines("goals.txt");

        if (lines.Length < 2 ||
            !int.TryParse(lines[0], out int loadedScore) ||
            !int.TryParse(lines[1], out int loadedAchievement))
        {
            Console.WriteLine("The save file is invalid.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();

        try
        {
            for (int i = 2; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                string[] parts = lines[i].Split('|');

                string name = Decode(parts[1]);
                string description = Decode(parts[2]);
                int points = int.Parse(parts[3]);

                switch (parts[0])
                {
                    case "SimpleGoal":
                        SimpleGoal simple = new SimpleGoal(name, description, points);
                        if (bool.Parse(parts[4]))
                        {
                            simple.RecordEvent();
                        }
                        loadedGoals.Add(simple);
                        break;

                    case "EternalGoal":
                        loadedGoals.Add(
                            new EternalGoal(name, description, points)
                        );
                        break;

                    case "ChecklistGoal":
                        int completed = int.Parse(parts[4]);
                        int target = int.Parse(parts[5]);
                        int bonus = int.Parse(parts[6]);

                        ChecklistGoal checklist = new ChecklistGoal(
                            name, description, points, target, bonus
                        );

                        for (int j = 0; j < completed; j++)
                        {
                            checklist.RecordEvent();
                        }

                        loadedGoals.Add(checklist);
                        break;

                    case "NegativeGoal":
                        int recorded = int.Parse(parts[4]);

                        NegativeGoal negative = new NegativeGoal(
                            name, description, points
                        );

                        for (int j = 0; j < recorded; j++)
                        {
                            negative.RecordEvent();
                        }

                        loadedGoals.Add(negative);
                        break;
                }
            }
        }
        catch (Exception)
        {
            Console.WriteLine("The save file contains invalid goal data.");
            return;
        }

        _score = loadedScore;
        _nextAchievement = loadedAchievement;
        _goals = loadedGoals;

        Console.WriteLine("Goals loaded successfully!");
    }

    private string Decode(string value)
    {
        return Encoding.UTF8.GetString(
            Convert.FromBase64String(value)
        );
    }
}
