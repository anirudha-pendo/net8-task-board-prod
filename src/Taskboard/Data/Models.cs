namespace Taskboard.Data
{
    public enum Plan { Free, Team, Business }

    public enum UserRole { Owner, Admin, Member }

    public enum TaskState { Todo, InProgress, Done }

    public enum Priority { Low, Medium, High }

    public class Account
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public Plan Plan { get; set; }
        public string Industry { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class User
    {
        public long Id { get; set; }
        public long AccountId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public string Theme { get; set; }
        public bool EmailNotifications { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }

    public class Project
    {
        public long Id { get; set; }
        public long AccountId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Archived { get; set; }
        public DateTime CreatedAt { get; set; }
        public int OpenTasks { get; set; }
        public int DoneTasks { get; set; }
    }

    public class TaskItem
    {
        public long Id { get; set; }
        public long ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long? AssigneeId { get; set; }
        public string AssigneeName { get; set; }
        public TaskState State { get; set; }
        public Priority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    public class ActivityEntry
    {
        public string UserName { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
