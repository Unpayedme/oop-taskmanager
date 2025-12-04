using System;
using System.Threading; // Used for the 0.5s delays

namespace TaskTrackerSystem
{
    // Class: Program
    // Purpose: Controls the main flow of the application and the user menu.
    class Program
    {
        static void Main(string[] args)
        {
            // Initialize the System Components
            AuthSystem auth = new AuthSystem();
            TaskManager taskManager = new TaskManager();
            
            // Subscribe to the Event (Display notifications when tasks are saved)
            taskManager.OnTaskUpdated += (msg) => Console.WriteLine($"\n          [NOTIFICATION]: {msg}");

            User currentUser = null; // Stores the logged-in user

            // Infinite Loop for the Application
            while (true)
            {
                // STATE 1: User is NOT Logged In
                if (currentUser == null)
                {
                    Console.Clear();
                    Console.WriteLine("\n\n");
                    Console.WriteLine("          === TASK TRACKER SYSTEM ===");
                    Console.WriteLine("          1. Register");
                    Console.WriteLine("          2. Login");
                    Console.WriteLine("          3. Exit");
                    
                    Console.Write("          Select: ");
                    string choice = Console.ReadLine();
                    Thread.Sleep(500); // Delay for effect

                    switch (choice)
                    {
                        case "1":
                            auth.Register(); // Call Register Function
                            break;
                        case "2":
                            currentUser = auth.Login(); // Call Login Function
                            if (currentUser != null)
                            {
                                // If login successful, load their tasks immediately
                                taskManager.LoadTasks(currentUser.UserID);
                            }
                            break;
                        case "3":
                            Environment.Exit(0); // Close App
                            break;
                        default:
                            Console.WriteLine("          Invalid option.");
                            break;
                    }
                    Console.WriteLine("\n          Press any key to continue...");
                    Console.ReadKey();
                }
                // STATE 2: User IS Logged In
                else
                {
                    Console.WriteLine($"\n          --- Welcome, {currentUser.Username} ---");
                    Console.WriteLine("          1. Add Task");
                    Console.WriteLine("          2. View My Tasks");
                    Console.WriteLine("          3. Edit Task");
                    Console.WriteLine("          4. Delete Task");
                    Console.WriteLine("          5. Mark Completed");
                    Console.WriteLine("          6. Filter/Search");
                    Console.WriteLine("          7. Logout & Save");
                    
                    Console.Write("          Select: ");
                    string choice = Console.ReadLine();
                    Thread.Sleep(500); // Delay for effect

                    try
                    {
                        switch (choice)
                        {
                            case "1": taskManager.AddTask(currentUser.UserID); break;
                            case "2": taskManager.ViewTasks(); break;
                            case "3": taskManager.EditTask(currentUser.UserID); break;
                            case "4": taskManager.DeleteTask(currentUser.UserID); break;
                            case "5": taskManager.MarkCompleted(currentUser.UserID); break;
                            case "6": taskManager.FilterTasks(); break;
                            case "7": 
                                currentUser = null; // Logout logic
                                Console.WriteLine("          Logged out successfully.");
                                break;
                            default: Console.WriteLine("          Invalid choice."); break;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Exception Handling to prevent crashes
                        Console.WriteLine($"          Error: {ex.Message}");
                    }
                }
            }
        }
    }
}