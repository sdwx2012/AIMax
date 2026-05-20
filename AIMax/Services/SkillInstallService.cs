using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AIMax.Services
{
    public class SkillInstallService
    {
        private const string InstallDirectoryConfigKey = "Skills.InstallDirectory";
        private readonly ConfigService _configService;
        private readonly LogService _logService;

        public SkillInstallService(ConfigService configService, LogService logService)
        {
            _configService = configService;
            _logService = logService;
        }

        public string GetInstallDirectory()
        {
            var defaultPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "AIMax",
                "Skills");
            return _configService.GetConfig(InstallDirectoryConfigKey, defaultPath);
        }

        public async Task<List<SkillSearchResult>> SearchSkillsAsync(string keyword)
        {
            var normalizedKeyword = string.IsNullOrWhiteSpace(keyword) ? "ai agent skill" : keyword.Trim();
            var query = Uri.EscapeDataString($"{normalizedKeyword} skill in:name,description,readme");
            var url = $"https://api.github.com/search/repositories?q={query}&sort=stars&order=desc&per_page=20";

            using var httpClient = CreateHttpClient();
            var json = await httpClient.GetStringAsync(url);
            var response = JsonConvert.DeserializeObject<GitHubSearchResponse>(json);

            return response?.Items?
                .Where(item => !string.IsNullOrWhiteSpace(item.FullName) && !string.IsNullOrWhiteSpace(item.HtmlUrl))
                .Select(item => new SkillSearchResult
                {
                    Name = item.Name ?? string.Empty,
                    FullName = item.FullName ?? string.Empty,
                    Description = item.Description ?? string.Empty,
                    HtmlUrl = item.HtmlUrl ?? string.Empty,
                    CloneUrl = item.CloneUrl ?? string.Empty,
                    DefaultBranch = string.IsNullOrWhiteSpace(item.DefaultBranch) ? "main" : item.DefaultBranch,
                    Stars = item.StargazersCount,
                    UpdatedAt = item.UpdatedAt
                })
                .ToList() ?? new List<SkillSearchResult>();
        }

        public async Task<SkillInstallResult> InstallSkillAsync(SkillSearchResult skill)
        {
            if (string.IsNullOrWhiteSpace(skill.FullName))
            {
                return new SkillInstallResult { Success = false, Message = "Skill 仓库信息不完整" };
            }

            var installRoot = GetInstallDirectory();
            Directory.CreateDirectory(installRoot);

            var targetName = SanitizePathName(skill.FullName.Replace('/', '-'));
            var targetPath = Path.Combine(installRoot, targetName);
            var tempPath = Path.Combine(Path.GetTempPath(), $"AIMaxSkill-{Guid.NewGuid():N}");
            var zipPath = Path.Combine(Path.GetTempPath(), $"AIMaxSkill-{Guid.NewGuid():N}.zip");

            try
            {
                using (var httpClient = CreateHttpClient())
                {
                    var zipUrl = $"https://api.github.com/repos/{skill.FullName}/zipball/{skill.DefaultBranch}";
                    var bytes = await httpClient.GetByteArrayAsync(zipUrl);
                    await File.WriteAllBytesAsync(zipPath, bytes);
                }

                ZipFile.ExtractToDirectory(zipPath, tempPath);
                var extractedRoot = Directory.GetDirectories(tempPath).FirstOrDefault();
                if (string.IsNullOrWhiteSpace(extractedRoot))
                {
                    return new SkillInstallResult { Success = false, Message = "下载内容为空，未找到可安装文件" };
                }

                if (Directory.Exists(targetPath))
                {
                    var backupPath = $"{targetPath}.backup-{DateTime.Now:yyyyMMddHHmmss}";
                    Directory.Move(targetPath, backupPath);
                }

                Directory.Move(extractedRoot, targetPath);
                _logService.Info($"Skill 已安装: {skill.FullName} -> {targetPath}", "SkillInstallService");
                return new SkillInstallResult { Success = true, Message = $"Skill 已安装到 {targetPath}", InstallPath = targetPath };
            }
            catch (Exception ex)
            {
                _logService.Error($"安装 Skill 失败: {skill.FullName}", "SkillInstallService", ex);
                return new SkillInstallResult { Success = false, Message = ex.Message };
            }
            finally
            {
                TryDeleteFile(zipPath);
                TryDeleteDirectory(tempPath);
            }
        }

        private static HttpClient CreateHttpClient()
        {
            var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("AIMax/1.0");
            httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return httpClient;
        }

        private static string SanitizePathName(string value)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            return new string(value.Select(ch => invalidChars.Contains(ch) ? '-' : ch).ToArray());
        }

        private static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
            }
        }

        private static void TryDeleteDirectory(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, true);
                }
            }
            catch
            {
            }
        }
    }

    public class SkillSearchResult
    {
        public string Name { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string HtmlUrl { get; set; } = string.Empty;
        public string CloneUrl { get; set; } = string.Empty;
        public string DefaultBranch { get; set; } = "main";
        public int Stars { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class SkillInstallResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string InstallPath { get; set; } = string.Empty;
    }

    internal class GitHubSearchResponse
    {
        [JsonProperty("items")]
        public List<GitHubRepositoryItem>? Items { get; set; }
    }

    internal class GitHubRepositoryItem
    {
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("full_name")]
        public string? FullName { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("html_url")]
        public string? HtmlUrl { get; set; }

        [JsonProperty("clone_url")]
        public string? CloneUrl { get; set; }

        [JsonProperty("default_branch")]
        public string? DefaultBranch { get; set; }

        [JsonProperty("stargazers_count")]
        public int StargazersCount { get; set; }

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}