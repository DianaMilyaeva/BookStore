using Microsoft.Data.SqlClient;

namespace BookStore.Database
{
    public class DatabaseConnection
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=BookStore;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
