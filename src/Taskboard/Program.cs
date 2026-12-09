using Taskboard.Data;

namespace Taskboard
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Schema.EnsureCreated();
            Application.Run(new AppNavigator());
        }
    }
}
