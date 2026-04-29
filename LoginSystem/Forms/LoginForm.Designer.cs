namespace LoginSystem.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Form setup ──────────────────────────────────────
            this.Text = "Login — LoginSystem";
            this.Size = new System.Drawing.Size(420, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);

            // ── Header Panel ────────────────────────────────────
            pnlHeader = new Panel();
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 110;

            lblAppTitle = new Label();
            lblAppTitle.Text = "🔐 LoginSystem";
            lblAppTitle.ForeColor = System.Drawing.Color.White;
            lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 18f, System.Drawing.FontStyle.Bold);
            lblAppTitle.AutoSize = true;
            lblAppTitle.Location = new System.Drawing.Point(20, 20);

            lblSubtitle = new Label();
            lblSubtitle.Text = "Sign in to your account";
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(191, 219, 254);
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10f);
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new System.Drawing.Point(22, 62);

            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            // ── Card Panel ──────────────────────────────────────
            pnlCard = new Panel();
            pnlCard.BackColor = System.Drawing.Color.White;
            pnlCard.Size = new System.Drawing.Size(360, 370);
            pnlCard.Location = new System.Drawing.Point(28, 130);

            // Username label
            lblUsername = new Label();
            lblUsername.Text = "Username";
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            lblUsername.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            lblUsername.Location = new System.Drawing.Point(20, 25);
            lblUsername.AutoSize = true;

            // Username textbox
            txtUsername = new TextBox();
            txtUsername.Location = new System.Drawing.Point(20, 48);
            txtUsername.Size = new System.Drawing.Size(320, 30);
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 10f);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.PlaceholderText = "Enter your username";

            // Password label
            lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            lblPassword.Location = new System.Drawing.Point(20, 95);
            lblPassword.AutoSize = true;

            // Password textbox
            txtPassword = new TextBox();
            txtPassword.Location = new System.Drawing.Point(20, 118);
            txtPassword.Size = new System.Drawing.Size(320, 30);
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 10f);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Enter your password";

            // Show password checkbox
            chkShowPassword = new CheckBox();
            chkShowPassword.Text = "Show Password";
            chkShowPassword.Location = new System.Drawing.Point(20, 158);
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

            // Error label
            lblError = new Label();
            lblError.Text = "";
            lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            lblError.Location = new System.Drawing.Point(20, 195);
            lblError.Size = new System.Drawing.Size(320, 40);
            lblError.Font = new System.Drawing.Font("Segoe UI", 9f);

            // Login button
            btnLogin = new Button();
            btnLogin.Text = "Sign In";
            btnLogin.Location = new System.Drawing.Point(20, 248);
            btnLogin.Size = new System.Drawing.Size(320, 42);
            btnLogin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;

            // Register link label
            lnkRegister = new LinkLabel();
            lnkRegister.Text = "Don't have an account? Register here";
            lnkRegister.Location = new System.Drawing.Point(20, 308);
            lnkRegister.AutoSize = true;
            lnkRegister.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            lnkRegister.LinkColor = System.Drawing.Color.FromArgb(37, 99, 235);
            lnkRegister.LinkClicked += LnkRegister_LinkClicked;

            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(txtUsername);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(chkShowPassword);
            pnlCard.Controls.Add(lblError);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Controls.Add(lnkRegister);

            // ── Footer ──────────────────────────────────────────
            lblFooter = new Label();
            lblFooter.Text = "© 2024 LoginSystem — Beginner C# Project";
            lblFooter.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            lblFooter.Font = new System.Drawing.Font("Segoe UI", 8f);
            lblFooter.AutoSize = true;
            lblFooter.Location = new System.Drawing.Point(90, 515);

            // ── Add to Form ─────────────────────────────────────
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlCard);
            this.Controls.Add(lblFooter);
        }

        // ── Controls ────────────────────────────────────────────
        private Panel pnlHeader = null!;
        private Panel pnlCard = null!;
        private Label lblAppTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblUsername = null!;
        private Label lblPassword = null!;
        private Label lblError = null!;
        private Label lblFooter = null!;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!;
        private LinkLabel lnkRegister = null!;
    }
}
