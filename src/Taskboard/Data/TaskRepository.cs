using Microsoft.Data.Sqlite;

namespace Taskboard.Data
{
    public static class TaskRepository
    {
        private const string Select = @"
SELECT t.*, u.full_name AS assignee_name
FROM tasks t
LEFT JOIN users u ON u.id = t.assignee_id";

        public static TaskItem Create(Project project, string title, string description, User assignee, Priority priority, DateTime? dueDate)
        {
            var id = Db.Insert(
                @"INSERT INTO tasks (project_id, title, description, assignee_id, state, priority, due_date, created_at)
                  VALUES ($project, $title, $description, $assignee, $state, $priority, $due, $now)",
                ("$project", project.Id), ("$title", title), ("$description", description), ("$assignee", assignee?.Id),
                ("$state", (int)TaskState.Todo), ("$priority", (int)priority), ("$due", dueDate?.ToString("o")), ("$now", Db.Now()));
            return Get(id);
        }

        public static TaskItem Get(long id) => Db.QuerySingle(Select + " WHERE t.id = $id", Map, ("$id", id));

        public static List<TaskItem> ListByProject(long projectId, TaskState? state) => Db.Query(
            Select + " WHERE t.project_id = $project AND ($state = -1 OR t.state = $state) ORDER BY t.state, t.priority DESC, t.due_date",
            Map,
            ("$project", projectId), ("$state", state.HasValue ? (int)state.Value : -1));

        public static List<TaskItem> ListAssignedTo(long userId) => Db.Query(
            Select + " WHERE t.assignee_id = $user AND t.state <> 2 ORDER BY t.due_date", Map, ("$user", userId));

        public static void Save(TaskItem task)
        {
            var completedAt = task.State == TaskState.Done ? (task.CompletedAt ?? DateTime.UtcNow).ToString("o") : null;
            Db.Execute(
                @"UPDATE tasks SET title = $title, description = $description, assignee_id = $assignee, state = $state,
                    priority = $priority, due_date = $due, completed_at = $completed WHERE id = $id",
                ("$id", task.Id), ("$title", task.Title), ("$description", task.Description), ("$assignee", task.AssigneeId),
                ("$state", (int)task.State), ("$priority", (int)task.Priority), ("$due", task.DueDate?.ToString("o")),
                ("$completed", completedAt));
        }

        public static void Complete(long id) => Db.Execute(
            "UPDATE tasks SET state = 2, completed_at = $now WHERE id = $id", ("$id", id), ("$now", Db.Now()));

        public static void Delete(long id) => Db.Execute("DELETE FROM tasks WHERE id = $id", ("$id", id));

        public static (long Open, long Done, long Overdue) CountsForAccount(long accountId)
        {
            const string scope = "FROM tasks t JOIN projects p ON p.id = t.project_id WHERE p.account_id = $account AND p.archived = 0";
            return (
                Db.Count($"SELECT COUNT(*) {scope} AND t.state <> 2", ("$account", accountId)),
                Db.Count($"SELECT COUNT(*) {scope} AND t.state = 2", ("$account", accountId)),
                Db.Count($"SELECT COUNT(*) {scope} AND t.state <> 2 AND t.due_date < $today",
                    ("$account", accountId), ("$today", DateTime.Today.ToString("o"))));
        }

        public static List<TaskItem> Report(long accountId, DateTime from, DateTime to, TaskState? state, long? assigneeId) => Db.Query(
            Select + @" JOIN projects p ON p.id = t.project_id
              WHERE p.account_id = $account
                AND t.created_at >= $from AND t.created_at < $to
                AND ($state = -1 OR t.state = $state)
                AND ($assignee = -1 OR t.assignee_id = $assignee)
              ORDER BY t.created_at DESC",
            Map,
            ("$account", accountId), ("$from", from.ToUniversalTime().ToString("o")), ("$to", to.AddDays(1).ToUniversalTime().ToString("o")),
            ("$state", state.HasValue ? (int)state.Value : -1), ("$assignee", assigneeId ?? -1));

        private static TaskItem Map(SqliteDataReader r) => new TaskItem
        {
            Id = r.GetInt64(r.GetOrdinal("id")),
            ProjectId = r.GetInt64(r.GetOrdinal("project_id")),
            Title = r.GetString(r.GetOrdinal("title")),
            Description = Db.GetText(r, "description"),
            AssigneeId = r.IsDBNull(r.GetOrdinal("assignee_id")) ? null : r.GetInt64(r.GetOrdinal("assignee_id")),
            AssigneeName = Db.GetText(r, "assignee_name"),
            State = (TaskState)r.GetInt32(r.GetOrdinal("state")),
            Priority = (Priority)r.GetInt32(r.GetOrdinal("priority")),
            DueDate = Db.GetDate(r, "due_date"),
            CreatedAt = Db.GetDate(r, "created_at") ?? DateTime.UtcNow,
            CompletedAt = Db.GetDate(r, "completed_at"),
        };
    }
}
