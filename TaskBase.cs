using System;

namespace TaskTrackerSystem // <--- MUST MATCH EXACTLY
{
    public abstract partial class TaskBase
    {
        public string UserID { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime Deadline { get; set; }
        public string Status { get; set; }

        // This is the Constructor that was missing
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