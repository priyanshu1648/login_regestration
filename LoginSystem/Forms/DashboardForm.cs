using LoginSystem.Models;
using LoginSystem.Services;

namespace LoginSystem.Forms
{
    // DashboardForm: Shown after a successful login
    public partial class DashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly UserService _userService;

        public DashboardForm(User user, UserService userService)
        {
            _currentUser = user;
            _userService = userService;
            InitializeComponent();
            LoadUserData();  // Fill in the user's info
        }

        // ── Fill in user details on the dashboard ─────────────
        private void LoadUserData()
        {
            // Update header
            lblUserName.Text = _currentUser.FullName;

            // Fill info card labels
            lblInfoFullName.Text = $"Full Name:   {_currentUser.FullName}";
            lblInfoUsername.Text = $"Username:    @{_currentUser.Username}";
            lblInfoEmail.Text    = $"Email:           {_currentUser.Email}";
            lblInfoJoined.Text   = $"Joined:          {_currentUser.CreatedAt:dd MMM yyyy, hh:mm tt}";

            // Show total user count
            int count = _userService.GetUserCount();
            lblStats.Text = $"  Total registered users in this session: {count}";
        }

        // ── Event: Log Out button ─────────────────────────────
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Log Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Find the Login form and show it again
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
        }

        // ── Event: View All Users button ─────────────────────
        private void BtnViewUsers_Click(object sender, EventArgs e)
        {
            // Build a simple list of all users (for learning purposes)
            var users = _userService.GetAllUsers();

            if (users.Count == 0)
            {
                MessageBox.Show("No users registered yet.", "User List", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Build a text list and show it in a MessageBox
            string list = "REGISTERED USERS\n" + new string('─', 40) + "\n\n";
            foreach (var u in users)
            {
                list += $"#{u.Id}  {u.FullName}  (@{u.Username})\n";
                list += $"      {u.Email}\n";
                list += $"      Joined: {u.CreatedAt:dd MMM yyyy}\n\n";
            }

            MessageBox.Show(list, $"All Users ({users.Count})", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
