using Pendo.Desktop;
using Taskboard.Data;

namespace Taskboard
{
    /// <summary>The signed-in user and the company account they belong to.</summary>
    public static class Session
    {
        public static User CurrentUser { get; private set; }
        public static Account CurrentAccount { get; private set; }

        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role != UserRole.Member;

        public static void Start(User user, Account account)
        {
            CurrentUser = user;
            CurrentAccount = account;
            IdentifyWithPendo();
        }

        public static void RefreshAccount()
        {
            CurrentAccount = AccountRepository.Get(CurrentAccount.Id);
            IdentifyWithPendo();
        }

        public static void RefreshUser()
        {
            CurrentUser = UserRepository.Get(CurrentUser.Id);
            IdentifyWithPendo();
        }

        // Runs on sign in, sign up and every profile or company change, so Pendo always has the current visitor and account.
        private static void IdentifyWithPendo()
        {
            PendoSdk.Identify(
                CurrentUser.Id.ToString(),
                CurrentAccount.Id.ToString(),
                new Dictionary<string, object>
                {
                    ["email"] = CurrentUser.Email,
                    ["fullName"] = CurrentUser.FullName,
                    ["role"] = CurrentUser.Role.ToString(),
                    ["theme"] = CurrentUser.Theme,
                    ["createdAt"] = CurrentUser.CreatedAt,
                    ["lastLoginAt"] = CurrentUser.LastLoginAt,
                },
                new Dictionary<string, object>
                {
                    ["name"] = CurrentAccount.Name,
                    ["plan"] = CurrentAccount.Plan.ToString(),
                    ["industry"] = CurrentAccount.Industry,
                    ["createdAt"] = CurrentAccount.CreatedAt,
                });
        }

        public static void End()
        {
            CurrentUser = null;
            CurrentAccount = null;
        }
    }
}
