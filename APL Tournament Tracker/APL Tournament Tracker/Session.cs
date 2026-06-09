using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APL_Tournament_Tracker
{
    public static class Session
    {
        public static string Username = "";
        public static string UserRole = "";

        public static void Clear()
        {
            Username = "";
            UserRole = "";
        }
    }
}