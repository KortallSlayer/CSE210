
using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Random _random;

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life."
        )
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };
    }

    public override void Run()
    {
        StartActivity();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();

        int promptIndex = _random.Next(_prompts.Count);
        Console.WriteLine($"--- {_prompts[promptIndex]} ---");

        Console.WriteLine();
        Console.WriteLine("When you have something in mind, consider each of these questions.");

        List<string> availableQuestions = new List<string>(_questions);

        while (DateTime.Now < endTime)
        {
            if (availableQuestions.Count == 0)
            {
                availableQuestions = new List<string>(_questions);
            }

            int index = _random.Next(availableQuestions.Count);

            Console.WriteLine();
            Console.WriteLine(availableQuestions[index]);

            availableQuestions.RemoveAt(index);

            ShowSpinnerWhileTimeRemains(endTime);
        }

        EndActivity();
    }

    private void ShowSpinnerWhileTimeRemains(DateTime endTime)
    {
        string[] animation = { "|", "/", "-", "\\" };
        int index = 0;

        DateTime pauseEnd = DateTime.Now.AddSeconds(5);

        if (pauseEnd > endTime)
        {
            pauseEnd = endTime;
        }

        while (DateTime.Now < pauseEnd)
        {
            Console.Write(animation[index]);
            System.Threading.Thread.Sleep(250);
            Console.Write("\b \b");

            index = (index + 1) % animation.Length;
        }
    }
}
