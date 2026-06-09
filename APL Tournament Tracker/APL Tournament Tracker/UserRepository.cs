using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APL_Tournament_Tracker
{
    public class UserRepository
    {
        public bool RegisterUser(string username, string password, string role)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string check = "SELECT COUNT(*) FROM Users WHERE Username=@u";
                SqlCommand checkCmd = new SqlCommand(check, con);
                checkCmd.Parameters.AddWithValue("@u", username);

                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                    return false;

                string query = "INSERT INTO Users (Username, Password, Role) VALUES (@u, @p, @r)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.Parameters.AddWithValue("@r", role);

                cmd.ExecuteNonQuery();

                return true;
            }
        }
    }
}
