using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace AIMax.Services
{
    public sealed class LogEntry
    {
        public DateTime Timestamp { get; init; }
        public string Level { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string Source { get; init; } = string.Empty;
        public string Details { get; init; } = string.Empty;
    }

    public sealed class LogEntryWrittenEventArgs : EventArgs
    {
        public LogEntryWrittenEventArgs(LogEntry entry)
        {
            Entry = entry;
        }

        public LogEntry Entry { get; }
    }

    /// <summary>
    /// 日志服务
    /// </summary>
    public class LogService
    {
        private readonly DatabaseManager _dbManager;
        private readonly string _logLevel;

        public event EventHandler<LogEntryWrittenEventArgs>? LogWritten;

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
            var timestamp = DateTime.Now;
            var normalizedMessage = message ?? string.Empty;
            var normalizedSource = source ?? string.Empty;
            var normalizedDetails = details ?? string.Empty;

            try
            {
                using var connection = _dbManager.GetConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO LogEntries (Timestamp, Level, Message, Source, Details)
                    VALUES ($timestamp, $level, $message, $source, $details)";

                command.Parameters.AddWithValue("$timestamp", timestamp.ToString("O"));
                command.Parameters.AddWithValue("$level", level);
                command.Parameters.AddWithValue("$message", normalizedMessage);
                command.Parameters.AddWithValue("$source", normalizedSource);
                command.Parameters.AddWithValue("$details", normalizedDetails);

                command.ExecuteNonQuery();

                LogWritten?.Invoke(this, new LogEntryWrittenEventArgs(new LogEntry
                {
                    Timestamp = timestamp,
                    Level = level,
                    Message = normalizedMessage,
                    Source = normalizedSource,
                    Details = normalizedDetails
                }));
            }
            catch
            {
                Console.WriteLine($"[{level}] {normalizedMessage}");
            }
        }

        public List<LogEntry> GetRecentLogs(int limit = 300)
        {
            var logs = new List<LogEntry>();

            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Timestamp, Level, Message, Source, Details
                FROM LogEntries
                ORDER BY Id DESC
                LIMIT $limit";
            command.Parameters.AddWithValue("$limit", Math.Max(1, limit));

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var timestampText = reader.GetString(0);
                logs.Add(new LogEntry
                {
                    Timestamp = DateTime.TryParse(timestampText, out var timestamp) ? timestamp : DateTime.Now,
                    Level = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    Message = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Source = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    Details = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                });
            }

            logs.Reverse();
            return logs;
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