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
        }

        public static void RefreshAccount() => CurrentAccount = AccountRepository.Get(CurrentAccount.Id);

        public static void RefreshUser() => CurrentUser = UserRepository.Get(CurrentUser.Id);

        public static void End()
        {
            CurrentUser = null;
            CurrentAccount = null;
        }
    }
}
