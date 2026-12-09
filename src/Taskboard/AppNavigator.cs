using Pendo.Desktop;
using Taskboard.Forms;

namespace Taskboard
{
    /// <summary>
    /// Keeps one top-level window open at a time. The app exits when the current window is closed by the user.
    /// </summary>
    public sealed class AppNavigator : ApplicationContext
    {
        public static AppNavigator Current { get; private set; }

        public AppNavigator()
        {
            Current = this;
            ShowLogin();
        }

        public void ShowLogin() => Navigate(new LoginForm());

        public void ShowSignUp() => Navigate(new SignUpForm());

        public void ShowDashboard() => Navigate(new DashboardForm());

        public void Navigate(Form next)
        {
            var previous = MainForm;
            if (previous != null)
            {
                next.StartPosition = FormStartPosition.Manual;
                next.Location = previous.Location;
            }
            MainForm = next;
            next.Show();
            previous?.Close();
        }

        public void LogOut()
        {
            // Tracks the end of the session. Sent before the session ends so it's credited to the signed-in visitor.
            PendoSdk.Track("Signed out");
            Session.End();
            PendoSdk.ClearSession();
            ShowLogin();
        }
    }
}
