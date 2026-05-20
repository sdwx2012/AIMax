using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace AIMax.Services
{
    /// <summary>
    /// API密钥管理服务
    /// </summary>
    public class ApiKeyService
    {
        private readonly DatabaseManager _dbManager;
        private readonly LogService _logService;
        private readonly byte[] _encryptionKey;

        public ApiKeyService(DatabaseManager dbManager, LogService logService)
        {
            _dbManager = dbManager;
            _logService = logService;
            _encryptionKey = GetOrCreateEncryptionKey();
        }

        /// <summary>
        /// 获取或创建加密密钥
        /// </summary>
        private byte[] GetOrCreateEncryptionKey()
        {
            var keyPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "AIMax", "key.bin"
            );

            var directory = System.IO.Path.GetDirectoryName(keyPath);
            if (!string.IsNullOrEmpty(directory) && !System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            if (System.IO.File.Exists(keyPath))
            {
                return System.IO.File.ReadAllBytes(keyPath);
            }

            var key = new byte[32];
            RandomNumberGenerator.Fill(key);
            System.IO.File.WriteAllBytes(keyPath, key);
            return key;
        }

        /// <summary>
        /// 加密API密钥
        /// </summary>
        public string EncryptApiKey(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return "";

            using var aes = Aes.Create();
            aes.Key = _encryptionKey;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();
            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            var result = new byte[aes.IV.Length + cipherBytes.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// 解密API密钥
        /// </summary>
        public string DecryptApiKey(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return "";

            try
            {
                var allBytes = Convert.FromBase64String(cipherText);
                var iv = new byte[16];
                var cipherBytes = new byte[allBytes.Length - 16];

                Buffer.BlockCopy(allBytes, 0, iv, 0, 16);
                Buffer.BlockCopy(allBytes, 16, cipherBytes, 0, cipherBytes.Length);

                using var aes = Aes.Create();
                aes.Key = _encryptionKey;
                aes.IV = iv;

                using var decryptor = aes.CreateDecryptor();
                var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex)
            {
                _logService.Error("解密API密钥失败", "ApiKeyService", ex);
                return "";
            }
        }

        /// <summary>
        /// 保存API密钥
        /// </summary>
        public void SaveApiKey(string provider, string apiKey, string? description = null)
        {
            var encryptedKey = EncryptApiKey(apiKey);

            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT OR REPLACE INTO ApiKeys (Provider, EncryptedKey, Description, CreatedAt, UpdatedAt)
                VALUES ($provider, $encryptedKey, $description, $createdAt, $updatedAt)";

            command.Parameters.AddWithValue("$provider", provider);
            command.Parameters.AddWithValue("$encryptedKey", encryptedKey);
            command.Parameters.AddWithValue("$description", description ?? "");
            command.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("O"));
            command.Parameters.AddWithValue("$updatedAt", DateTime.Now.ToString("O"));

            command.ExecuteNonQuery();
            _logService.Info($"API密钥已保存: {provider}", "ApiKeyService");
        }

        /// <summary>
        /// 获取API密钥
        /// </summary>
        public string GetApiKey(string provider)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT EncryptedKey FROM ApiKeys WHERE Provider = $provider";
            command.Parameters.AddWithValue("$provider", provider);

            var result = command.ExecuteScalar();
            if (result == null || string.IsNullOrEmpty(result.ToString()))
            {
                return "";
            }

            var encryptedKey = result.ToString();
            return string.IsNullOrEmpty(encryptedKey) ? "" : DecryptApiKey(encryptedKey);
        }

        /// <summary>
        /// 获取所有API密钥信息（不含实际密钥）
        /// </summary>
        public List<ApiKeyInfo> GetAllApiKeyInfos()
        {
            var keys = new List<ApiKeyInfo>();

            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Provider, Description, CreatedAt, UpdatedAt FROM ApiKeys";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                keys.Add(new ApiKeyInfo
                {
                    Provider = reader.GetString(0),
                    Description = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    CreatedAt = DateTime.Parse(reader.GetString(2)),
                    UpdatedAt = DateTime.Parse(reader.GetString(3)),
                    HasKey = true
                });
            }

            return keys;
        }

        /// <summary>
        /// 删除API密钥
        /// </summary>
        public void DeleteApiKey(string provider)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM ApiKeys WHERE Provider = $provider";
            command.Parameters.AddWithValue("$provider", provider);
            command.ExecuteNonQuery();

            _logService.Info($"API密钥已删除: {provider}", "ApiKeyService");
        }

        /// <summary>
        /// 验证API密钥格式
        /// </summary>
        public bool ValidateApiKeyFormat(string provider, string apiKey)
        {
            if (string.IsNullOrEmpty(apiKey))
                return false;

            return provider.ToLower() switch
            {
                "openai" => apiKey.StartsWith("sk-") && apiKey.Length >= 20,
                "anthropic" => apiKey.StartsWith("sk-ant-") && apiKey.Length >= 20,
                "google" => apiKey.Length >= 20,
                "azure" => apiKey.Length >= 32,
                _ => apiKey.Length >= 10
            };
        }

        /// <summary>
        /// 获取支持的API提供商列表
        /// </summary>
        public List<ApiProvider> GetSupportedProviders()
        {
            return new List<ApiProvider>
            {
                new ApiProvider { Id = "openai", Name = "OpenAI", KeyPrefix = "sk-", Description = "GPT-4, GPT-3.5等模型" },
                new ApiProvider { Id = "anthropic", Name = "Anthropic", KeyPrefix = "sk-ant-", Description = "Claude系列模型" },
                new ApiProvider { Id = "google", Name = "Google AI", KeyPrefix = "", Description = "Gemini系列模型" },
                new ApiProvider { Id = "azure", Name = "Azure OpenAI", KeyPrefix = "", Description = "Azure托管的OpenAI模型" },
                new ApiProvider { Id = "huggingface", Name = "Hugging Face", KeyPrefix = "hf_", Description = "开源模型API" },
                new ApiProvider { Id = "replicate", Name = "Replicate", KeyPrefix = "r8_", Description = "云端模型推理" }
            };
        }

        /// <summary>
        /// 测试API连接
        /// </summary>
        public async System.Threading.Tasks.Task<ApiTestResult> TestApiConnectionAsync(string provider, string? apiKey = null)
        {
            var key = apiKey ?? GetApiKey(provider);
            if (string.IsNullOrEmpty(key))
            {
                return new ApiTestResult { Success = false, Message = "未配置API密钥" };
            }

            try
            {
                using var httpClient = new System.Net.Http.HttpClient();
                httpClient.Timeout = TimeSpan.FromSeconds(10);

                var (url, headerName) = GetApiTestEndpoint(provider);
                if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(headerName))
                {
                    return new ApiTestResult { Success = true, Message = "已配置（无法直接测试）" };
                }

                httpClient.DefaultRequestHeaders.Add(headerName, headerName == "Authorization" ? $"Bearer {key}" : key);

                var response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    return new ApiTestResult { Success = true, Message = "连接成功" };
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return new ApiTestResult { Success = false, Message = "API密钥无效" };
                }
                else
                {
                    return new ApiTestResult { Success = false, Message = $"错误: {response.StatusCode}" };
                }
            }
            catch (Exception ex)
            {
                return new ApiTestResult { Success = false, Message = $"连接失败: {ex.Message}" };
            }
        }

        private (string? url, string? headerName) GetApiTestEndpoint(string provider)
        {
            return provider.ToLower() switch
            {
                "openai" => ("https://api.openai.com/v1/models", "Authorization"),
                "anthropic" => ("https://api.anthropic.com/v1/models", "x-api-key"),
                "google" => ("https://generativelanguage.googleapis.com/v1/models", "x-goog-api-key"),
                _ => (null, null)
            };
        }
    }

    public class ApiKeyInfo
    {
        public string Provider { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool HasKey { get; set; }
    }

    public class ApiProvider
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string KeyPrefix { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class ApiTestResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}