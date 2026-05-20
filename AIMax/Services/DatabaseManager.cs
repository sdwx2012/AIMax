using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace AIMax.Services
{
    /// <summary>
    /// 数据库管理器
    /// </summary>
    public class DatabaseManager : IDisposable
    {
        private readonly string _connectionString;
        private bool _initialized;

        public DatabaseManager(string dbPath)
        {
            var directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _connectionString = $"Data Source={dbPath}";
            Initialize();
        }

        private void Initialize()
        {
            if (_initialized) return;

            using var connection = GetConnection();
            CreateTables(connection);
            _initialized = true;
        }

        private void CreateTables(SqliteConnection connection)
        {
            // 配置表
            ExecuteNonQuery(connection, @"
                CREATE TABLE IF NOT EXISTS Configs (
                    Key TEXT PRIMARY KEY,
                    Value TEXT,
                    Description TEXT,
                    UpdatedAt TEXT
                )");

            // 已安装工具表
            ExecuteNonQuery(connection, @"
                CREATE TABLE IF NOT EXISTS InstalledTools (
                    ToolId TEXT PRIMARY KEY,
                    Name TEXT,
                    InstallPath TEXT,
                    InstalledDate TEXT,
                    Version TEXT
                )");

            // API密钥表
            ExecuteNonQuery(connection, @"
                CREATE TABLE IF NOT EXISTS ApiKeys (
                    Provider TEXT PRIMARY KEY,
                    EncryptedKey TEXT,
                    Description TEXT,
                    CreatedAt TEXT,
                    UpdatedAt TEXT
                )");

            // 日志表
            ExecuteNonQuery(connection, @"
                CREATE TABLE IF NOT EXISTS LogEntries (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Timestamp TEXT,
                    Level TEXT,
                    Message TEXT,
                    Source TEXT,
                    Details TEXT
                )");

            // 插件表
            ExecuteNonQuery(connection, @"
                CREATE TABLE IF NOT EXISTS Plugins (
                    Id TEXT PRIMARY KEY,
                    Name TEXT,
                    Version TEXT,
                    InstallPath TEXT,
                    Enabled INTEGER,
                    InstalledDate TEXT
                )");
        }

        private void ExecuteNonQuery(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        public void Dispose()
        {
            // SQLite连接在使用后立即释放，这里不需要额外操作
        }
    }
}