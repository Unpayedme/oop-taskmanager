using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading; // Needed for Sleep

namespace TaskTrackerSystem
{
    // Define Delegate
    public delegate void TaskHandler(string message);

    public class TaskManager
    {
        private const string FILE_PATH = "tasks.txt";
        public List<TaskBase> userTasks = new List<TaskBase>(); // Generics
        
        // Define Event
        public event TaskHandler OnTaskUpdated;

        public TaskManager()
        {
            if (!File.Exists(FILE_PATH)) File.Create(FILE_PATH).Close();
        }

        public void LoadTasks(string userId)
        {
            userTasks.Clear();
            string[] lines = File.ReadAllLines(FILE_PATH);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|'); // userID|title|category|deadline|status
                if (parts.Length < 5) continue;

                if (parts[0] == userId)
                {
                    DateTime dt;
                    if (!DateTime.TryParse(parts[3], out dt)) dt = DateTime.Now;

                    TaskBase newTask = null;

                    // Polymorphism in action
                    if (parts[2] == "School") newTask = new SchoolTask(parts[0], parts[1], dt, parts[4]);
                    else if (parts[2] == "Work") newTask = new WorkTask(parts[0], parts[1], dt, parts[4]);
                    else newTask = new PersonalTask(parts[0], parts[1], dt, parts[4]);

                    userTasks.Add(newTask);
                }
            }
        }

        public void AddTask(string userId)
        {
            Console.WriteLine("\n--- ADD NEW TASK ---");

            Console.Write("Enter Title: ");
            string title = Console.ReadLine() ?? "Untitled";
            Thread.Sleep(500); // Delay

            Console.Write("Type (School/Work/Personal): ");
            string rawType = Console.ReadLine() ?? "Personal";
            Thread.Sleep(500); // Delay

            // --- NORMALIZE INPUT ---
            string typeUpper = rawType.Trim().ToUpper(); 
            string finalCategory = "Personal"; 

            if (typeUpper == "SCHOOL" || typeUpper == "S") finalCategory = "School";
            else if (typeUpper == "WORK" || typeUpper == "W") finalCategory = "Work";
            // -----------------------

            Console.Write("Deadline (yyyy-mm-dd): ");
            string dateInput = Console.ReadLine();
            Thread.Sleep(500); // Delay

            DateTime date;
            if (!DateTime.TryParse(dateInput, out date))
            {
                date = DateTime.Now.AddDays(1);
            }

            string line = $"{userId}|{title}|{finalCategory}|{date.ToShortDateString()}|Pending\n";
            File.AppendAllText(FILE_PATH, line);
            
            OnTaskUpdated?.Invoke($"New task '{title}' added successfully.");
            LoadTasks(userId); 
        }

        public void ViewTasks()
        {
            Console.WriteLine("\n--- YOUR TASKS ---");
            if (userTasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            int index = 1;
            foreach (var t in userTasks)
            {
                Console.WriteLine($"{index++}. {t.GetDisplayInfo()}");
            }
        }

        public void UpdateDatabase(string userId, TaskBase taskToEdit, string action)
        {
            string[] allLines = File.ReadAllLines(FILE_PATH);
            List<string> newLines = new List<string>();

            foreach (string line in allLines)
            {
                string[] parts = line.Split('|');
                
                // Match based on UserID and Title
                bool isMatch = parts[0] == userId && parts[1] == taskToEdit.Title;

                if (isMatch)
                {
                    if (action == "DELETE") continue; // Skip (Delete)
                    if (action == "COMPLETE")
                    {
                        parts[4] = "Completed"; 
                        newLines.Add(string.Join("|", parts));
                    }
                    if (action == "EDIT")
                    {
                        Console.Write("Enter New Title: ");
                        string newTitle = Console.ReadLine();
                        Thread.Sleep(500);
                        parts[1] = newTitle;
                        newLines.Add(string.Join("|", parts));
                    }
                }
                else
                {
                    newLines.Add(line); 
                }
            }

            File.WriteAllLines(FILE_PATH, newLines);
            LoadTasks(userId); 
            OnTaskUpdated?.Invoke("Database updated successfully.");
        }

        public void MarkCompleted(string userId)
        {
            ViewTasks(); 
            Console.WriteLine("----------------");
            Console.WriteLine("[0] Go Back");
            Console.Write("Enter ID to complete: ");
            
            string input = Console.ReadLine();
            Thread.Sleep(500); 

            if (input == "0") return; // Go Back

            int id;
            if (int.TryParse(input, out id) && id > 0 && id <= userTasks.Count)
            {
                UpdateDatabase(userId, userTasks[id - 1], "COMPLETE");
            }
            else Console.WriteLine("Invalid ID.");
        }

        public void DeleteTask(string userId)
        {
            ViewTasks(); 
            Console.WriteLine("----------------");
            Console.WriteLine("[0] Go Back");
            Console.Write("Enter ID to delete: ");
            
            string input = Console.ReadLine();
            Thread.Sleep(500);

            if (input == "0") return; // Go Back

            int id;
            if (int.TryParse(input, out id) && id > 0 && id <= userTasks.Count)
            {
                UpdateDatabase(userId, userTasks[id - 1], "DELETE");
            }
            else Console.WriteLine("Invalid ID.");
        }

        public void EditTask(string userId)
        {
            ViewTasks();
            Console.WriteLine("----------------");
            Console.WriteLine("[0] Go Back");
            Console.Write("Enter ID to edit: ");
            
            string input = Console.ReadLine();
            Thread.Sleep(500);

            if (input == "0") return; // Go Back

            int id;
            if (int.TryParse(input, out id) && id > 0 && id <= userTasks.Count)
            {
                UpdateDatabase(userId, userTasks[id - 1], "EDIT");
            }
            else Console.WriteLine("Invalid ID.");
        }

        public void FilterTasks()
        {
            Console.Write("Search/Filter by (Pending/Completed/School...): ");
            string key = Console.ReadLine() ?? "";
            Thread.Sleep(500);

            var filtered = userTasks.Where(t => 
                t.Status.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || 
                t.Category.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || 
                t.Title.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            Console.WriteLine("\n--- SEARCH RESULTS ---");
            foreach(var t in filtered)
            {
                Console.WriteLine(t.GetDisplayInfo());
            }
        }
    }
}