namespace BoticaJuanaSystem;

public partial class Dashboard : Form
{
    private readonly UserAccount _account;

    public Dashboard(UserAccount account)
    {
        InitializeComponent();
        _account = account;
        ConfigureDashboard();
    }

    private void ConfigureDashboard()
    {
        lblWelcome.Text = $"Welcome back, {_account.Username}";
        RefreshStats();
    }

    public void RefreshStats()
    {
        lblStatusValue.Text = "Online";
        lblUsersValue.Text = AccountStore.UserCount.ToString();
        lblMaintenanceValue.Text = "Ready";
    }

    private void Dashboard_FormClosing(object sender, FormClosingEventArgs e)
    {
        Application.Exit();
    }

    private void BtnMaintenance_Click(object sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        MessageBox.Show(
            $"{button.Text} is ready for the next module hookup. The dashboard validation and navigation are already in place.",
            "Maintenance Module",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnManageEmployees_Click(object sender, EventArgs e)
    {
        Registration registrationForm = new Registration(this);
        registrationForm.Show();
        Hide();
    }
}
