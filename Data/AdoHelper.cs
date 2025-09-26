using System;
using System.Data;
using System.Data.SQLite;

namespace PermissionsModule.Data
{
    public static class AdoHelper
    {
        // For demo: uses SQLite. Replace connectionString for production.
        public static IDbConnection GetConnection(string connectionString)
        {
            var conn = new SQLiteConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
