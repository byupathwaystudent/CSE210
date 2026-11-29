
using System;
using System.Threading;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        StartActivity();

        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            Console.WriteLine();
            Console.WriteLine("Breathe in...");
            ShowCountDown(4);

            Console.WriteLine();
            Console.WriteLine("Breathe out...");
            ShowCountDown(4);
        }

        EndActivity();
    }
}
