using System.IO;
namespace BoticaJuanaSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            LoadBrandBanner();
        }

        private void LoadBrandBanner()
        {
            string imagePath = Path.Combine(AppContext.BaseDirectory, "Assets", "botica-juana-banner.jpg");
            if (File.Exists(imagePath))
            {
                picBrandBanner.Image = Image.FromFile(imagePath);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TXTBX_USERNAME.Text) || string.IsNullOrWhiteSpace(TXTBX_PASSWORD.Text))
            {
                MessageBox.Show(
                    "Please enter both username and password before logging in.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!AccountStore.TryLogin(TXTBX_USERNAME.Text.Trim(), TXTBX_PASSWORD.Text, out UserAccount? account, out string errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                TXTBX_PASSWORD.Clear();
                TXTBX_PASSWORD.Focus();
                return;
            }

            Dashboard dashboard = new Dashboard(account!);
            dashboard.Show();
            Hide();
        }

        private void Login_LoginClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        public void PrefillUsername(string username)
        {
            TXTBX_USERNAME.Text = username;
            TXTBX_PASSWORD.Clear();
            TXTBX_PASSWORD.Focus();
        }
    }
}

