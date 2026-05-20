using System;
using Microsoft.Data.Sqlite;

namespace AIMax.Services
{
    /// <summary>
    /// 日志服务
    /// </summary>
    public class LogService
    {
        private readonly DatabaseManager _dbManager;
        private readonly string _logLevel;

        public LogService(DatabaseManager dbManager, string logLevel = "Info")
        {
            _dbManager = dbManager;
            _logLevel = logLevel;
        }

        public void Info(string message, string? source = null)
        {
            if (ShouldLog("Info"))
            {
                WriteLog("Info", message, source);
            }
        }

        public void Warning(string message, string? source = null)
        {
            if (ShouldLog("Warning"))
            {
                WriteLog("Warning", message, source);
            }
        }

        public void Error(string message, string? source = null, Exception? exception = null)
        {
            if (ShouldLog("Error"))
            {
                var details = exception?.ToString();
                WriteLog("Error", message, source, details);
            }
        }

        public void Debug(string message, string? source = null)
        {
            if (ShouldLog("Debug"))
            {
                WriteLog("Debug", message, source);
            }
        }

        private bool ShouldLog(string level)
        {
            var levels = new[] { "Debug", "Info", "Warning", "Error" };
            var currentIndex = Array.IndexOf(levels, _logLevel);
            var levelIndex = Array.IndexOf(levels, level);
            return levelIndex >= currentIndex;
        }

        private void WriteLog(string level, string message, string? source, string? details = null)
        {
            try
            {
                using var connection = _dbManager.GetConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO LogEntries (Timestamp, Level, Message, Source, Details)
                    VALUES ($timestamp, $level, $message, $source, $details)";

                command.Parameters.AddWithValue("$timestamp", DateTime.Now.ToString("O"));
                command.Parameters.AddWithValue("$level", level);
                command.Parameters.AddWithValue("$message", message ?? "");
                command.Parameters.AddWithValue("$source", source ?? "");
                command.Parameters.AddWithValue("$details", details ?? "");

                command.ExecuteNonQuery();
            }
            catch
            {
                // 日志写入失败时，输出到控制台
                Console.WriteLine($"[{level}] {message}");
            }
        }

        public void ClearOldLogs(int daysToKeep = 30)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                DELETE FROM LogEntries 
                WHERE datetime(Timestamp) < datetime('now', $days || ' days')";

            command.Parameters.AddWithValue("$days", $"-{daysToKeep}");
            command.ExecuteNonQuery();
        }
    }
}