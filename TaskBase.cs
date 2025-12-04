using System;

namespace TaskTrackerSystem
{
    // Class: TaskBase (Abstract Partial)
    // Purpose: Defines the blueprint for all tasks
    public abstract partial class TaskBase
    {
        // Encapsulated Properties
        public string UserID { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime Deadline { get; set; }
        public string Status { get; set; }

        // Constructor
        public TaskBase(string uid, string title, string cat, DateTime deadline, string status)
        {
            UserID = uid;
            Title = title;
            Category = cat;
            Deadline = deadline;
            Status = status;
        }
    }
}