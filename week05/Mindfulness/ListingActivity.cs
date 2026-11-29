
using System;
using System.Collections.Generic;

class ListingActivity : Activity
{
    public ListingActivity()
        : base("Listing Activity", "This activity will help you focus on the good things in your life by asking you to list as many things as you can in a certain area.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        string[] prompts =
        {
            "Who are people that you appreciate?",
            "What are personal strengths you have?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "What are things that you are grateful for?"
        };

        Random random = new Random();
        string prompt = prompts[random.Next(prompts.Length)];

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();
        Console.WriteLine();

        List<string> responses = new List<string>();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string answer = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(answer))
            {
                responses.Add(answer);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {responses.Count} items!");

        DisplayEndingMessage();
    }
}
