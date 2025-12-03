namespace TaskTrackerSystem
{
    // Partial Class Part 2: Methods
    public abstract partial class TaskBase
    {
        // Abstract method for Polymorphism
        public abstract string GetTaskType();

        // Virtual method (can be overridden)
        public virtual string GetDisplayInfo()
        {
            return $"[{Status}] {Title} (Due: {Deadline.ToShortDateString()}) - {GetTaskType()}";
        }

        // Format for saving to .txt
        public string ToFileFormat()
        {
            return $"{UserID}|{Title}|{Category}|{Deadline.ToShortDateString()}|{Status}";
        }
    }
}