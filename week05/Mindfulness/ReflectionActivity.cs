
using System;
using System.Collections.Generic;

class ReflectionActivity : Activity
{
    private List<string> _questions;
    private Random _random;

    public ReflectionActivity()
        : base("Reflection Activity", "This activity will help you reflect on times when you have shown strength and resilience. Think about the experience and how it has helped you.")
    {
        _random = new Random();

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "What did you learn about yourself?",
            "How did you feel when it was complete?",
            "What made this experience different from other experiences?",
            "What can you learn from this experience?",
            "How did you show strength during this experience?",
            "What would you do differently next time?",
            "How can you use this experience in the future?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        string[] prompts =
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you accomplished something important.",
            "Think of a time when you showed courage."
        };

        string prompt = prompts[_random.Next(prompts.Length)];

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");
        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            if (_questions.Count == 0)
            {
                _questions = new List<string>
                {
                    "Why was this experience meaningful to you?",
                    "What did you learn about yourself?",
                    "How did you feel when it was complete?",
                    "What made this experience different from other experiences?",
                    "What can you learn from this experience?",
                    "How did you show strength during this experience?",
                    "What would you do differently next time?",
                    "How can you use this experience in the future?"
                };
            }

            int index = _random.Next(_questions.Count);
            string question = _questions[index];
            _questions.RemoveAt(index);

            Console.WriteLine(question);
            ShowSpinner(5);
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}
