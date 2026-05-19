namespace BoticaJuanaSystem;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            AccountStore.InitializeDatabase();
            Application.Run(new Login());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"The application could not connect to SQL Server.\n\n{ex.Message}",
                "Database Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
