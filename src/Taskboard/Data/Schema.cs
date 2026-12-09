namespace Taskboard.Data
{
    /// <summary>Creates the tables on first run and seeds two demo companies.</summary>
    public static class Schema
    {
        public const string DemoPassword = "Password123!";

        public static void EnsureCreated()
        {
            Db.Execute(@"
CREATE TABLE IF NOT EXISTS accounts (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    plan INTEGER NOT NULL,
    industry TEXT,
    created_at TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS users (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    full_name TEXT NOT NULL,
    email TEXT NOT NULL UNIQUE COLLATE NOCASE,
    password_hash TEXT NOT NULL,
    password_salt TEXT NOT NULL,
    role INTEGER NOT NULL,
    theme TEXT NOT NULL DEFAULT 'Light',
    email_notifications INTEGER NOT NULL DEFAULT 1,
    failed_attempts INTEGER NOT NULL DEFAULT 0,
    locked_until TEXT,
    created_at TEXT NOT NULL,
    last_login_at TEXT
);
CREATE TABLE IF NOT EXISTS projects (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    name TEXT NOT NULL,
    description TEXT,
    archived INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS tasks (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    project_id INTEGER NOT NULL REFERENCES projects(id) ON DELETE CASCADE,
    title TEXT NOT NULL,
    description TEXT,
    assignee_id INTEGER REFERENCES users(id) ON DELETE SET NULL,
    state INTEGER NOT NULL,
    priority INTEGER NOT NULL,
    due_date TEXT,
    created_at TEXT NOT NULL,
    completed_at TEXT
);
CREATE TABLE IF NOT EXISTS activity (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    user_id INTEGER REFERENCES users(id) ON DELETE SET NULL,
    text TEXT NOT NULL,
    created_at TEXT NOT NULL
);");

            if (Db.Count("SELECT COUNT(*) FROM accounts") == 0)
            {
                Seed();
            }
        }

        private static void Seed()
        {
            var acme = AccountRepository.Create("Acme Logistics", Plan.Team, "Logistics");
            var alice = UserRepository.Create(acme, "Alice Moreno", "alice@acme.test", DemoPassword, UserRole.Owner);
            var bob = UserRepository.Create(acme, "Bob Chen", "bob@acme.test", DemoPassword, UserRole.Member);
            var warehouse = ProjectRepository.Create(acme, "Warehouse migration", "Move stock tracking to the new warehouse system.");
            var onboarding = ProjectRepository.Create(acme, "Driver onboarding", "Checklist for new drivers.");
            TaskRepository.Create(warehouse, "Export current stock list", "", alice, Priority.High, DateTime.Today.AddDays(2));
            TaskRepository.Create(warehouse, "Label new shelves", "", bob, Priority.Medium, DateTime.Today.AddDays(5));
            TaskRepository.Create(warehouse, "Train night shift", "", bob, Priority.Low, DateTime.Today.AddDays(10));
            TaskRepository.Create(onboarding, "Write safety guide", "", alice, Priority.Medium, DateTime.Today.AddDays(7));

            var globex = AccountRepository.Create("Globex Studio", Plan.Free, "Design");
            var carol = UserRepository.Create(globex, "Carol Singh", "carol@globex.test", DemoPassword, UserRole.Owner);
            var dave = UserRepository.Create(globex, "Dave Okafor", "dave@globex.test", DemoPassword, UserRole.Member);
            var rebrand = ProjectRepository.Create(globex, "Website rebrand", "New logo, colours and home page.");
            TaskRepository.Create(rebrand, "Pick colour palette", "", carol, Priority.High, DateTime.Today.AddDays(1));
            TaskRepository.Create(rebrand, "Draft home page", "", dave, Priority.Medium, DateTime.Today.AddDays(4));
        }
    }
}
