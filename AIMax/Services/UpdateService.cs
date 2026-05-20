using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AIMax.Services
{
    /// <summary>
    /// 更新检查服务
    /// </summary>
    public class UpdateService
    {
        private readonly HttpClient _httpClient;
        private readonly LogService _logService;
        private readonly ConfigService _configService;

        // GitHub 仓库地址
        private const string RepositoryUrl = "https://api.github.com/repos/aimax-team/aimax/releases/latest";
        private const string DownloadUrl = "https://github.com/aimax-team/aimax/releases/latest";

        public UpdateService(LogService logService, ConfigService configService)
        {
            _logService = logService;
            _configService = configService;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("AIMax-Updater");
        }

        /// <summary>
        /// 检查更新
        /// </summary>
        public async Task<UpdateInfo?> CheckForUpdatesAsync()
        {
            try
            {
                _logService.Info("开始检查更新...", "UpdateService");

                var response = await _httpClient.GetStringAsync(RepositoryUrl);
                var release = JsonSerializer.Deserialize<GitHubRelease>(response);

                if (release == null)
                {
                    _logService.Error("无法解析更新信息", "UpdateService");
                    return null;
                }

                var currentVersion = GetCurrentVersion();
                var latestVersion = ParseVersion(release.TagName);

                _logService.Info($"当前版本: {currentVersion}, 最新版本: {latestVersion}", "UpdateService");

                if (IsNewerVersion(latestVersion, currentVersion))
                {
                    _logService.Info($"发现新版本: {latestVersion}", "UpdateService");
                    return new UpdateInfo
                    {
                        Version = latestVersion,
                        ReleaseNotes = release.Body ?? "无更新说明",
                        DownloadUrl = DownloadUrl,
                        PublishDate = release.PublishedAt ?? DateTime.UtcNow
                    };
                }

                _logService.Info("已是最新版本", "UpdateService");
                return null;
            }
            catch (HttpRequestException ex)
            {
                _logService.Error($"网络错误: {ex.Message}", "UpdateService");
                return null;
            }
            catch (Exception ex)
            {
                _logService.Error($"检查更新失败: {ex.Message}", "UpdateService");
                return null;
            }
        }

        /// <summary>
        /// 获取当前版本
        /// </summary>
        private string GetCurrentVersion()
        {
            return "1.0.0"; // 从程序集或配置中读取
        }

        /// <summary>
        /// 解析版本号
        /// </summary>
        private string ParseVersion(string versionString)
        {
            if (versionString.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                versionString = versionString.Substring(1);
            }

            return Version.TryParse(versionString, out var version) ? version.ToString() : "0.0.0";
        }

        private bool IsNewerVersion(string latest, string current)
        {
            if (Version.TryParse(latest, out var latestV) && Version.TryParse(current, out var currentV))
            {
                return latestV > currentV;
            }
            return string.Compare(latest, current, StringComparison.Ordinal) > 0;
        }

        /// <summary>
        /// 自动检查更新（根据配置）
        /// </summary>
        public async Task CheckUpdatesAutomaticallyAsync()
        {
            var autoCheck = _configService.GetConfig("AutoCheckUpdates", "true");
            if (autoCheck.ToLower() != "true")
            {
                return;
            }

            var lastCheck = _configService.GetConfig("LastUpdateCheck", "");
            if (!string.IsNullOrEmpty(lastCheck))
            {
                var lastCheckDate = DateTime.Parse(lastCheck);
                var daysSinceLastCheck = (DateTime.Now - lastCheckDate).Days;

                // 每7天检查一次
                if (daysSinceLastCheck < 7)
                {
                    return;
                }
            }

            var updateInfo = await CheckForUpdatesAsync();
            if (updateInfo != null)
            {
                _configService.SetConfig("LastUpdateCheck", DateTime.Now.ToString("O"), "上次检查更新时间");
                _logService.Info($"发现新版本 {updateInfo.Version}，请访问 {updateInfo.DownloadUrl} 下载更新", "UpdateService");
            }
        }
    }

    public class UpdateInfo
    {
        public string Version { get; set; } = string.Empty;
        public string ReleaseNotes { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
    }

    public class GitHubRelease
    {
        [JsonPropertyName("tag_name")]
        public string TagName { get; set; } = string.Empty;

        [JsonPropertyName("body")]
        public string Body { get; set; } = string.Empty;

        [JsonPropertyName("published_at")]
        public DateTime? PublishedAt { get; set; }
    }
}