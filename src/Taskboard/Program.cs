using Pendo.Desktop.WinForms;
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
            PendoWinForms.Initialize("d5d90790-493d-4880-884e-13376a605a75", "https://data.pendo.io");
            Application.Run(new AppNavigator());
        }
    }
}
