using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AIMax.Services
{
    public class ModelProfileService
    {
        private const string ProfilesConfigKey = "Models.Profiles";

        private readonly ConfigService _configService;
        private readonly ApiKeyService _apiKeyService;
        private readonly LogService _logService;

        public ModelProfileService(ConfigService configService, ApiKeyService apiKeyService, LogService logService)
        {
            _configService = configService;
            _apiKeyService = apiKeyService;
            _logService = logService;
        }

        public List<ModelProfile> GetProfiles()
        {
            var json = _configService.GetConfig(ProfilesConfigKey, "[]");
            try
            {
                var stored = JsonConvert.DeserializeObject<List<ModelProfile>>(json) ?? new List<ModelProfile>();
                return stored.Select(DecryptProfile).ToList();
            }
            catch (Exception ex)
            {
                _logService.Error("读取模型配置失败", "ModelProfileService", ex);
                return new List<ModelProfile>();
            }
        }

        public void SaveProfiles(IEnumerable<ModelProfile> profiles)
        {
            var normalized = profiles
                .Where(p => !string.IsNullOrWhiteSpace(p.DisplayName) && !string.IsNullOrWhiteSpace(p.ModelId))
                .GroupBy(p => p.DisplayName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => EncryptProfile(NormalizeProfile(g.Last())))
                .ToList();

            var json = JsonConvert.SerializeObject(normalized, Formatting.Indented);
            _configService.SetConfig(ProfilesConfigKey, json, "模型配置列表");
            _logService.Info("模型配置已保存", "ModelProfileService");
        }

        public void SaveProfile(ModelProfile profile)
        {
            var profiles = GetProfiles();
            var normalized = NormalizeProfile(profile);
            var originalDisplayName = string.IsNullOrWhiteSpace(profile.OriginalDisplayName)
                ? normalized.DisplayName
                : profile.OriginalDisplayName.Trim();
            var index = profiles.FindIndex(p => string.Equals(p.DisplayName, originalDisplayName, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                profiles[index] = normalized;
            }
            else
            {
                profiles.Add(normalized);
            }

            SaveProfiles(profiles);
        }

        public void DeleteProfile(string displayName)
        {
            var profiles = GetProfiles()
                .Where(p => !string.Equals(p.DisplayName, displayName, StringComparison.OrdinalIgnoreCase))
                .ToList();
            SaveProfiles(profiles);
        }

        public async Task<ModelTestResult> TestModelAsync(ModelProfile profile)
        {
            var normalized = NormalizeProfile(profile);
            if (string.IsNullOrWhiteSpace(normalized.ApiKey))
            {
                return new ModelTestResult { Success = false, Message = "请先填写访问密钥" };
            }

            if (string.IsNullOrWhiteSpace(normalized.BaseUrl))
            {
                return new ModelTestResult { Success = false, Message = "请先填写接口地址" };
            }

            try
            {
                using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
                var endpoint = string.IsNullOrWhiteSpace(normalized.Endpoint) ? "/v1/responses" : normalized.Endpoint;
                var requestUrl = CombineUrl(normalized.BaseUrl, endpoint);
                using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);

                ApplyAuthHeaders(request, normalized);
                request.Content = new StringContent(BuildRequestBody(normalized), Encoding.UTF8, "application/json");

                var response = await httpClient.SendAsync(request);
                var responseText = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return new ModelTestResult { Success = true, Message = "模型测试通过" };
                }

                var detail = string.IsNullOrWhiteSpace(responseText) ? response.ReasonPhrase : responseText;
                return new ModelTestResult { Success = false, Message = $"测试失败: {(int)response.StatusCode} {detail}" };
            }
            catch (Exception ex)
            {
                return new ModelTestResult { Success = false, Message = $"测试失败: {ex.Message}" };
            }
        }

        private static ModelProfile NormalizeProfile(ModelProfile profile)
        {
            return new ModelProfile
            {
                Provider = string.IsNullOrWhiteSpace(profile.Provider) ? "openai" : profile.Provider.Trim().ToLowerInvariant(),
                DisplayName = profile.DisplayName?.Trim() ?? string.Empty,
                ModelId = profile.ModelId?.Trim() ?? string.Empty,
                ApiKey = profile.ApiKey?.Trim() ?? string.Empty,
                BaseUrl = profile.BaseUrl?.Trim().TrimEnd('/') ?? string.Empty,
                ContextWindow = profile.ContextWindow,
                MaxOutputTokens = profile.MaxOutputTokens,
                ReasoningEffort = string.IsNullOrWhiteSpace(profile.ReasoningEffort) ? "高" : profile.ReasoningEffort.Trim(),
                Endpoint = string.IsNullOrWhiteSpace(profile.Endpoint) ? "/v1/responses" : profile.Endpoint.Trim(),
                ExtraJsonEnabled = profile.ExtraJsonEnabled,
                ExtraJson = profile.ExtraJson?.Trim() ?? string.Empty,
                Notes = profile.Notes?.Trim() ?? string.Empty,
                LastTestResult = profile.LastTestResult?.Trim() ?? string.Empty,
                UpdatedAt = DateTime.Now
            };
        }

        private ModelProfile EncryptProfile(ModelProfile profile)
        {
            profile.ApiKey = ProtectSecret(profile.ApiKey);
            return profile;
        }

        private ModelProfile DecryptProfile(ModelProfile profile)
        {
            profile.ApiKey = UnprotectSecret(profile.ApiKey);
            profile.OriginalDisplayName = profile.DisplayName;
            return profile;
        }

        private string ProtectSecret(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.StartsWith("enc:", StringComparison.Ordinal) ? value : $"enc:{_apiKeyService.EncryptApiKey(value)}";
        }

        private string UnprotectSecret(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.StartsWith("enc:", StringComparison.Ordinal) ? _apiKeyService.DecryptApiKey(value[4..]) : value;
        }

        private static string CombineUrl(string baseUrl, string endpoint)
        {
            return $"{baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
        }

        private static void ApplyAuthHeaders(HttpRequestMessage request, ModelProfile profile)
        {
            if (profile.Provider == "anthropic")
            {
                request.Headers.Add("x-api-key", profile.ApiKey);
                request.Headers.Add("anthropic-version", "2023-06-01");
                return;
            }

            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", profile.ApiKey);
        }

        private static string BuildRequestBody(ModelProfile profile)
        {
            JObject body;
            if (profile.Provider == "anthropic" || profile.Endpoint.Contains("/messages", StringComparison.OrdinalIgnoreCase))
            {
                body = new JObject
                {
                    ["model"] = profile.ModelId,
                    ["max_tokens"] = profile.MaxOutputTokens ?? 64,
                    ["messages"] = new JArray
                    {
                        new JObject
                        {
                            ["role"] = "user",
                            ["content"] = "ping"
                        }
                    }
                };
            }
            else if (profile.Endpoint.Contains("/chat/completions", StringComparison.OrdinalIgnoreCase))
            {
                body = new JObject
                {
                    ["model"] = profile.ModelId,
                    ["max_tokens"] = profile.MaxOutputTokens ?? 64,
                    ["messages"] = new JArray
                    {
                        new JObject
                        {
                            ["role"] = "user",
                            ["content"] = "ping"
                        }
                    }
                };
            }
            else
            {
                body = new JObject
                {
                    ["model"] = profile.ModelId,
                    ["input"] = "ping",
                    ["max_output_tokens"] = profile.MaxOutputTokens ?? 64
                };
            }

            if (profile.ExtraJsonEnabled && !string.IsNullOrWhiteSpace(profile.ExtraJson))
            {
                var extra = JObject.Parse(profile.ExtraJson);
                body.Merge(extra, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Replace });
            }

            return body.ToString(Formatting.None);
        }
    }

    public class ModelProfile
    {
        public string Provider { get; set; } = "openai";
        public string DisplayName { get; set; } = string.Empty;
        public string ModelId { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public int? ContextWindow { get; set; }
        public int? MaxOutputTokens { get; set; }
        public string ReasoningEffort { get; set; } = "高";
        public string Endpoint { get; set; } = "/v1/responses";
        public bool ExtraJsonEnabled { get; set; }
        public string ExtraJson { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string LastTestResult { get; set; } = string.Empty;

        [Newtonsoft.Json.JsonIgnore]
        public string OriginalDisplayName { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    public class ModelTestResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}