using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string _connectionString = 
            "Server=localhost;" +
            "Database=matricula;" +
            "Integrated Security=True;" + //utiliza autenticação do windows
            "TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
