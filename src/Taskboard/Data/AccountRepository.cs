namespace Taskboard.Data
{
    public static class AccountRepository
    {
        public static Account Create(string name, Plan plan, string industry)
        {
            var id = Db.Insert(
                "INSERT INTO accounts (name, plan, industry, created_at) VALUES ($name, $plan, $industry, $now)",
                ("$name", name), ("$plan", (int)plan), ("$industry", industry), ("$now", Db.Now()));
            return Get(id);
        }

        public static Account Get(long id) => Db.QuerySingle(
            "SELECT * FROM accounts WHERE id = $id",
            r => new Account
            {
                Id = r.GetInt64(r.GetOrdinal("id")),
                Name = r.GetString(r.GetOrdinal("name")),
                Plan = (Plan)r.GetInt32(r.GetOrdinal("plan")),
                Industry = Db.GetText(r, "industry"),
                CreatedAt = Db.GetDate(r, "created_at") ?? DateTime.UtcNow,
            },
            ("$id", id));

        public static void UpdateDetails(long id, string name, string industry) => Db.Execute(
            "UPDATE accounts SET name = $name, industry = $industry WHERE id = $id",
            ("$id", id), ("$name", name), ("$industry", industry));

        public static void ChangePlan(long id, Plan plan) => Db.Execute(
            "UPDATE accounts SET plan = $plan WHERE id = $id", ("$id", id), ("$plan", (int)plan));

        public static int MemberLimit(Plan plan) => plan switch
        {
            Plan.Free => 3,
            Plan.Team => 15,
            _ => 100,
        };
    }
}
