using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public class ConnectionDB
    {
        public string ConnectionString { get; set; } = "";

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

    }
}
