
using System;
using System.Collections.Generic;

class Program
{
    static List<string> tasks = new List<string>();

    static void Main(string[] args)
    {
        Console.WriteLine("=== MiniChecklist ===");
        Console.WriteLine("Your little task manager!");
        Console.WriteLine();

        bool running = true;

        while (running)
        {
            ShowMenu();

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddTask();
                    break;

                case "2":
                    ShowTasks();
                    break;

                case "3":
                    CompleteTask();
                    break;

                case "4":
                    ShowRemainingTasks();
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
        }

        Console.WriteLine("Goodbye!");
    }

    static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Add a task");
        Console.WriteLine("2. Show all tasks");
        Console.WriteLine("3. Complete a task");
        Console.WriteLine("4. Show remaining tasks");
        Console.WriteLine("5. Exit");
    }

    static void AddTask()
    {
        Console.Write("Enter a task: ");

        string newTask = Console.ReadLine() ?? "";

        tasks.Add(newTask);

        Console.WriteLine("Task added!");
    }

    static void ShowTasks()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks available!");
            return;
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tasks[i]}");
        }
    }

    static void CompleteTask()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("There are no tasks to complete!");
            return;
        }

        Console.WriteLine("Tasks:");

        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tasks[i]}");
        }

        Console.Write("Enter the task number you want to complete: ");

        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int taskNumber))
        {
            if (taskNumber >= 1 && taskNumber <= tasks.Count)
            {
                tasks.RemoveAt(taskNumber - 1);
                Console.WriteLine("Task completed!");
            }
            else
            {
                Console.WriteLine("Invalid task number!");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid number!");
        }
    }

    static void ShowRemainingTasks()
    {
        Console.WriteLine($"You have {tasks.Count} remaining tasks.");
    }
}

