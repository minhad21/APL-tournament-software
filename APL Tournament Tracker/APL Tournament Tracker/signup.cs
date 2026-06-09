using System;
using System.Windows.Forms;

namespace APL_Tournament_Tracker
{
    public partial class signup : Form
    {
        UserRepository repo = new UserRepository();

        public signup()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool show = showpassordCheckBox.Checked;

            newpassword_TextBox.UseSystemPasswordChar = !show;
            confirmpassword_TextBox.UseSystemPasswordChar = !show;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!IsValid())
            {
                return;
            }
            string username = username_TextBox.Text.Trim();
            string password = newpassword_TextBox.Text.Trim();
            string role = role_ComboBox.SelectedItem.ToString();

            bool success = repo.RegisterUser(username, password, role);

            if (success)
            {
                MessageBox.Show("Signup successful!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Username already exists!");
            }
        }

        private bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(username_TextBox.Text) ||
                string.IsNullOrWhiteSpace(newpassword_TextBox.Text) ||
                string.IsNullOrWhiteSpace(confirmpassword_TextBox.Text))
            {
                MessageBox.Show("Fill all fields!");
                return false;
            }

            if (newpassword_TextBox.Text != confirmpassword_TextBox.Text)
            {
                MessageBox.Show("Passwords do not match!");
                return false;
            }

            if (role_ComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Select role!");
                return false;
            }

            return true;
        }
    }
}