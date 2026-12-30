using Microsoft.Data.SqlClient;

namespace InventoryApp
{
    internal static class Db
    {
        // Change "Server" to the server name shown in the SSMS login window.
        private const string ConnectionString =
            @"Server=localhost\SQLEXPRESS03;Database=InventoryDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
