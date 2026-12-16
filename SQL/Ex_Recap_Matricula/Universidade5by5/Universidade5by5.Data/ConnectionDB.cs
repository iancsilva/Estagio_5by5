using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public class ConnectionDB
    {
        public string ConnectionString { get; set; } = "Data Source=179.108.107.183;User ID=interacao;Password=SqlServer@2026;TrustServerCertificate=True;Database=Ex_Recap_Matricula";

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

    }
}
