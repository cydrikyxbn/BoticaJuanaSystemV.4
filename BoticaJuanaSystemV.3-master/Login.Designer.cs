namespace BoticaJuanaSystem
{
    partial class Login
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
            pnlBackdrop = new Panel();
            pnlImage = new Panel();
            lblImageFooter = new Label();
            lblImageSubtitle = new Label();
            lblImageTitle = new Label();
            picBrandBanner = new PictureBox();
            pnlCard = new Panel();
            lblFooter = new Label();
            BTN_LOGIN = new Button();
            TXTBX_PASSWORD = new TextBox();
            lblPassword = new Label();
            TXTBX_USERNAME = new TextBox();
            lblUsername = new Label();
            lblWelcomeNote = new Label();
            lblAccent = new Label();
            lblCardSubtitle = new Label();
            lblCardTitle = new Label();
            pnlBackdrop.SuspendLayout();
            pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandBanner).BeginInit();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBackdrop
            // 
            pnlBackdrop.BackColor = Color.White;
            pnlBackdrop.Controls.Add(pnlImage);
            pnlBackdrop.Controls.Add(pnlCard);
            pnlBackdrop.Location = new Point(28, 24);
            pnlBackdrop.Name = "pnlBackdrop";
            pnlBackdrop.Size = new Size(1008, 592);
            pnlBackdrop.TabIndex = 0;
            // 
            // pnlImage
            // 
            pnlImage.BackColor = Color.FromArgb(33, 150, 243);
            pnlImage.Controls.Add(lblImageFooter);
            pnlImage.Controls.Add(lblImageSubtitle);
            pnlImage.Controls.Add(lblImageTitle);
            pnlImage.Controls.Add(picBrandBanner);
            pnlImage.Location = new Point(42, 40);
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new Size(438, 512);
            pnlImage.TabIndex = 0;
            // 
            // lblImageFooter
            // 
            lblImageFooter.Font = new Font("Segoe UI", 10.5F);
            lblImageFooter.ForeColor = Color.FromArgb(226, 240, 255);
            lblImageFooter.Location = new Point(34, 453);
            lblImageFooter.Name = "lblImageFooter";
            lblImageFooter.Size = new Size(365, 24);
            lblImageFooter.TabIndex = 3;
            lblImageFooter.Text = "Health is our mission. Service is our heart.";
            // 
            // lblImageSubtitle
            // 
            lblImageSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblImageSubtitle.ForeColor = Color.FromArgb(226, 240, 255);
            lblImageSubtitle.Location = new Point(34, 66);
            lblImageSubtitle.Name = "lblImageSubtitle";
            lblImageSubtitle.Size = new Size(324, 44);
            lblImageSubtitle.TabIndex = 2;
            lblImageSubtitle.Text = "Trusted pharmacy care, presented with a cleaner and more modern staff login experience.";
            // 
            // lblImageTitle
            // 
            lblImageTitle.AutoSize = true;
            lblImageTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblImageTitle.ForeColor = Color.White;
            lblImageTitle.Location = new Point(34, 32);
            lblImageTitle.Name = "lblImageTitle";
            lblImageTitle.Size = new Size(145, 21);
            lblImageTitle.TabIndex = 1;
            lblImageTitle.Text = "BOTICA JUANA";
            // 
            // picBrandBanner
            // 
            picBrandBanner.BackColor = Color.White;
            picBrandBanner.Location = new Point(34, 132);
            picBrandBanner.Name = "picBrandBanner";
            picBrandBanner.Padding = new Padding(8);
            picBrandBanner.Size = new Size(370, 285);
            picBrandBanner.SizeMode = PictureBoxSizeMode.Zoom;
            picBrandBanner.TabIndex = 0;
            picBrandBanner.TabStop = false;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.FromArgb(248, 251, 255);
            pnlCard.Controls.Add(lblFooter);
            pnlCard.Controls.Add(BTN_LOGIN);
            pnlCard.Controls.Add(TXTBX_PASSWORD);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(TXTBX_USERNAME);
            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(lblWelcomeNote);
            pnlCard.Controls.Add(lblAccent);
            pnlCard.Controls.Add(lblCardSubtitle);
            pnlCard.Controls.Add(lblCardTitle);
            pnlCard.Location = new Point(543, 40);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(415, 512);
            pnlCard.TabIndex = 1;
            // 
            // lblFooter
            // 
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.FromArgb(111, 118, 126);
            lblFooter.Location = new Point(49, 400);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(320, 18);
            lblFooter.TabIndex = 11;
            lblFooter.Text = "By continuing, you agree to the clinic policy.";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BTN_LOGIN
            // 
            BTN_LOGIN.BackColor = Color.FromArgb(33, 150, 243);
            BTN_LOGIN.FlatAppearance.BorderSize = 0;
            BTN_LOGIN.FlatStyle = FlatStyle.Flat;
            BTN_LOGIN.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BTN_LOGIN.ForeColor = Color.White;
            BTN_LOGIN.Location = new Point(49, 319);
            BTN_LOGIN.Name = "BTN_LOGIN";
            BTN_LOGIN.Size = new Size(320, 46);
            BTN_LOGIN.TabIndex = 8;
            BTN_LOGIN.Text = "Log In";
            BTN_LOGIN.UseVisualStyleBackColor = false;
            BTN_LOGIN.Click += button1_Click;
            // 
            // TXTBX_PASSWORD
            // 
            TXTBX_PASSWORD.BackColor = Color.White;
            TXTBX_PASSWORD.BorderStyle = BorderStyle.FixedSingle;
            TXTBX_PASSWORD.Font = new Font("Segoe UI", 10F);
            TXTBX_PASSWORD.Location = new Point(49, 264);
            TXTBX_PASSWORD.Name = "TXTBX_PASSWORD";
            TXTBX_PASSWORD.PlaceholderText = "Enter your password";
            TXTBX_PASSWORD.Size = new Size(320, 25);
            TXTBX_PASSWORD.TabIndex = 7;
            TXTBX_PASSWORD.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(53, 59, 68);
            lblPassword.Location = new Point(49, 243);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(61, 15);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password";
            // 
            // TXTBX_USERNAME
            // 
            TXTBX_USERNAME.BackColor = Color.White;
            TXTBX_USERNAME.BorderStyle = BorderStyle.FixedSingle;
            TXTBX_USERNAME.Font = new Font("Segoe UI", 10F);
            TXTBX_USERNAME.Location = new Point(49, 196);
            TXTBX_USERNAME.Name = "TXTBX_USERNAME";
            TXTBX_USERNAME.PlaceholderText = "Enter your username";
            TXTBX_USERNAME.Size = new Size(320, 25);
            TXTBX_USERNAME.TabIndex = 5;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(53, 59, 68);
            lblUsername.Location = new Point(49, 175);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "Username";
            // 
            // lblWelcomeNote
            // 
            lblWelcomeNote.AutoSize = true;
            lblWelcomeNote.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWelcomeNote.ForeColor = Color.FromArgb(33, 150, 243);
            lblWelcomeNote.Location = new Point(49, 52);
            lblWelcomeNote.Name = "lblWelcomeNote";
            lblWelcomeNote.Size = new Size(104, 15);
            lblWelcomeNote.TabIndex = 3;
            lblWelcomeNote.Text = "WELCOME BACK";
            // 
            // lblAccent
            // 
            lblAccent.BackColor = Color.FromArgb(33, 150, 243);
            lblAccent.Location = new Point(49, 130);
            lblAccent.Name = "lblAccent";
            lblAccent.Size = new Size(86, 4);
            lblAccent.TabIndex = 2;
            // 
            // lblCardSubtitle
            // 
            lblCardSubtitle.Font = new Font("Segoe UI", 10F);
            lblCardSubtitle.ForeColor = Color.FromArgb(111, 118, 126);
            lblCardSubtitle.Location = new Point(49, 141);
            lblCardSubtitle.Name = "lblCardSubtitle";
            lblCardSubtitle.Size = new Size(320, 24);
            lblCardSubtitle.TabIndex = 1;
            lblCardSubtitle.Text = "Sign in to continue to the Botica Juana system.";
            // 
            // lblCardTitle
            // 
            lblCardTitle.AutoSize = true;
            lblCardTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblCardTitle.ForeColor = Color.FromArgb(29, 37, 44);
            lblCardTitle.Location = new Point(43, 75);
            lblCardTitle.Name = "lblCardTitle";
            lblCardTitle.Size = new Size(136, 51);
            lblCardTitle.TabIndex = 0;
            lblCardTitle.Text = "Log In";
            // 
            // Login
            // 
            AcceptButton = BTN_LOGIN;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 244, 255);
            ClientSize = new Size(1064, 641);
            Controls.Add(pnlBackdrop);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Botica Juana System";
            FormClosing += Login_LoginClosing;
            pnlBackdrop.ResumeLayout(false);
            pnlImage.ResumeLayout(false);
            pnlImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandBanner).EndInit();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlBackdrop;
        private Panel pnlImage;
        private Label lblImageFooter;
        private Label lblImageSubtitle;
        private Label lblImageTitle;
        private PictureBox picBrandBanner;
        private Panel pnlCard;
        private Label lblFooter;
        private Button BTN_LOGIN;
        private TextBox TXTBX_PASSWORD;
        private Label lblPassword;
        private TextBox TXTBX_USERNAME;
        private Label lblUsername;
        private Label lblWelcomeNote;
        private Label lblAccent;
        private Label lblCardSubtitle;
        private Label lblCardTitle;
    }
}
