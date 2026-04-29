namespace LoginSystem.Forms
{
    partial class RegisterForm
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
            this.Text = "Register — LoginSystem";
            this.Size = new System.Drawing.Size(420, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);

            // ── Header Panel ────────────────────────────────────
            pnlHeader = new Panel();
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);  // Green theme
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 110;

            lblTitle = new Label();
            lblTitle.Text = "📝 Create Account";
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18f, System.Drawing.FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new System.Drawing.Point(20, 20);

            lblSubtitle = new Label();
            lblSubtitle.Text = "Fill in the form below to register";
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(167, 243, 208);
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10f);
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new System.Drawing.Point(22, 62);

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);

            // ── Card Panel ──────────────────────────────────────
            pnlCard = new Panel();
            pnlCard.BackColor = System.Drawing.Color.White;
            pnlCard.Size = new System.Drawing.Size(360, 460);
            pnlCard.Location = new System.Drawing.Point(28, 130);

            int y = 20;  // Track vertical position for controls

            // Full Name
            lblFullName = MakeLabel("Full Name", y);
            txtFullName = MakeTextBox("e.g. John Doe", y + 23);
            y += 70;

            // Username
            lblUsername = MakeLabel("Username  (3–20 chars, letters/numbers/_)", y);
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            txtUsername = MakeTextBox("e.g. john_doe", y + 23);
            y += 70;

            // Email
            lblEmail = MakeLabel("Email Address", y);
            txtEmail = MakeTextBox("e.g. john@example.com", y + 23);
            y += 70;

            // Password
            lblPassword = MakeLabel("Password  (min 6 characters)", y);
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            txtPassword = MakeTextBox("Enter password", y + 23);
            txtPassword.PasswordChar = '●';
            y += 70;

            // Confirm Password
            lblConfirmPassword = MakeLabel("Confirm Password", y);
            txtConfirmPassword = MakeTextBox("Re-enter password", y + 23);
            txtConfirmPassword.PasswordChar = '●';
            y += 70;

            // Show password checkbox
            chkShowPassword = new CheckBox();
            chkShowPassword.Text = "Show Passwords";
            chkShowPassword.Location = new System.Drawing.Point(20, y);
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;
            y += 30;

            // Error/Success label
            lblMessage = new Label();
            lblMessage.Text = "";
            lblMessage.Location = new System.Drawing.Point(20, y);
            lblMessage.Size = new System.Drawing.Size(320, 40);
            lblMessage.Font = new System.Drawing.Font("Segoe UI", 9f);
            y += 45;

            // Register Button
            btnRegister = new Button();
            btnRegister.Text = "Create Account";
            btnRegister.Location = new System.Drawing.Point(20, y);
            btnRegister.Size = new System.Drawing.Size(320, 42);
            btnRegister.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            btnRegister.ForeColor = System.Drawing.Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += BtnRegister_Click;
            y += 52;

            // Back to Login link
            lnkBackToLogin = new LinkLabel();
            lnkBackToLogin.Text = "Already have an account? Sign in";
            lnkBackToLogin.Location = new System.Drawing.Point(20, y);
            lnkBackToLogin.AutoSize = true;
            lnkBackToLogin.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            lnkBackToLogin.LinkColor = System.Drawing.Color.FromArgb(5, 150, 105);
            lnkBackToLogin.LinkClicked += LnkBackToLogin_LinkClicked;

            // Add all controls to card
            pnlCard.Controls.AddRange(new Control[] {
                lblFullName, txtFullName,
                lblUsername, txtUsername,
                lblEmail, txtEmail,
                lblPassword, txtPassword,
                lblConfirmPassword, txtConfirmPassword,
                chkShowPassword, lblMessage,
                btnRegister, lnkBackToLogin
            });

            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlCard);
        }

        // ── Helper: Creates a bold label ─────────────────────────
        private Label MakeLabel(string text, int y)
        {
            var lbl = new Label();
            lbl.Text = text;
            lbl.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            lbl.Location = new System.Drawing.Point(20, y);
            lbl.AutoSize = true;
            return lbl;
        }

        // ── Helper: Creates a styled text box ────────────────────
        private TextBox MakeTextBox(string placeholder, int y)
        {
            var txt = new TextBox();
            txt.Location = new System.Drawing.Point(20, y);
            txt.Size = new System.Drawing.Size(320, 30);
            txt.Font = new System.Drawing.Font("Segoe UI", 10f);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.PlaceholderText = placeholder;
            return txt;
        }

        // ── Controls ────────────────────────────────────────────
        private Panel pnlHeader = null!;
        private Panel pnlCard = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblFullName = null!;
        private Label lblUsername = null!;
        private Label lblEmail = null!;
        private Label lblPassword = null!;
        private Label lblConfirmPassword = null!;
        private Label lblMessage = null!;
        private TextBox txtFullName = null!;
        private TextBox txtUsername = null!;
        private TextBox txtEmail = null!;
        private TextBox txtPassword = null!;
        private TextBox txtConfirmPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnRegister = null!;
        private LinkLabel lnkBackToLogin = null!;
    }
}
