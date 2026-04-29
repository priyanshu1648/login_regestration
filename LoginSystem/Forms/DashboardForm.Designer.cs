namespace LoginSystem.Forms
{
    partial class DashboardForm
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
            this.Text = "Dashboard — LoginSystem";
            this.Size = new System.Drawing.Size(520, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);

            // ── Header Panel ────────────────────────────────────
            pnlHeader = new Panel();
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 90;

            lblWelcome = new Label();
            lblWelcome.Text = "Welcome back! 👋";
            lblWelcome.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 10f);
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new System.Drawing.Point(20, 16);

            lblUserName = new Label();
            lblUserName.Text = "User";
            lblUserName.ForeColor = System.Drawing.Color.White;
            lblUserName.Font = new System.Drawing.Font("Segoe UI", 18f, System.Drawing.FontStyle.Bold);
            lblUserName.AutoSize = true;
            lblUserName.Location = new System.Drawing.Point(18, 36);

            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblUserName);

            // ── User Info Card ──────────────────────────────────
            pnlInfoCard = new Panel();
            pnlInfoCard.BackColor = System.Drawing.Color.White;
            pnlInfoCard.Size = new System.Drawing.Size(460, 180);
            pnlInfoCard.Location = new System.Drawing.Point(28, 110);

            var lblInfoTitle = new Label();
            lblInfoTitle.Text = "👤  Account Information";
            lblInfoTitle.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            lblInfoTitle.Location = new System.Drawing.Point(20, 16);
            lblInfoTitle.AutoSize = true;

            lblInfoFullName = MakeInfoLabel("Full Name:", 50);
            lblInfoUsername = MakeInfoLabel("Username:", 80);
            lblInfoEmail = MakeInfoLabel("Email:", 110);
            lblInfoJoined = MakeInfoLabel("Joined:", 140);

            pnlInfoCard.Controls.AddRange(new Control[] {
                lblInfoTitle, lblInfoFullName, lblInfoUsername, lblInfoEmail, lblInfoJoined
            });

            // ── Stats Card ──────────────────────────────────────
            pnlStatsCard = new Panel();
            pnlStatsCard.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            pnlStatsCard.Size = new System.Drawing.Size(460, 70);
            pnlStatsCard.Location = new System.Drawing.Point(28, 305);

            lblStats = new Label();
            lblStats.Text = "  Total registered users: ...";
            lblStats.Font = new System.Drawing.Font("Segoe UI", 10f);
            lblStats.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            lblStats.Location = new System.Drawing.Point(20, 22);
            lblStats.AutoSize = true;

            pnlStatsCard.Controls.Add(lblStats);

            // ── Action Buttons ──────────────────────────────────
            btnLogout = new Button();
            btnLogout.Text = "  Log Out";
            btnLogout.Location = new System.Drawing.Point(28, 395);
            btnLogout.Size = new System.Drawing.Size(220, 44);
            btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += BtnLogout_Click;

            btnViewUsers = new Button();
            btnViewUsers.Text = "👥  View All Users";
            btnViewUsers.Location = new System.Drawing.Point(268, 395);
            btnViewUsers.Size = new System.Drawing.Size(220, 44);
            btnViewUsers.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnViewUsers.ForeColor = System.Drawing.Color.White;
            btnViewUsers.FlatStyle = FlatStyle.Flat;
            btnViewUsers.FlatAppearance.BorderSize = 0;
            btnViewUsers.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            btnViewUsers.Cursor = Cursors.Hand;
            btnViewUsers.Click += BtnViewUsers_Click;

            // ── Add to Form ─────────────────────────────────────
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlInfoCard);
            this.Controls.Add(pnlStatsCard);
            this.Controls.Add(btnLogout);
            this.Controls.Add(btnViewUsers);
        }

        private Label MakeInfoLabel(string prefix, int y)
        {
            var lbl = new Label();
            lbl.Text = prefix;
            lbl.Location = new System.Drawing.Point(20, y);
            lbl.Size = new System.Drawing.Size(420, 22);
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            lbl.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            return lbl;
        }

        // ── Controls ────────────────────────────────────────────
        private Panel pnlHeader = null!;
        private Panel pnlInfoCard = null!;
        private Panel pnlStatsCard = null!;
        private Label lblWelcome = null!;
        private Label lblUserName = null!;
        private Label lblInfoFullName = null!;
        private Label lblInfoUsername = null!;
        private Label lblInfoEmail = null!;
        private Label lblInfoJoined = null!;
        private Label lblStats = null!;
        private Button btnLogout = null!;
        private Button btnViewUsers = null!;
    }
}
