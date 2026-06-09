using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace APL_Tournament_Tracker
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            password_TextBox.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = username_TextBox.Text.Trim();
            string password = password_TextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter username and password!");
                return;
            }

            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    string query = "SELECT Role FROM Users WHERE Username=@u AND Password=@p";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    object role = cmd.ExecuteScalar();

                    if (role != null)
                    {
                        Session.Username = username;
                        Session.UserRole = role.ToString();

                        MessageBox.Show("Login Successful!");

                        Home home = new Home();
                        this.Hide();
                        home.ShowDialog();
                        this.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid credentials!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Home frm2 = new Home();
            this.Hide();
            frm2.ShowDialog();
            this.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            signup su = new signup();
            this.Hide();
            su.ShowDialog();
            this.Show();
        }
    }
}