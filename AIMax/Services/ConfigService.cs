using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace AIMax.Services
{
    /// <summary>
    /// 配置服务
    /// </summary>
    public class ConfigService
    {
        private readonly DatabaseManager _dbManager;

        public ConfigService(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        /// <summary>
        /// 获取配置值
        /// </summary>
        public string GetConfig(string key, string defaultValue = "")
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Value FROM Configs WHERE Key = $key";
            command.Parameters.AddWithValue("$key", key);

            var result = command.ExecuteScalar();
            return result?.ToString() ?? defaultValue;
        }

        /// <summary>
        /// 设置配置值
        /// </summary>
        public void SetConfig(string key, string value, string description = "")
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT OR REPLACE INTO Configs (Key, Value, Description, UpdatedAt)
                VALUES ($key, $value, $description, $updatedAt)";

            command.Parameters.AddWithValue("$key", key);
            command.Parameters.AddWithValue("$value", value ?? "");
            command.Parameters.AddWithValue("$description", description ?? "");
            command.Parameters.AddWithValue("$updatedAt", DateTime.Now.ToString("O"));

            command.ExecuteNonQuery();
        }

        /// <summary>
        /// 删除配置
        /// </summary>
        public void DeleteConfig(string key)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Configs WHERE Key = $key";
            command.Parameters.AddWithValue("$key", key);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// 获取所有配置
        /// </summary>
        public Dictionary<string, ConfigItem> GetAllConfigs()
        {
            var configs = new Dictionary<string, ConfigItem>();

            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Key, Value, Description FROM Configs";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                configs[reader.GetString(0)] = new ConfigItem
                {
                    Key = reader.GetString(0),
                    Value = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    Description = reader.IsDBNull(2) ? "" : reader.GetString(2)
                };
            }

            return configs;
        }
    }

    public class ConfigItem
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}