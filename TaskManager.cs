using System;
using System.Collections.Generic; // Used for List<T>
using System.IO;
using System.Linq; // Used for Lambda Expressions
using System.Threading;

namespace TaskTrackerSystem
{
    // Delegate for Event Handling
    public delegate void TaskHandler(string message);

    // Class: TaskManager
    // Purpose: Handles Adding, Viewing, Editing, and Deleting tasks
    public class TaskManager
    {
        private const string FILE_PATH = "tasks.txt";
        public List<TaskBase> userTasks = new List<TaskBase>(); // Generic List
        
        // Event trigger when tasks are updated
        public event TaskHandler OnTaskUpdated;

        public TaskManager()
        {
            if (!File.Exists(FILE_PATH)) File.Create(FILE_PATH).Close();
        }

        // Function: LoadTasks
        // Purpose: Reads tasks.txt and filters only the current user's tasks
        public void LoadTasks(string userId)
        {
            userTasks.Clear();
            string[] lines = File.ReadAllLines(FILE_PATH);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|'); 
                if (parts.Length < 5) continue;

                // Only load if User ID matches
                if (parts[0] == userId)
                {
                    DateTime dt;
                    if (!DateTime.TryParse(parts[3], out dt)) dt = DateTime.Now;

                    TaskBase newTask = null;

                    // Logic to decide which Child Class to create (Polymorphism)
                    if (parts[2] == "School") newTask = new SchoolTask(parts[0], parts[1], dt, parts[4]);
                    else if (parts[2] == "Work") newTask = new WorkTask(parts[0], parts[1], dt, parts[4]);
                    else newTask = new PersonalTask(parts[0], parts[1], dt, parts[4]);

                    userTasks.Add(newTask);
                }
            }
        }

        // Function: AddTask
        // Purpose: Gets input and saves a new task
        public void AddTask(string userId)
        {
            Console.WriteLine("\n          --- ADD NEW TASK ---");

            Console.Write("          Enter Title: ");
            string title = Console.ReadLine() ?? "Untitled";
            Thread.Sleep(500); 

            Console.Write("          Type (School/Work/Personal): ");
            string rawType = Console.ReadLine() ?? "Personal";
            Thread.Sleep(500); 

            // Case-Insensitive Logic
            string typeUpper = rawType.Trim().ToUpper(); 
            string finalCategory = "Personal"; 

            if (typeUpper == "SCHOOL" || typeUpper == "S") finalCategory = "School";
            else if (typeUpper == "WORK" || typeUpper == "W") finalCategory = "Work";

            Console.Write("          Deadline (yyyy-mm-dd): ");
            string dateInput = Console.ReadLine();
            Thread.Sleep(500); 

            DateTime date;
            if (!DateTime.TryParse(dateInput, out date))
            {
                date = DateTime.Now.AddDays(1);
            }

            // Save to File
            string line = $"{userId}|{title}|{finalCategory}|{date.ToShortDateString()}|Pending\n";
            File.AppendAllText(FILE_PATH, line);
            
            // Trigger Event
            OnTaskUpdated?.Invoke($"New task '{title}' added successfully.");
            LoadTasks(userId); 
        }

        // Function: ViewTasks
        // Purpose: Displays the list of tasks to the console
        public void ViewTasks()
        {
            Console.WriteLine("\n          --- YOUR TASKS ---");
            if (userTasks.Count == 0)
            {
                Console.WriteLine("          No tasks found.");
                return;
            }

            int index = 1;
            foreach (var t in userTasks)
            {
                Console.WriteLine($"          {index++}. {t.GetDisplayInfo()}");
            }
        }

        // Function: UpdateDatabase
        // Purpose: Reads ALL lines, modifies ONE, writes ALL back (Persistence)
        public void UpdateDatabase(string userId, TaskBase taskToEdit, string action)
        {
            string[] allLines = File.ReadAllLines(FILE_PATH);
            List<string> newLines = new List<string>();

            foreach (string line in allLines)
            {
                string[] parts = line.Split('|');
                
                // Find the specific task line
                bool isMatch = parts[0] == userId && parts[1] == taskToEdit.Title;

                if (isMatch)
                {
                    if (action == "DELETE") continue; // Skip adding (Deleting)
                    if (action == "COMPLETE")
                    {
                        parts[4] = "Completed"; 
                        newLines.Add(string.Join("|", parts));
                    }
                    if (action == "EDIT")
                    {
                        Console.Write("          Enter New Title: ");
                        string newTitle = Console.ReadLine();
                        Thread.Sleep(500);
                        parts[1] = newTitle;
                        newLines.Add(string.Join("|", parts));
                    }
                }
                else
                {
                    newLines.Add(line); // Keep other lines safely
                }
            }

            File.WriteAllLines(FILE_PATH, newLines);
            LoadTasks(userId); 
            OnTaskUpdated?.Invoke("Database updated successfully.");
        }

        // Function: MarkCompleted
        // Purpose: Changes status to 'Completed'
        public void MarkCompleted(string userId)
        {
            ViewTasks(); 
            Console.WriteLine("          ----------------");
            Console.WriteLine("          [0] Go Back");
            Console.Write("          Enter ID to complete: ");
            
            string input = Console.ReadLine();
            Thread.Sleep(500); 

            if (input == "0") return; // Go Back Logic

            int id;
            if (int.TryParse(input, out id) && id > 0 && id <= userTasks.Count)
            {
                UpdateDatabase(userId, userTasks[id - 1], "COMPLETE");
            }
            else Console.WriteLine("          Invalid ID.");
        }

        // Function: DeleteTask
        // Purpose: Removes a task from the file
        public void DeleteTask(string userId)
        {
            ViewTasks(); 
            Console.WriteLine("          ----------------");
            Console.WriteLine("          [0] Go Back");
            Console.Write("          Enter ID to delete: ");
            
            string input = Console.ReadLine();
            Thread.Sleep(500);

            if (input == "0") return; 

            int id;
            if (int.TryParse(input, out id) && id > 0 && id <= userTasks.Count)
            {
                UpdateDatabase(userId, userTasks[id - 1], "DELETE");
            }
            else Console.WriteLine("          Invalid ID.");
        }

        // Function: EditTask
        // Purpose: Modifies the title of a task
        public void EditTask(string userId)
        {
            ViewTasks();
            Console.WriteLine("          ----------------");
            Console.WriteLine("          [0] Go Back");
            Console.Write("          Enter ID to edit: ");
            
            string input = Console.ReadLine();
            Thread.Sleep(500);

            if (input == "0") return;

            int id;
            if (int.TryParse(input, out id) && id > 0 && id <= userTasks.Count)
            {
                UpdateDatabase(userId, userTasks[id - 1], "EDIT");
            }
            else Console.WriteLine("          Invalid ID.");
        }

        // Function: FilterTasks
        // Purpose: Uses Lambda Expressions to search for keywords
        public void FilterTasks()
        {
            Console.Write("          Search/Filter by (Pending/Completed/School...): ");
            string key = Console.ReadLine() ?? "";
            Thread.Sleep(500);

            // LINQ Query
            var filtered = userTasks.Where(t => 
                t.Status.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || 
                t.Category.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || 
                t.Title.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            Console.WriteLine("\n          --- SEARCH RESULTS ---");
            foreach(var t in filtered)
            {
                Console.WriteLine("          " + t.GetDisplayInfo());
            }
        }
    }
}