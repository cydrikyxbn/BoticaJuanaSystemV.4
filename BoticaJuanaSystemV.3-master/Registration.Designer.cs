namespace BoticaJuanaSystem
{
    partial class Registration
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
            pnlSide = new Panel();
            lblSideSubtitle = new Label();
            lblSideTitle = new Label();
            pnlCard = new Panel();
            lblPasswordHint = new Label();
            BTN_RETURN = new Button();
            BTN_REGISTRATION = new Button();
            TXTBX_CONFIRM_PASSWORD = new TextBox();
            lblConfirmPassword = new Label();
            TXTBX_PASSWORD = new TextBox();
            lblPassword = new Label();
            TXTBX_EMAIL = new TextBox();
            lblEmail = new Label();
            TXTBX_USERNAME = new TextBox();
            lblUsername = new Label();
            lblCardSubtitle = new Label();
            lblCardTitle = new Label();
            pnlSide.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSide
            // 
            pnlSide.BackColor = Color.FromArgb(20, 84, 71);
            pnlSide.Controls.Add(lblSideSubtitle);
            pnlSide.Controls.Add(lblSideTitle);
            pnlSide.Dock = DockStyle.Left;
            pnlSide.Location = new Point(0, 0);
            pnlSide.Name = "pnlSide";
            pnlSide.Size = new Size(290, 560);
            pnlSide.TabIndex = 0;
            // 
            // lblSideSubtitle
            // 
            lblSideSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblSideSubtitle.ForeColor = Color.FromArgb(214, 241, 235);
            lblSideSubtitle.Location = new Point(36, 192);
            lblSideSubtitle.Name = "lblSideSubtitle";
            lblSideSubtitle.Size = new Size(215, 110);
            lblSideSubtitle.TabIndex = 1;
            lblSideSubtitle.Text = "Create a staff account with a valid email and a strong password to keep the system organized and secure.";
            // 
            // lblSideTitle
            // 
            lblSideTitle.Font = new Font("Century Gothic", 24F, FontStyle.Bold);
            lblSideTitle.ForeColor = Color.White;
            lblSideTitle.Location = new Point(31, 120);
            lblSideTitle.Name = "lblSideTitle";
            lblSideTitle.Size = new Size(220, 66);
            lblSideTitle.TabIndex = 0;
            lblSideTitle.Text = "Create Account";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(lblPasswordHint);
            pnlCard.Controls.Add(BTN_RETURN);
            pnlCard.Controls.Add(BTN_REGISTRATION);
            pnlCard.Controls.Add(TXTBX_CONFIRM_PASSWORD);
            pnlCard.Controls.Add(lblConfirmPassword);
            pnlCard.Controls.Add(TXTBX_PASSWORD);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(TXTBX_EMAIL);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(TXTBX_USERNAME);
            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(lblCardSubtitle);
            pnlCard.Controls.Add(lblCardTitle);
            pnlCard.Location = new Point(336, 49);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(405, 455);
            pnlCard.TabIndex = 1;
            // 
            // lblPasswordHint
            // 
            lblPasswordHint.Font = new Font("Segoe UI", 8.5F);
            lblPasswordHint.ForeColor = Color.FromArgb(111, 118, 126);
            lblPasswordHint.Location = new Point(45, 285);
            lblPasswordHint.Name = "lblPasswordHint";
            lblPasswordHint.Size = new Size(314, 33);
            lblPasswordHint.TabIndex = 12;
            lblPasswordHint.Text = "Use at least 8 characters with one letter and one number.";
            // 
            // BTN_RETURN
            // 
            BTN_RETURN.FlatAppearance.BorderColor = Color.FromArgb(29, 120, 102);
            BTN_RETURN.FlatStyle = FlatStyle.Flat;
            BTN_RETURN.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BTN_RETURN.ForeColor = Color.FromArgb(29, 120, 102);
            BTN_RETURN.Location = new Point(45, 381);
            BTN_RETURN.Name = "BTN_RETURN";
            BTN_RETURN.Size = new Size(140, 40);
            BTN_RETURN.TabIndex = 11;
            BTN_RETURN.Text = "Back to Login";
            BTN_RETURN.UseVisualStyleBackColor = true;
            BTN_RETURN.Click += BTN_RETURN_Click;
            // 
            // BTN_REGISTRATION
            // 
            BTN_REGISTRATION.BackColor = Color.FromArgb(29, 120, 102);
            BTN_REGISTRATION.FlatAppearance.BorderSize = 0;
            BTN_REGISTRATION.FlatStyle = FlatStyle.Flat;
            BTN_REGISTRATION.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BTN_REGISTRATION.ForeColor = Color.White;
            BTN_REGISTRATION.Location = new Point(201, 381);
            BTN_REGISTRATION.Name = "BTN_REGISTRATION";
            BTN_REGISTRATION.Size = new Size(158, 40);
            BTN_REGISTRATION.TabIndex = 10;
            BTN_REGISTRATION.Text = "Create Account";
            BTN_REGISTRATION.UseVisualStyleBackColor = false;
            BTN_REGISTRATION.Click += BTN_REGISTRATION_Click;
            // 
            // TXTBX_CONFIRM_PASSWORD
            // 
            TXTBX_CONFIRM_PASSWORD.BackColor = Color.FromArgb(245, 247, 250);
            TXTBX_CONFIRM_PASSWORD.BorderStyle = BorderStyle.FixedSingle;
            TXTBX_CONFIRM_PASSWORD.Font = new Font("Segoe UI", 10F);
            TXTBX_CONFIRM_PASSWORD.Location = new Point(45, 339);
            TXTBX_CONFIRM_PASSWORD.Name = "TXTBX_CONFIRM_PASSWORD";
            TXTBX_CONFIRM_PASSWORD.PlaceholderText = "Re-enter your password";
            TXTBX_CONFIRM_PASSWORD.Size = new Size(314, 25);
            TXTBX_CONFIRM_PASSWORD.TabIndex = 9;
            TXTBX_CONFIRM_PASSWORD.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConfirmPassword.ForeColor = Color.FromArgb(53, 59, 68);
            lblConfirmPassword.Location = new Point(45, 319);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(110, 15);
            lblConfirmPassword.TabIndex = 8;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // TXTBX_PASSWORD
            // 
            TXTBX_PASSWORD.BackColor = Color.FromArgb(245, 247, 250);
            TXTBX_PASSWORD.BorderStyle = BorderStyle.FixedSingle;
            TXTBX_PASSWORD.Font = new Font("Segoe UI", 10F);
            TXTBX_PASSWORD.Location = new Point(45, 257);
            TXTBX_PASSWORD.Name = "TXTBX_PASSWORD";
            TXTBX_PASSWORD.PlaceholderText = "Create a strong password";
            TXTBX_PASSWORD.Size = new Size(314, 25);
            TXTBX_PASSWORD.TabIndex = 7;
            TXTBX_PASSWORD.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(53, 59, 68);
            lblPassword.Location = new Point(45, 237);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(61, 15);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password";
            // 
            // TXTBX_EMAIL
            // 
            TXTBX_EMAIL.BackColor = Color.FromArgb(245, 247, 250);
            TXTBX_EMAIL.BorderStyle = BorderStyle.FixedSingle;
            TXTBX_EMAIL.Font = new Font("Segoe UI", 10F);
            TXTBX_EMAIL.Location = new Point(45, 178);
            TXTBX_EMAIL.Name = "TXTBX_EMAIL";
            TXTBX_EMAIL.PlaceholderText = "staffname@boticajuana.com";
            TXTBX_EMAIL.Size = new Size(314, 25);
            TXTBX_EMAIL.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(53, 59, 68);
            lblEmail.Location = new Point(45, 158);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // TXTBX_USERNAME
            // 
            TXTBX_USERNAME.BackColor = Color.FromArgb(245, 247, 250);
            TXTBX_USERNAME.BorderStyle = BorderStyle.FixedSingle;
            TXTBX_USERNAME.Font = new Font("Segoe UI", 10F);
            TXTBX_USERNAME.Location = new Point(45, 99);
            TXTBX_USERNAME.Name = "TXTBX_USERNAME";
            TXTBX_USERNAME.PlaceholderText = "Choose a username";
            TXTBX_USERNAME.Size = new Size(314, 25);
            TXTBX_USERNAME.TabIndex = 3;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(53, 59, 68);
            lblUsername.Location = new Point(45, 79);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // lblCardSubtitle
            // 
            lblCardSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblCardSubtitle.ForeColor = Color.FromArgb(111, 118, 126);
            lblCardSubtitle.Location = new Point(45, 45);
            lblCardSubtitle.Name = "lblCardSubtitle";
            lblCardSubtitle.Size = new Size(314, 23);
            lblCardSubtitle.TabIndex = 1;
            lblCardSubtitle.Text = "Register a new staff account for Botica Juana.";
            // 
            // lblCardTitle
            // 
            lblCardTitle.AutoSize = true;
            lblCardTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCardTitle.ForeColor = Color.FromArgb(29, 37, 44);
            lblCardTitle.Location = new Point(39, 12);
            lblCardTitle.Name = "lblCardTitle";
            lblCardTitle.Size = new Size(136, 32);
            lblCardTitle.TabIndex = 0;
            lblCardTitle.Text = "Staff Setup";
            // 
            // Registration
            // 
            AcceptButton = BTN_REGISTRATION;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 240, 238);
            ClientSize = new Size(800, 560);
            Controls.Add(pnlCard);
            Controls.Add(pnlSide);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Registration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            FormClosing += Registration_FormClosing;
            pnlSide.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlSide;
        private Label lblSideSubtitle;
        private Label lblSideTitle;
        private Panel pnlCard;
        private Label lblPasswordHint;
        private Button BTN_RETURN;
        private Button BTN_REGISTRATION;
        private TextBox TXTBX_CONFIRM_PASSWORD;
        private Label lblConfirmPassword;
        private TextBox TXTBX_PASSWORD;
        private Label lblPassword;
        private TextBox TXTBX_EMAIL;
        private Label lblEmail;
        private TextBox TXTBX_USERNAME;
        private Label lblUsername;
        private Label lblCardSubtitle;
        private Label lblCardTitle;
    }
}
