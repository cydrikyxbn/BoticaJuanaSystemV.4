namespace BoticaJuanaSystem;

public partial class Registration : Form
{
    private readonly Login? _loginForm;
    private readonly Dashboard? _dashboardForm;

    public Registration(Login loginForm)
    {
        InitializeComponent();
        _loginForm = loginForm;
        ConfigureForAdminManagedAccounts(false);
    }

    public Registration(Dashboard dashboardForm)
    {
        InitializeComponent();
        _dashboardForm = dashboardForm;
        ConfigureForAdminManagedAccounts(true);
    }

    private void ConfigureForAdminManagedAccounts(bool adminMode)
    {
        if (!adminMode)
        {
            return;
        }

        Text = "Employee Account Setup";
        lblSideTitle.Text = "Employee Setup";
        lblSideSubtitle.Text = "Create employee accounts here as an administrator. Staff members should not register from the login screen.";
        lblCardTitle.Text = "Create Employee";
        lblCardSubtitle.Text = "Add a new employee account with validated login credentials.";
        BTN_RETURN.Text = "Back to Dashboard";
        BTN_REGISTRATION.Text = "Create Employee";
    }

    private void BTN_REGISTRATION_Click(object sender, EventArgs e)
    {
        if (!AccountStore.TryRegister(
                TXTBX_USERNAME.Text,
                TXTBX_EMAIL.Text,
                TXTBX_PASSWORD.Text,
                TXTBX_CONFIRM_PASSWORD.Text,
                out string errorMessage))
        {
            MessageBox.Show(
                errorMessage,
                "Registration Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        bool adminMode = _dashboardForm is not null;
        MessageBox.Show(
            adminMode
                ? "Employee account created successfully."
                : "Registration successful. You can now log in with your new account.",
            "Account Created",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        if (_dashboardForm is not null)
        {
            _dashboardForm.RefreshStats();
            _dashboardForm.Show();
        }

        if (_loginForm is not null)
        {
            _loginForm.PrefillUsername(TXTBX_USERNAME.Text.Trim());
            _loginForm.Show();
        }

        Close();
    }

    private void BTN_RETURN_Click(object sender, EventArgs e)
    {
        _dashboardForm?.Show();
        _loginForm?.Show();
        Close();
    }

    private void Registration_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_dashboardForm is not null && !_dashboardForm.Visible)
        {
            _dashboardForm.Show();
        }

        if (_loginForm is not null && !_loginForm.Visible)
        {
            _loginForm.Show();
        }
    }
}
