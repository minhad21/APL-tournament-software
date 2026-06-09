using System;
using System.Windows.Forms;

namespace APL_Tournament_Tracker
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Session.UserRole))
            {
                MessageBox.Show("Please login first!");
                this.Close();
                return;
            }

            HideAllMenus();
            ApplyRolePermissions();
        }

        private void HideAllMenus()
        {
            menuHome.Visible = false;
            menuTeams.Visible = false;
            menuPlayers.Visible = false;
            menuMatches.Visible = false;
            menuTournaments.Visible = false;
            menuReports.Visible = false;
            menuSearch.Visible = false;
            menuProfile.Visible = false;
            menuAbout.Visible = false;
            menuLogout.Visible = false;
        }

        private void ApplyRolePermissions()
        {
            // COMMON FOR ALL USERS
            menuHome.Visible = true;
            menuTeams.Visible = true;
            menuPlayers.Visible = true;
            menuMatches.Visible = true;
            menuTournaments.Visible = true;
            menuReports.Visible = true;   // reports visible to ALL (your requirement)
            menuSearch.Visible = true;
            menuProfile.Visible = true;
            menuAbout.Visible = true;
            menuLogout.Visible = true;

            // ROLE-BASED RESTRICTION LOGIC (future use in modules)
            if (Session.UserRole == "Viewer")
            {
                // Viewer cannot modify anything → handled inside forms
            }
            else if (Session.UserRole == "Manager")
            {
                // Manager limited to own team → enforced in Player/Team forms
            }
            else if (Session.UserRole == "Admin")
            {
                // Full control
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
                this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Back)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}