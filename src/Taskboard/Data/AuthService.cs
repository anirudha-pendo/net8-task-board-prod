using System.Collections.Generic;
using System.Text.RegularExpressions;
using Pendo.Desktop;

namespace Taskboard.Data
{
    public enum SignInStatus { Success, UnknownEmail, WrongPassword, LockedOut }

    public record SignInResult(SignInStatus Status, User User, Account Account, int AttemptsLeft, DateTime? LockedUntil);

    /// <summary>Sign in with lockout after repeated failures, and self-service sign up that creates a company account.</summary>
    public static class AuthService
    {
        public const int MaxFailedAttempts = 5;
        public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(2);

        public static SignInResult SignIn(string email, string password)
        {
            var row = Db.QuerySingle(
                "SELECT id, password_hash, password_salt, failed_attempts, locked_until FROM users WHERE email = $email",
                r => new
                {
                    Id = r.GetInt64(0),
                    Hash = r.GetString(1),
                    Salt = r.GetString(2),
                    Failed = r.GetInt32(3),
                    LockedUntil = Db.GetDate(r, "locked_until"),
                },
                ("$email", email.Trim()));

            if (row == null)
            {
                return new SignInResult(SignInStatus.UnknownEmail, null, null, 0, null);
            }

            if (row.LockedUntil.HasValue && row.LockedUntil.Value > DateTime.UtcNow)
            {
                return new SignInResult(SignInStatus.LockedOut, null, null, 0, row.LockedUntil);
            }

            if (!PasswordHasher.Verify(password, row.Hash, row.Salt))
            {
                var failed = row.Failed + 1;
                DateTime? lockedUntil = failed >= MaxFailedAttempts ? DateTime.UtcNow.Add(LockoutDuration) : null;
                Db.Execute(
                    "UPDATE users SET failed_attempts = $failed, locked_until = $until WHERE id = $id",
                    ("$id", row.Id), ("$failed", lockedUntil.HasValue ? 0 : failed), ("$until", lockedUntil?.ToString("o")));
                if (lockedUntil.HasValue)
                {
                    // Tracks sign-in friction: too many wrong passwords locked the account.
                    PendoSdk.Track("Account locked after failed sign-ins", new Dictionary<string, object>
                    {
                        { "failed_attempts", failed },
                        { "lockout_minutes", (int)LockoutDuration.TotalMinutes },
                    });
                }
                return lockedUntil.HasValue
                    ? new SignInResult(SignInStatus.LockedOut, null, null, 0, lockedUntil)
                    : new SignInResult(SignInStatus.WrongPassword, null, null, MaxFailedAttempts - failed, null);
            }

            Db.Execute(
                "UPDATE users SET failed_attempts = 0, locked_until = NULL, last_login_at = $now WHERE id = $id",
                ("$id", row.Id), ("$now", Db.Now()));
            var user = UserRepository.Get(row.Id);
            return new SignInResult(SignInStatus.Success, user, AccountRepository.Get(user.AccountId), MaxFailedAttempts, null);
        }

        public static (User User, Account Account) SignUp(string fullName, string email, string password, string companyName, string industry, Plan plan)
        {
            var account = AccountRepository.Create(companyName.Trim(), plan, industry);
            var user = UserRepository.Create(account, fullName.Trim(), email, password, UserRole.Owner);
            return (user, account);
        }

        public static bool IsValidEmail(string email) =>
            Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        /// <summary>Returns a message describing what is missing, or null when the password is strong enough.</summary>
        public static string CheckPasswordStrength(string password)
        {
            if (password.Length < 8) return "Password must be at least 8 characters.";
            if (!password.Any(char.IsUpper)) return "Password needs an upper-case letter.";
            if (!password.Any(char.IsDigit)) return "Password needs a number.";
            return null;
        }
    }
}
