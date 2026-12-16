
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private Random _random;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area."
        )
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
    }

    public override void Run()
    {
        StartActivity();

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();

        int index = _random.Next(_prompts.Count);

        Console.WriteLine($"--- {_prompts[index]} ---");

        Console.WriteLine();
        Console.WriteLine("You may begin in:");

        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine("Start listing your answers. Press ENTER after each item.");
        Console.WriteLine();

        int count = 0;
        StringBuilder currentItem = new StringBuilder();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < endTime)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    if (currentItem.Length > 0)
                    {
                        count++;
                        currentItem.Clear();
                    }

                    Console.WriteLine();
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (currentItem.Length > 0)
                    {
                        currentItem.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    currentItem.Append(key.KeyChar);
                    Console.Write(key.KeyChar);
                }
            }

            Thread.Sleep(50);
        }

        // Count the last response even if ENTER was not pressed.
        if (currentItem.Length > 0)
        {
            count++;
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine($"You listed {count} items!");

        EndActivity();
    }
}
