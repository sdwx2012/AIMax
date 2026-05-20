using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace AIMax.Services
{
    public class ClaudeCodeSwitchService
    {
        private const string ProfilesConfigKey = "ClaudeCode.Switch.Profiles";
        private const string ActiveProfileConfigKey = "ClaudeCode.Switch.ActiveProfile";

        private readonly ConfigService _configService;
        private readonly LogService _logService;
        private readonly ApiKeyService _apiKeyService;

        public ClaudeCodeSwitchService(ConfigService configService, LogService logService, ApiKeyService apiKeyService)
        {
            _configService = configService;
            _logService = logService;
            _apiKeyService = apiKeyService;
        }

        public List<ClaudeCodeProfile> GetProfiles()
        {
            var json = _configService.GetConfig(ProfilesConfigKey, "[]");
            try
            {
                var storedProfiles = JsonConvert.DeserializeObject<List<ClaudeCodeProfile>>(json) ?? new List<ClaudeCodeProfile>();
                return storedProfiles.Select(DecryptProfileSecrets).ToList();
            }
            catch (Exception ex)
            {
                _logService.Error("读取 Claude Code 配置失败", "ClaudeCodeSwitchService", ex);
                return new List<ClaudeCodeProfile>();
            }
        }

        public void SaveProfiles(IEnumerable<ClaudeCodeProfile> profiles)
        {
            var normalized = profiles
                .Where(p => !string.IsNullOrWhiteSpace(p.Name))
                .GroupBy(p => p.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => EncryptProfileSecrets(NormalizeProfile(g.Last())))
                .ToList();

            var json = JsonConvert.SerializeObject(normalized, Formatting.Indented);
            _configService.SetConfig(ProfilesConfigKey, json, "Claude Code 配置切换列表");
        }

        public string GetActiveProfileName()
        {
            return _configService.GetConfig(ActiveProfileConfigKey, string.Empty);
        }

        public ClaudeCodeSwitchResult ApplyProfile(string name)
        {
            var profile = GetProfiles().FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            if (profile == null)
            {
                return new ClaudeCodeSwitchResult { Success = false, Message = "未找到要切换的配置" };
            }

            return ApplyProfile(profile);
        }

        public ClaudeCodeSwitchResult ApplyProfile(ClaudeCodeProfile profile)
        {
            if (string.IsNullOrWhiteSpace(profile.Name))
            {
                return new ClaudeCodeSwitchResult { Success = false, Message = "配置名称不能为空" };
            }

            try
            {
                var normalized = NormalizeProfile(profile);

                SetUserEnvironment("ANTHROPIC_BASE_URL", normalized.BaseUrl);
                SetUserEnvironment("ANTHROPIC_API_KEY", normalized.ApiKey);
                SetUserEnvironment("ANTHROPIC_AUTH_TOKEN", normalized.AuthToken);
                SetUserEnvironment("ANTHROPIC_MODEL", normalized.Model);
                SetUserEnvironment("ANTHROPIC_SMALL_FAST_MODEL", normalized.SmallFastModel);

                _configService.SetConfig(ActiveProfileConfigKey, normalized.Name, "当前 Claude Code 配置");
                _logService.Info($"Claude Code 配置已切换: {normalized.Name}", "ClaudeCodeSwitchService");

                return new ClaudeCodeSwitchResult
                {
                    Success = true,
                    Message = "Claude Code 配置已切换。新打开的终端和 Claude Code 进程会使用该配置"
                };
            }
            catch (Exception ex)
            {
                _logService.Error("切换 Claude Code 配置失败", "ClaudeCodeSwitchService", ex);
                return new ClaudeCodeSwitchResult { Success = false, Message = ex.Message };
            }
        }

        private static ClaudeCodeProfile NormalizeProfile(ClaudeCodeProfile profile)
        {
            return new ClaudeCodeProfile
            {
                Name = profile.Name.Trim(),
                BaseUrl = profile.BaseUrl?.Trim() ?? string.Empty,
                ApiKey = profile.ApiKey?.Trim() ?? string.Empty,
                AuthToken = profile.AuthToken?.Trim() ?? string.Empty,
                Model = profile.Model?.Trim() ?? string.Empty,
                SmallFastModel = profile.SmallFastModel?.Trim() ?? string.Empty,
                Description = profile.Description?.Trim() ?? string.Empty
            };
        }

        private ClaudeCodeProfile EncryptProfileSecrets(ClaudeCodeProfile profile)
        {
            return new ClaudeCodeProfile
            {
                Name = profile.Name,
                BaseUrl = profile.BaseUrl,
                ApiKey = ProtectSecret(profile.ApiKey),
                AuthToken = ProtectSecret(profile.AuthToken),
                Model = profile.Model,
                SmallFastModel = profile.SmallFastModel,
                Description = profile.Description
            };
        }

        private ClaudeCodeProfile DecryptProfileSecrets(ClaudeCodeProfile profile)
        {
            return new ClaudeCodeProfile
            {
                Name = profile.Name,
                BaseUrl = profile.BaseUrl,
                ApiKey = UnprotectSecret(profile.ApiKey),
                AuthToken = UnprotectSecret(profile.AuthToken),
                Model = profile.Model,
                SmallFastModel = profile.SmallFastModel,
                Description = profile.Description
            };
        }

        private string ProtectSecret(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            if (value.StartsWith("enc:v1:", StringComparison.Ordinal))
            {
                return value;
            }

            return $"enc:v1:{_apiKeyService.EncryptApiKey(value)}";
        }

        private string UnprotectSecret(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            if (!value.StartsWith("enc:v1:", StringComparison.Ordinal))
            {
                return value;
            }

            return _apiKeyService.DecryptApiKey(value.Substring("enc:v1:".Length));
        }

        private static void SetUserEnvironment(string name, string value)
        {
            var normalized = string.IsNullOrWhiteSpace(value) ? null : value;
            Environment.SetEnvironmentVariable(name, normalized, EnvironmentVariableTarget.User);
            Environment.SetEnvironmentVariable(name, normalized, EnvironmentVariableTarget.Process);
        }
    }

    public class ClaudeCodeProfile
    {
        public string Name { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string AuthToken { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string SmallFastModel { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class ClaudeCodeSwitchResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}