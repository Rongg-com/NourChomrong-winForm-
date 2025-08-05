using System;

namespace NourChomrong_winForm_.DbConnection
{
    internal class DBconnection
    {
        private static string stringConnection = "Data Source=localhost;Initial Catalog=winform;Integrated Security=True;Encrypt=False;Trust Server Certificate=True";

        public static string Connection
        {
            get
            {
                return stringConnection;
            }
        }
    }
}
