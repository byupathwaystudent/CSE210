
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        List<string> activityHistory = new List<string>();

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflection activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. View activity history");
            Console.WriteLine("5. Quit");
            Console.WriteLine();
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            Activity activity = null;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    ((BreathingActivity)activity).Run();
                    break;

                case "2":
                    activity = new ReflectionActivity();
                    ((ReflectionActivity)activity).Run();
                    break;

                case "3":
                    activity = new ListingActivity();
                    ((ListingActivity)activity).Run();
                    break;

                case "4":
                    ViewHistory(activityHistory);
                    break;

                case "5":
                    running = false;
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    ThreadPause();
                    break;
            }

            if (activity != null)
            {
                string record = $"{activity.GetName()} - {activity.GetDuration()} seconds - {DateTime.Now}";
                activityHistory.Add(record);
                File.AppendAllText("mindfulness_history.txt", record + Environment.NewLine);
            }
        }
    }

    static void ViewHistory(List<string> activityHistory)
    {
        Console.Clear();
        Console.WriteLine("Activity History");
        Console.WriteLine();

        string fileName = "mindfulness_history.txt";

        if (File.Exists(fileName))
        {
            string[] records = File.ReadAllLines(fileName);

            if (records.Length == 0)
            {
                Console.WriteLine("No activities completed yet.");
            }
            else
            {
                foreach (string record in records)
                {
                    Console.WriteLine(record);
                }
            }
        }
        else
        {
            Console.WriteLine("No activity history found.");
        }

        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }

    static void ThreadPause()
    {
        System.Threading.Thread.Sleep(1500);
    }
}
