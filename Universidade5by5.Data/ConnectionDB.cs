using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string _connectionString =
            "Data Source=179.108.107.183;" +
            "Database=Matheus_Alonso_Universidade5by5;" +
            "User ID=interacao;" +
            "Password=SqlServer@2026;" +
            "TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
