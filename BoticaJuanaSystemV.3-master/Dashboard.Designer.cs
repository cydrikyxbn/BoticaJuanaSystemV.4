namespace BoticaJuanaSystem
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblSubheader = new Label();
            lblWelcome = new Label();
            pnlStats = new Panel();
            pnlMaintenance = new Panel();
            btnSystemMaintenance = new Button();
            btnUserMaintenance = new Button();
            btnInventoryMaintenance = new Button();
            lblMaintenanceValue = new Label();
            lblMaintenanceLabel = new Label();
            lblUsersValue = new Label();
            lblUsersLabel = new Label();
            lblStatusValue = new Label();
            lblStatusLabel = new Label();
            pnlOverview = new Panel();
            lblOverviewBody = new Label();
            lblOverviewTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlStats.SuspendLayout();
            pnlMaintenance.SuspendLayout();
            pnlOverview.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(20, 84, 71);
            pnlHeader.Controls.Add(lblSubheader);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1080, 108);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubheader
            // 
            lblSubheader.Font = new Font("Segoe UI", 10.5F);
            lblSubheader.ForeColor = Color.FromArgb(214, 241, 235);
            lblSubheader.Location = new Point(34, 62);
            lblSubheader.Name = "lblSubheader";
            lblSubheader.Size = new Size(391, 25);
            lblSubheader.TabIndex = 1;
            lblSubheader.Text = "Botica Juana operations dashboard and maintenance hub";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(27, 17);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(242, 45);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome back";
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.White;
            pnlStats.Controls.Add(pnlMaintenance);
            pnlStats.Controls.Add(lblMaintenanceValue);
            pnlStats.Controls.Add(lblMaintenanceLabel);
            pnlStats.Controls.Add(lblUsersValue);
            pnlStats.Controls.Add(lblUsersLabel);
            pnlStats.Controls.Add(lblStatusValue);
            pnlStats.Controls.Add(lblStatusLabel);
            pnlStats.Location = new Point(44, 132);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(307, 412);
            pnlStats.TabIndex = 1;
            // 
            // pnlMaintenance
            // 
            pnlMaintenance.BackColor = Color.FromArgb(245, 247, 250);
            pnlMaintenance.Controls.Add(btnSystemMaintenance);
            pnlMaintenance.Controls.Add(btnUserMaintenance);
            pnlMaintenance.Controls.Add(btnInventoryMaintenance);
            pnlMaintenance.Location = new Point(23, 177);
            pnlMaintenance.Name = "pnlMaintenance";
            pnlMaintenance.Size = new Size(261, 206);
            pnlMaintenance.TabIndex = 6;
            // 
            // btnSystemMaintenance
            // 
            btnSystemMaintenance.BackColor = Color.White;
            btnSystemMaintenance.FlatAppearance.BorderColor = Color.FromArgb(29, 120, 102);
            btnSystemMaintenance.FlatStyle = FlatStyle.Flat;
            btnSystemMaintenance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSystemMaintenance.ForeColor = Color.FromArgb(29, 120, 102);
            btnSystemMaintenance.Location = new Point(22, 139);
            btnSystemMaintenance.Name = "btnSystemMaintenance";
            btnSystemMaintenance.Size = new Size(216, 41);
            btnSystemMaintenance.TabIndex = 2;
            btnSystemMaintenance.Text = "System Maintenance";
            btnSystemMaintenance.UseVisualStyleBackColor = false;
            btnSystemMaintenance.Click += BtnMaintenance_Click;
            // 
            // btnUserMaintenance
            // 
            btnUserMaintenance.BackColor = Color.White;
            btnUserMaintenance.FlatAppearance.BorderColor = Color.FromArgb(29, 120, 102);
            btnUserMaintenance.FlatStyle = FlatStyle.Flat;
            btnUserMaintenance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUserMaintenance.ForeColor = Color.FromArgb(29, 120, 102);
            btnUserMaintenance.Location = new Point(22, 84);
            btnUserMaintenance.Name = "btnUserMaintenance";
            btnUserMaintenance.Size = new Size(216, 41);
            btnUserMaintenance.TabIndex = 1;
            btnUserMaintenance.Text = "Manage Employee Accounts";
            btnUserMaintenance.UseVisualStyleBackColor = false;
            btnUserMaintenance.Click += BtnManageEmployees_Click;
            // 
            // btnInventoryMaintenance
            // 
            btnInventoryMaintenance.BackColor = Color.FromArgb(29, 120, 102);
            btnInventoryMaintenance.FlatAppearance.BorderSize = 0;
            btnInventoryMaintenance.FlatStyle = FlatStyle.Flat;
            btnInventoryMaintenance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInventoryMaintenance.ForeColor = Color.White;
            btnInventoryMaintenance.Location = new Point(22, 29);
            btnInventoryMaintenance.Name = "btnInventoryMaintenance";
            btnInventoryMaintenance.Size = new Size(216, 41);
            btnInventoryMaintenance.TabIndex = 0;
            btnInventoryMaintenance.Text = "Inventory Maintenance";
            btnInventoryMaintenance.UseVisualStyleBackColor = false;
            btnInventoryMaintenance.Click += BtnMaintenance_Click;
            // 
            // lblMaintenanceValue
            // 
            lblMaintenanceValue.AutoSize = true;
            lblMaintenanceValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMaintenanceValue.ForeColor = Color.FromArgb(29, 120, 102);
            lblMaintenanceValue.Location = new Point(23, 137);
            lblMaintenanceValue.Name = "lblMaintenanceValue";
            lblMaintenanceValue.Size = new Size(53, 21);
            lblMaintenanceValue.TabIndex = 5;
            lblMaintenanceValue.Text = "Ready";
            // 
            // lblMaintenanceLabel
            // 
            lblMaintenanceLabel.AutoSize = true;
            lblMaintenanceLabel.Font = new Font("Segoe UI", 9F);
            lblMaintenanceLabel.ForeColor = Color.FromArgb(111, 118, 126);
            lblMaintenanceLabel.Location = new Point(23, 116);
            lblMaintenanceLabel.Name = "lblMaintenanceLabel";
            lblMaintenanceLabel.Size = new Size(122, 15);
            lblMaintenanceLabel.TabIndex = 4;
            lblMaintenanceLabel.Text = "Maintenance Modules";
            // 
            // lblUsersValue
            // 
            lblUsersValue.AutoSize = true;
            lblUsersValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUsersValue.ForeColor = Color.FromArgb(29, 37, 44);
            lblUsersValue.Location = new Point(157, 51);
            lblUsersValue.Name = "lblUsersValue";
            lblUsersValue.Size = new Size(19, 21);
            lblUsersValue.TabIndex = 3;
            lblUsersValue.Text = "0";
            // 
            // lblUsersLabel
            // 
            lblUsersLabel.AutoSize = true;
            lblUsersLabel.Font = new Font("Segoe UI", 9F);
            lblUsersLabel.ForeColor = Color.FromArgb(111, 118, 126);
            lblUsersLabel.Location = new Point(157, 30);
            lblUsersLabel.Name = "lblUsersLabel";
            lblUsersLabel.Size = new Size(92, 15);
            lblUsersLabel.TabIndex = 2;
            lblUsersLabel.Text = "Registered Users";
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatusValue.ForeColor = Color.FromArgb(29, 120, 102);
            lblStatusValue.Location = new Point(23, 51);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(19, 21);
            lblStatusValue.TabIndex = 1;
            lblStatusValue.Text = "0";
            // 
            // lblStatusLabel
            // 
            lblStatusLabel.AutoSize = true;
            lblStatusLabel.Font = new Font("Segoe UI", 9F);
            lblStatusLabel.ForeColor = Color.FromArgb(111, 118, 126);
            lblStatusLabel.Location = new Point(23, 30);
            lblStatusLabel.Name = "lblStatusLabel";
            lblStatusLabel.Size = new Size(75, 15);
            lblStatusLabel.TabIndex = 0;
            lblStatusLabel.Text = "System Status";
            // 
            // pnlOverview
            // 
            pnlOverview.BackColor = Color.White;
            pnlOverview.Controls.Add(lblOverviewBody);
            pnlOverview.Controls.Add(lblOverviewTitle);
            pnlOverview.Location = new Point(381, 132);
            pnlOverview.Name = "pnlOverview";
            pnlOverview.Size = new Size(654, 412);
            pnlOverview.TabIndex = 2;
            // 
            // lblOverviewBody
            // 
            lblOverviewBody.Font = new Font("Segoe UI", 12F);
            lblOverviewBody.ForeColor = Color.FromArgb(83, 90, 98);
            lblOverviewBody.Location = new Point(31, 92);
            lblOverviewBody.Name = "lblOverviewBody";
            lblOverviewBody.Size = new Size(584, 193);
            lblOverviewBody.TabIndex = 1;
            lblOverviewBody.Text = "This dashboard is the admin side of the Botica Juana system.\r\n\r\nUse the employee accounts module on the left to create login access for staff members. The login page no longer allows self-registration.\r\n\r\nInventory and system maintenance buttons are ready for your next modules.";
            // 
            // lblOverviewTitle
            // 
            lblOverviewTitle.AutoSize = true;
            lblOverviewTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblOverviewTitle.ForeColor = Color.FromArgb(29, 37, 44);
            lblOverviewTitle.Location = new Point(25, 30);
            lblOverviewTitle.Name = "lblOverviewTitle";
            lblOverviewTitle.Size = new Size(367, 45);
            lblOverviewTitle.TabIndex = 0;
            lblOverviewTitle.Text = "Operations Overview";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 240, 238);
            ClientSize = new Size(1080, 585);
            Controls.Add(pnlOverview);
            Controls.Add(pnlStats);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            FormClosing += Dashboard_FormClosing;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlStats.ResumeLayout(false);
            pnlStats.PerformLayout();
            pnlMaintenance.ResumeLayout(false);
            pnlOverview.ResumeLayout(false);
            pnlOverview.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblSubheader;
        private Label lblWelcome;
        private Panel pnlStats;
        private Panel pnlMaintenance;
        private Button btnSystemMaintenance;
        private Button btnUserMaintenance;
        private Button btnInventoryMaintenance;
        private Label lblMaintenanceValue;
        private Label lblMaintenanceLabel;
        private Label lblUsersValue;
        private Label lblUsersLabel;
        private Label lblStatusValue;
        private Label lblStatusLabel;
        private Panel pnlOverview;
        private Label lblOverviewBody;
        private Label lblOverviewTitle;
    }
}
