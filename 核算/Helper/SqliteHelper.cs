using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Siia.Common
{
    public static class SqliteHelper
    {
        public static string ConnectioonString => "Data Source = " + Application.StartupPath + @"\\DB.db";

        public static IDbConnection GetConnection(string connStr = "")
        {
            if (string.IsNullOrEmpty(connStr)) connStr = ConnectioonString;
            var conn = new SQLiteConnection(connStr);
            conn.Open();
            return conn;
        }
    }
}
