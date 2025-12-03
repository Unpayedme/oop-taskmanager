using System;

namespace TaskTrackerSystem
{
    public class PersonalTask : TaskBase
    {
        public PersonalTask(string uid, string title, DateTime date, string status) 
            : base(uid, title, "Personal", date, status) { }

        public override string GetTaskType() { return "Personal Priority"; }
    }

    public class SchoolTask : TaskBase
    {
        public SchoolTask(string uid, string title, DateTime date, string status)
            : base(uid, title, "School", date, status) { }

        public override string GetTaskType() { return "Academic Requirement"; }
    }

    public class WorkTask : TaskBase
    {
        public WorkTask(string uid, string title, DateTime date, string status)
            : base(uid, title, "Work", date, status) { }

        public override string GetTaskType() { return "Job Duty"; }
    }
}