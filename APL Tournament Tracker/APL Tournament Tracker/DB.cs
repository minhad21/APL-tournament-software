using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APL_Tournament_Tracker
{
    public static class DB
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=APL_Tournament;Integrated Security=True"
            );
        }
    }
}