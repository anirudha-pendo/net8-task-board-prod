using Microsoft.Data.Sqlite;

namespace Taskboard.Data
{
    public static class UserRepository
    {
        public static User Create(Account account, string fullName, string email, string password, UserRole role)
        {
            var (hash, salt) = PasswordHasher.Hash(password);
            var id = Db.Insert(
                @"INSERT INTO users (account_id, full_name, email, password_hash, password_salt, role, created_at)
                  VALUES ($account, $name, $email, $hash, $salt, $role, $now)",
                ("$account", account.Id), ("$name", fullName), ("$email", email.Trim()),
                ("$hash", hash), ("$salt", salt), ("$role", (int)role), ("$now", Db.Now()));
            return Get(id);
        }

        public static User Get(long id) => Db.QuerySingle("SELECT * FROM users WHERE id = $id", Map, ("$id", id));

        public static List<User> ListByAccount(long accountId) =>
            Db.Query("SELECT * FROM users WHERE account_id = $account ORDER BY role, full_name", Map, ("$account", accountId));

        public static bool EmailExists(string email) =>
            Db.Count("SELECT COUNT(*) FROM users WHERE email = $email", ("$email", email.Trim())) > 0;

        public static void UpdateProfile(long id, string fullName, string email) => Db.Execute(
            "UPDATE users SET full_name = $name, email = $email WHERE id = $id",
            ("$id", id), ("$name", fullName), ("$email", email.Trim()));

        public static void UpdatePreferences(long id, string theme, bool emailNotifications) => Db.Execute(
            "UPDATE users SET theme = $theme, email_notifications = $notify WHERE id = $id",
            ("$id", id), ("$theme", theme), ("$notify", emailNotifications ? 1 : 0));

        public static void ChangeRole(long id, UserRole role) =>
            Db.Execute("UPDATE users SET role = $role WHERE id = $id", ("$id", id), ("$role", (int)role));

        public static void Remove(long id) => Db.Execute("DELETE FROM users WHERE id = $id", ("$id", id));

        public static void SetPassword(long id, string password)
        {
            var (hash, salt) = PasswordHasher.Hash(password);
            Db.Execute(
                "UPDATE users SET password_hash = $hash, password_salt = $salt WHERE id = $id",
                ("$id", id), ("$hash", hash), ("$salt", salt));
        }

        internal static User Map(SqliteDataReader r) => new User
        {
            Id = r.GetInt64(r.GetOrdinal("id")),
            AccountId = r.GetInt64(r.GetOrdinal("account_id")),
            FullName = r.GetString(r.GetOrdinal("full_name")),
            Email = r.GetString(r.GetOrdinal("email")),
            Role = (UserRole)r.GetInt32(r.GetOrdinal("role")),
            Theme = r.GetString(r.GetOrdinal("theme")),
            EmailNotifications = r.GetInt32(r.GetOrdinal("email_notifications")) == 1,
            CreatedAt = Db.GetDate(r, "created_at") ?? DateTime.UtcNow,
            LastLoginAt = Db.GetDate(r, "last_login_at"),
        };
    }
}
