using Microsoft.Data.Sqlite;

namespace Taskboard.Data
{
    /// <summary>Small helpers over a local SQLite file in %LOCALAPPDATA%\Taskboard.</summary>
    public static class Db
    {
        public static string DatabasePath { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Taskboard", "taskboard.db");

        public static SqliteConnection Open()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath));
            var connection = new SqliteConnection($"Data Source={DatabasePath}");
            connection.Open();
            using var pragma = connection.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
            return connection;
        }

        public static int Execute(string sql, params (string Name, object Value)[] args)
        {
            using var connection = Open();
            using var command = Build(connection, sql, args);
            return command.ExecuteNonQuery();
        }

        public static long Insert(string sql, params (string Name, object Value)[] args)
        {
            using var connection = Open();
            using var command = Build(connection, sql + "; SELECT last_insert_rowid();", args);
            return (long)command.ExecuteScalar();
        }

        public static long Count(string sql, params (string Name, object Value)[] args)
        {
            using var connection = Open();
            using var command = Build(connection, sql, args);
            return (long)command.ExecuteScalar();
        }

        public static List<T> Query<T>(string sql, Func<SqliteDataReader, T> map, params (string Name, object Value)[] args)
        {
            using var connection = Open();
            using var command = Build(connection, sql, args);
            using var reader = command.ExecuteReader();
            var rows = new List<T>();
            while (reader.Read())
            {
                rows.Add(map(reader));
            }
            return rows;
        }

        public static T QuerySingle<T>(string sql, Func<SqliteDataReader, T> map, params (string Name, object Value)[] args)
            => Query(sql, map, args).FirstOrDefault();

        public static DateTime? GetDate(SqliteDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? null : DateTime.Parse(reader.GetString(ordinal));
        }

        public static string GetText(SqliteDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? "" : reader.GetString(ordinal);
        }

        public static string Now() => DateTime.UtcNow.ToString("o");

        private static SqliteCommand Build(SqliteConnection connection, string sql, (string Name, object Value)[] args)
        {
            var command = connection.CreateCommand();
            command.CommandText = sql;
            foreach (var (name, value) in args)
            {
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);
            }
            return command;
        }
    }
}
