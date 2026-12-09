namespace Taskboard.Data
{
    public static class ProjectRepository
    {
        private const string SelectWithCounts = @"
SELECT p.*,
       (SELECT COUNT(*) FROM tasks t WHERE t.project_id = p.id AND t.state <> 2) AS open_tasks,
       (SELECT COUNT(*) FROM tasks t WHERE t.project_id = p.id AND t.state = 2) AS done_tasks
FROM projects p";

        public static Project Create(Account account, string name, string description)
        {
            var id = Db.Insert(
                "INSERT INTO projects (account_id, name, description, created_at) VALUES ($account, $name, $description, $now)",
                ("$account", account.Id), ("$name", name), ("$description", description), ("$now", Db.Now()));
            return Get(id);
        }

        public static Project Get(long id) =>
            Db.QuerySingle(SelectWithCounts + " WHERE p.id = $id", Map, ("$id", id));

        public static List<Project> List(long accountId, bool includeArchived, string search) => Db.Query(
            SelectWithCounts + @" WHERE p.account_id = $account
                AND ($archived = 1 OR p.archived = 0)
                AND ($search = '' OR p.name LIKE '%' || $search || '%')
              ORDER BY p.archived, p.name",
            Map,
            ("$account", accountId), ("$archived", includeArchived ? 1 : 0), ("$search", search.Trim()));

        public static void Update(long id, string name, string description) => Db.Execute(
            "UPDATE projects SET name = $name, description = $description WHERE id = $id",
            ("$id", id), ("$name", name), ("$description", description));

        public static void SetArchived(long id, bool archived) => Db.Execute(
            "UPDATE projects SET archived = $archived WHERE id = $id", ("$id", id), ("$archived", archived ? 1 : 0));

        public static void Delete(long id) => Db.Execute("DELETE FROM projects WHERE id = $id", ("$id", id));

        private static Project Map(Microsoft.Data.Sqlite.SqliteDataReader r) => new Project
        {
            Id = r.GetInt64(r.GetOrdinal("id")),
            AccountId = r.GetInt64(r.GetOrdinal("account_id")),
            Name = r.GetString(r.GetOrdinal("name")),
            Description = Db.GetText(r, "description"),
            Archived = r.GetInt32(r.GetOrdinal("archived")) == 1,
            CreatedAt = Db.GetDate(r, "created_at") ?? DateTime.UtcNow,
            OpenTasks = r.GetInt32(r.GetOrdinal("open_tasks")),
            DoneTasks = r.GetInt32(r.GetOrdinal("done_tasks")),
        };
    }
}
