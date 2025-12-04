using System;

namespace TaskTrackerSystem
{
    // Class: PersonalTask
    // Purpose: Inherits from TaskBase for Personal items
    public class PersonalTask : TaskBase
    {
        public PersonalTask(string uid, string title, DateTime date, string status) 
            : base(uid, title, "Personal", date, status) { }

        // Polymorphism: Returns specific type description
        public override string GetTaskType() { return "Personal Priority"; }
    }

    // Class: SchoolTask
    // Purpose: Inherits from TaskBase for School items
    public class SchoolTask : TaskBase
    {
        public SchoolTask(string uid, string title, DateTime date, string status)
            : base(uid, title, "School", date, status) { }

        public override string GetTaskType() { return "Academic Requirement"; }
    }

    // Class: WorkTask
    // Purpose: Inherits from TaskBase for Work items
    public class WorkTask : TaskBase
    {
        public WorkTask(string uid, string title, DateTime date, string status)
            : base(uid, title, "Work", date, status) { }

        public override string GetTaskType() { return "Job Duty"; }
    }
}