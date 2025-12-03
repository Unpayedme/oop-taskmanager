using System;
using System.Threading; // Needed for the delays

namespace TaskTrackerSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            AuthSystem auth = new AuthSystem();
            TaskManager taskManager = new TaskManager();
            
            // --- FIX: SUBSCRIBE HERE (ONLY ONCE) ---
            taskManager.OnTaskUpdated += (msg) => Console.WriteLine($"\n[NOTIFICATION]: {msg}");
            // ---------------------------------------

            User currentUser = null;

            while (true)
            {
                if (currentUser == null)
                {
                    Console.Clear();
                    Console.WriteLine("=== TASK TRACKER SYSTEM ===");
                    Console.WriteLine("1. Register");
                    Console.WriteLine("2. Login");
                    Console.WriteLine("3. Exit");
                    
                    Thread.Sleep(500); 
                    Console.Write("Select: ");
                    string choice = Console.ReadLine();
                    Thread.Sleep(500); 

                    switch (choice)
                    {
                        case "1":
                            auth.Register();
                            break;
                        case "2":
                            currentUser = auth.Login();
                            if (currentUser != null)
                            {
                                // Only load tasks here (Subscription is already done above)
                                taskManager.LoadTasks(currentUser.UserID);
                            }
                            break;
                        case "3":
                            Environment.Exit(0);
                            break;
                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine($"\n--- Welcome, {currentUser.Username} ---");
                    Console.WriteLine("1. Add Task");
                    Console.WriteLine("2. View My Tasks");
                    Console.WriteLine("3. Edit Task");
                    Console.WriteLine("4. Delete Task");
                    Console.WriteLine("5. Mark Completed");
                    Console.WriteLine("6. Filter/Search");
                    Console.WriteLine("7. Logout & Save");
                    
                    Console.Write("Select: ");
                    string choice = Console.ReadLine();
                    Thread.Sleep(500); 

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
                                currentUser = null; // Logout
                                Console.WriteLine("Logged out successfully.");
                                break;
                            default: Console.WriteLine("Invalid choice."); break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
        }
    }
}