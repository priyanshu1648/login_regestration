using LoginSystem.Services;

namespace LoginSystem.Forms
{
    // LoginForm: The first screen the user sees
    public partial class LoginForm : Form
    {
        // UserService handles all user-related logic
        private readonly UserService _userService;

        // Constructor — called when the form is created
        public LoginForm(UserService userService)
        {
            _userService = userService;
            InitializeComponent();  // Sets up all UI controls (from Designer file)
        }

        // ── Event: Login Button Clicked ──────────────────────────
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Clear any previous error message
            lblError.Text = "";

            // Read what the user typed
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Basic validation — don't even call the service if fields are empty
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "⚠ Please fill in both username and password.";
                return;
            }

            // Try to log in using the UserService
            var (success, message, user) = _userService.Login(username, password);

            if (success)
            {
                // Login worked! Open the Dashboard
                var dashboard = new DashboardForm(user!, _userService);
                dashboard.Show();
                this.Hide();  // Hide login form (don't close — we may return to it)
            }
            else
            {
                // Login failed — show error to user
                lblError.Text = "⚠ " + message;
            }
        }

        // ── Event: "Register here" link clicked ─────────────────
        private void LnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Open the registration form
            var registerForm = new RegisterForm(_userService);
            registerForm.Show();
            this.Hide();
        }

        // ── Event: Show/Hide Password checkbox ──────────────────
        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // If checked → show plain text; if unchecked → hide with dots
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }
    }
}
