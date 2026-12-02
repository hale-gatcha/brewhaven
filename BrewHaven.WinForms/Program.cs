using System.Configuration;

namespace BrewHaven.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            // The only connection string the app needs: MasterCRM (the shop directory). Tenant databases come from it.
            DbHelper.ConfigureMaster(ConfigurationManager.ConnectionStrings["MasterCRM"]?.ConnectionString ?? "");
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show($"{ex.Message}\n\nCopy App.example.config to App.config and fill in the MasterCRM login.",
                "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        Application.Run(new LoginForm());
    }
}
