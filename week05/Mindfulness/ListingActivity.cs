
using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private Random _random;
    private int _count;

    public ListingActivity()
        : base("Listing Activity",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can.")
    {
        _random = new Random();
        _count = 0;

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
    }

    public void Run()
    {
        StartActivity();

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");

        int index = _random.Next(_prompts.Count);
        Console.WriteLine(_prompts[index]);

        Console.WriteLine();
        Console.WriteLine("Think about the prompt.");
        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine("Start listing your answers.");
        Console.WriteLine("Press Enter after each answer.");

        DateTime startTime = DateTime.Now;
        _count = 0;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            Console.Write("> ");
            string answer = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(answer))
            {
                _count++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {_count} items.");

        EndActivity();
    }
}
