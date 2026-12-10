using System.Configuration;
using System.Data.SqlClient;

namespace Expensoo
{
    public static class DBConnection
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["ExpensooDb"].ConnectionString; }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
