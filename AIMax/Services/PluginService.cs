using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace AIMax.Services
{
    /// <summary>
    /// 插件服务
    /// </summary>
    public class PluginService
    {
        private readonly DatabaseManager _dbManager;
        private readonly LogService _logService;

        public PluginService(DatabaseManager dbManager, LogService logService)
        {
            _dbManager = dbManager;
            _logService = logService;
        }

        /// <summary>
        /// 安装插件
        /// </summary>
        public void InstallPlugin(string id, string name, string version, string installPath)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"

                INSERT OR REPLACE INTO Plugins (Id, Name, Version, InstallPath, Enabled, InstalledDate)
                VALUES ($id, $name, $version, $installPath, $enabled, $installedDate)";

            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$version", version);
            command.Parameters.AddWithValue("$installPath", installPath ?? "");
            command.Parameters.AddWithValue("$enabled", 1);
            command.Parameters.AddWithValue("$installedDate", DateTime.Now.ToString("O"));

            command.ExecuteNonQuery();
            _logService.Info($"插件已安装: {name}", "PluginService");
        }

        /// <summary>
        /// 卸载插件
        /// </summary>
        public void UninstallPlugin(string id)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Plugins WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
            _logService.Info($"插件已卸载: {id}", "PluginService");
        }

        /// <summary>
        /// 启用/禁用插件
        /// </summary>
        public void SetPluginEnabled(string id, bool enabled)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE Plugins SET Enabled = $enabled WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$enabled", enabled ? 1 : 0);
            command.ExecuteNonQuery();
            _logService.Info($"插件状态已更新: {id} = {enabled}", "PluginService");
        }

        /// <summary>
        /// 获取所有插件
        /// </summary>
        public List<PluginInfo> GetAllPlugins()
        {
            var plugins = new List<PluginInfo>();

            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Version, InstallPath, Enabled, InstalledDate FROM Plugins";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                plugins.Add(new PluginInfo
                {
                    Id = reader.GetString(0),
                    Name = reader.GetString(1),
                    Version = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    InstallPath = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Enabled = reader.GetInt32(4) == 1,
                    InstalledDate = DateTime.Parse(reader.GetString(5))
                });
            }

            return plugins;
        }

        /// <summary>
        /// 获取插件信息
        /// </summary>
        public PluginInfo? GetPlugin(string id)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Version, InstallPath, Enabled, InstalledDate FROM Plugins WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new PluginInfo
                {
                    Id = reader.GetString(0),
                    Name = reader.GetString(1),
                    Version = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    InstallPath = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Enabled = reader.GetInt32(4) == 1,
                    InstalledDate = DateTime.Parse(reader.GetString(5))
                };
            }

            return null;
        }
    }

    public class PluginInfo
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Version { get; set; } = "";
        public string InstallPath { get; set; } = "";
        public bool Enabled { get; set; }
        public DateTime InstalledDate { get; set; }
    }
}