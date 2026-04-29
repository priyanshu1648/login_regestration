using LoginSystem.Services;
using LoginSystem.Utils;

namespace LoginSystem.Forms
{
    // RegisterForm: Where new users create their accounts
    public partial class RegisterForm : Form
    {
        private readonly UserService _userService;

        public RegisterForm(UserService userService)
        {
            _userService = userService;
            InitializeComponent();
        }

        // ── Event: Register Button Clicked ───────────────────────
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Reset message
            lblMessage.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            lblMessage.Text = "";

            // Read values from form
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // ── Step 1: Validate Full Name ───────────────────────
            if (!Validator.IsValidFullName(fullName))
            {
                lblMessage.Text = "⚠ Please enter your full name (at least 2 characters).";
                txtFullName.Focus();
                return;
            }

            // ── Step 2: Validate Username ────────────────────────
            if (!Validator.IsValidUsername(username))
            {
                lblMessage.Text = "⚠ Username must be 3–20 characters. Only letters, numbers, and _ allowed.";
                txtUsername.Focus();
                return;
            }

            // ── Step 3: Validate Email ───────────────────────────
            if (!Validator.IsValidEmail(email))
            {
                lblMessage.Text = "⚠ Please enter a valid email address.";
                txtEmail.Focus();
                return;
            }

            // ── Step 4: Validate Password ────────────────────────
            if (!Validator.IsValidPassword(password))
            {
                lblMessage.Text = "⚠ Password must be at least 6 characters.";
                txtPassword.Focus();
                return;
            }

            // ── Step 5: Passwords must match ────────────────────
            if (password != confirmPassword)
            {
                lblMessage.Text = "⚠ Passwords do not match. Please re-enter.";
                txtConfirmPassword.Focus();
                return;
            }

            // ── Step 6: Try to register via UserService ──────────
            var (success, message) = _userService.Register(username, email, password, fullName);

            if (success)
            {
                // Show success message in green
                lblMessage.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
                lblMessage.Text = "✅ " + message;

                // Clear the form fields
                ClearForm();

                // After 1.5 seconds, go back to login screen automatically
                var timer = new System.Windows.Forms.Timer();
                timer.Interval = 1500;
                timer.Tick += (s, args) =>
                {
                    timer.Stop();
                    GoBackToLogin();
                };
                timer.Start();
            }
            else
            {
                lblMessage.Text = "⚠ " + message;
            }
        }

        // ── Clear all input fields ────────────────────────────────
        private void ClearForm()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
        }

        // ── Go back to the login screen ───────────────────────────
        private void GoBackToLogin()
        {
            // Show the Login form (it was hidden, not closed)
            foreach (Form f in Application.OpenForms)
            {
                if (f is LoginForm loginForm)
                {
                    loginForm.Show();
                    break;
                }
            }
            this.Close();
        }

        // ── Event: "Sign in" link clicked ────────────────────────
        private void LnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            GoBackToLogin();
        }

        // ── Event: Show/Hide password toggle ─────────────────────
        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            char c = chkShowPassword.Checked ? '\0' : '●';
            txtPassword.PasswordChar = c;
            txtConfirmPassword.PasswordChar = c;
        }
    }
}
