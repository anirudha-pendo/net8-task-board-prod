namespace Taskboard.Data
{
    /// <summary>The account's activity feed shown on the dashboard.</summary>
    public static class ActivityRepository
    {
        public static void Record(string text) => Db.Execute(
            "INSERT INTO activity (account_id, user_id, text, created_at) VALUES ($account, $user, $text, $now)",
            ("$account", Session.CurrentAccount.Id), ("$user", Session.CurrentUser.Id), ("$text", text), ("$now", Db.Now()));

        public static List<ActivityEntry> Recent(long accountId, int limit) => Db.Query(
            @"SELECT COALESCE(u.full_name, 'Former member') AS user_name, a.text, a.created_at
              FROM activity a LEFT JOIN users u ON u.id = a.user_id
              WHERE a.account_id = $account ORDER BY a.id DESC LIMIT $limit",
            r => new ActivityEntry
            {
                UserName = r.GetString(0),
                Text = r.GetString(1),
                CreatedAt = Db.GetDate(r, "created_at") ?? DateTime.UtcNow,
            },
            ("$account", accountId), ("$limit", limit));
    }
}
