namespace TaskTrackerSystem
{
    // Class: TaskBase (Methods Part)
    // Purpose: Separates logic from data (Partial Class)
    public abstract partial class TaskBase
    {
        // Abstract Method: Forces children to define their type
        public abstract string GetTaskType();

        // Virtual Method: Can be overridden, formats the display string
        public virtual string GetDisplayInfo()
        {
            return $"[{Status}] {Title} (Due: {Deadline.ToShortDateString()}) - {GetTaskType()}";
        }

        // Function: ToFileFormat
        // Purpose: Formats string for .txt saving
        public string ToFileFormat()
        {
            return $"{UserID}|{Title}|{Category}|{Deadline.ToShortDateString()}|{Status}";
        }
    }
}