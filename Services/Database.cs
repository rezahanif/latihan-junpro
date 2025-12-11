using Npgsql;

namespace YourApp.Services
{
    public class Database
    {
        private static string connStr =
            "Host=localhost;Port=5432;Username=postgres;Password=Firmansyah01.;Database=MariBelajar_db";

        public static NpgsqlConnection GetConn()
        {
            return new NpgsqlConnection(connStr);
        }
    }
}
