using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace AIMax.Services
{
    /// <summary>
    /// AI工具安装管理器
    /// </summary>
    public class ToolInstallManager
    {
        private readonly DatabaseManager _dbManager;
        private readonly LogService _logService;
        private readonly HttpClient _httpClient;

        public event EventHandler<InstallProgressEventArgs>? InstallProgressChanged;

        public ToolInstallManager(DatabaseManager dbManager, LogService logService)
        {
            _dbManager = dbManager;
            _logService = logService;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// 获取所有支持的AI工具
        /// </summary>
        public List<ToolInfo> GetSupportedTools()
        {
            return new List<ToolInfo>
            {
                new ToolInfo
                {
                    Id = "cursor",
                    Name = "Cursor",
                    Description = "AI驱动的代码编辑器",
                    DownloadUrl = "https://cursor.sh/downloads",
                    Version = "latest",
                    Category = "Editor"
                },
                new ToolInfo
                {
                    Id = "vscode-copilot",
                    Name = "VS Code Copilot",
                    Description = "GitHub Copilot插件 for VS Code",
                    DownloadUrl = "https://marketplace.visualstudio.com/items?itemName=GitHub.copilot",
                    Version = "latest",
                    Category = "Plugin"
                },
                new ToolInfo
                {
                    Id = "ollama",
                    Name = "Ollama",
                    Description = "本地大模型运行环境",
                    DownloadUrl = "https://ollama.ai/download",
                    Version = "latest",
                    Category = "Runtime"
                },
                new ToolInfo
                {
                    Id = "jetbrains-ai",
                    Name = "JetBrains AI Assistant",
                    Description = "JetBrains IDE AI助手插件",
                    DownloadUrl = "https://plugins.jetbrains.com/plugin/22282-ai-assistant",
                    Version = "latest",
                    Category = "Plugin"
                },
                new ToolInfo
                {
                    Id = "codex-cli",
                    Name = "Codex CLI",
                    Description = "OpenAI Codex命令行工具",
                    DownloadUrl = "https://github.com/openai/codex",
                    Version = "latest",
                    Category = "CLI"
                },
                new ToolInfo
                {
                    Id = "codex-code-app",
                    Name = "Codex Code App",
                    Description = "Codex Code桌面应用",
                    DownloadUrl = "https://openai.com/codex",
                    Version = "latest",
                    Category = "App"
                },
                new ToolInfo
                {
                    Id = "aider",
                    Name = "Aider",
                    Description = "AI结对编程命令行工具",
                    DownloadUrl = "https://aider.chat",
                    Version = "latest",
                    Category = "PythonCLI"
                },
                new ToolInfo
                {
                    Id = "claude-code-cli",
                    Name = "Claude Code CLI",
                    Description = "Anthropic Claude Code命令行工具",
                    DownloadUrl = "https://docs.anthropic.com/claude-code",
                    Version = "latest",
                    Category = "CLI"
                },
                new ToolInfo
                {
                    Id = "claude-code-app",
                    Name = "Claude Code App",
                    Description = "Claude桌面应用",
                    DownloadUrl = "https://claude.ai/download",
                    Version = "latest",
                    Category = "App"
                },
                new ToolInfo
                {
                    Id = "opencode",
                    Name = "OpenCode",
                    Description = "开源AI编码命令行工具",
                    DownloadUrl = "https://opencode.ai",
                    Version = "latest",
                    Category = "CLI"
                },
                new ToolInfo
                {
                    Id = "pi-app",
                    Name = "Pi",
                    Description = "Inflection Pi桌面应用",
                    DownloadUrl = "https://pi.ai",
                    Version = "latest",
                    Category = "App"
                },
                new ToolInfo
                {
                    Id = "qwen-code",
                    Name = "Qwen Code",
                    Description = "通义千问代码命令行工具",
                    DownloadUrl = "https://github.com/QwenLM/qwen-code",
                    Version = "latest",
                    Category = "CLI"
                }
            };
        }

        /// <summary>
        /// 检测已安装的工具
        /// </summary>
        public List<InstalledTool> DetectInstalledTools()
        {
            var installed = new List<InstalledTool>();
            var tools = GetSupportedTools();

            foreach (var tool in tools)
            {
                var installPath = DetectToolPath(tool.Id);
                if (!string.IsNullOrEmpty(installPath))
                {
                    installed.Add(new InstalledTool
                    {
                        ToolId = tool.Id,
                        Name = tool.Name,
                        InstallPath = installPath,
                        InstalledDate = File.GetCreationTime(installPath),
                        Version = GetToolVersion(tool.Id, installPath)
                    });
                }
            }

            return installed;
        }

        /// <summary>
        /// 检测工具安装路径
        /// </summary>
        private string? DetectToolPath(string toolId)
        {
            var possiblePaths = toolId switch
            {
                "cursor" => new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "cursor", "Cursor.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Cursor", "Cursor.exe"),
                },
                "vscode-copilot" => new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".vscode", "extensions", "github.copilot-*"),
                },
                "vscode" => new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Microsoft VS Code", "Code.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft VS Code", "Code.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft VS Code", "Code.exe"),
                },
                "ollama" => new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Ollama", "ollama.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Ollama", "ollama.exe"),
                },
                "codex-cli" => GetCommandPaths("codex"),
                "aider" => GetCommandPaths("aider"),
                "claude-code-cli" => GetCommandPaths("claude"),
                "opencode" => GetCommandPaths("opencode"),
                "qwen-code" => GetCommandPaths("qwen"),
                "claude-code-app" => new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Claude", "Claude.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Claude", "Claude.exe"),
                },
                "codex-code-app" => new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "ChatGPT", "ChatGPT.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "ChatGPT", "ChatGPT.exe"),
                },
                "pi-app" => new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Pi", "Pi.exe"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Pi", "Pi.exe"),
                },
                _ => Array.Empty<string>()
            };

            foreach (var path in possiblePaths)
            {
                if (path.Contains("*"))
                {
                    var directory = Path.GetDirectoryName(path);
                    var pattern = Path.GetFileName(path).Replace("*", "");
                    if (!string.IsNullOrEmpty(directory) && Directory.Exists(directory))
                    {
                        var match = Directory.GetDirectories(directory, "*" + pattern + "*").FirstOrDefault();
                        if (!string.IsNullOrEmpty(match))
                        {
                            return match;
                        }
                    }
                }
                else if (File.Exists(path))
                {
                    return path;
                }
            }

            return null;
        }

        /// <summary>
        /// 获取工具版本
        /// </summary>
        private string GetToolVersion(string toolId, string installPath)
        {
            try
            {
                var version = System.Diagnostics.FileVersionInfo.GetVersionInfo(installPath);
                return version.FileVersion ?? "unknown";
            }
            catch
            {
                return "unknown";
            }
        }

        /// <summary>
        /// 安装工具
        /// </summary>
        public async Task<InstallResult> InstallToolAsync(string toolId, string? targetPath = null)
        {
            var tools = GetSupportedTools();
            var tool = tools.FirstOrDefault(t => t.Id == toolId);
            if (tool == null)
            {
                return new InstallResult { Success = false, Message = "未找到工具" };
            }

            try
            {
                _logService.Info($"开始安装工具: {tool.Name}", "ToolInstallManager");
                OnInstallProgressChanged(0, "准备安装...");

                // 根据工具类型选择安装方式
                var result = tool.Category switch
                {
                    "Editor" => await InstallEditorToolAsync(tool, targetPath),
                    "Plugin" => await InstallPluginToolAsync(tool),
                    "Runtime" => await InstallRuntimeToolAsync(tool, targetPath),
                    "CLI" => await InstallCliToolAsync(tool, targetPath),
                    "PythonCLI" => await InstallPythonCliToolAsync(tool),
                    "App" => await InstallAppToolAsync(tool, targetPath),
                    _ => new InstallResult { Success = false, Message = "不支持的工具类型" }
                };

                if (result.Success && result.ShouldSave)
                {
                    SaveInstalledTool(tool, result.InstallPath);
                    _logService.Info($"工具安装成功: {tool.Name}", "ToolInstallManager");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logService.Error($"安装工具失败: {tool.Name}", "ToolInstallManager", ex);
                return new InstallResult { Success = false, Message = ex.Message };
            }
        }

        private async Task<InstallResult> InstallEditorToolAsync(ToolInfo tool, string? targetPath)
        {
            var packageId = GetWingetPackageId(tool.Id);
            if (!string.IsNullOrEmpty(packageId))
            {
                OnInstallProgressChanged(10, "正在通过命令行安装...");
                var wingetResult = await InstallWithWingetAsync(tool, targetPath, "命令行安装不可用");
                if (wingetResult.Success)
                {
                    return wingetResult;
                }

                _logService.Warning($"{tool.Name} 命令行安装失败，尝试下载安装: {wingetResult.Message}", "ToolInstallManager");
            }

            OnInstallProgressChanged(10, "正在下载安装程序...");

            var tempPath = Path.Combine(Path.GetTempPath(), $"{tool.Id}-setup.exe");
            var downloadResult = await DownloadInstallerAsync(tool.Id, tempPath, 10, 80);
            if (!downloadResult.Success)
            {
                return OpenDownloadPage(tool, $"下载安装失败，已打开官方下载页: {downloadResult.Message}");
            }

            OnInstallProgressChanged(90, "正在执行安装程序...");

            var installPath = targetPath ?? GetDefaultInstallPath(tool.Id);
            var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = tempPath,
                Arguments = $"/S /D={installPath}",
                UseShellExecute = true
            });

            if (process == null)
            {
                File.Delete(tempPath);
                return new InstallResult { Success = false, Message = "无法启动安装程序" };
            }

            await process.WaitForExitAsync();

            try
            {
                File.Delete(tempPath);
            }
            catch
            {
                // 忽略删除临时文件的错误
            }

            OnInstallProgressChanged(100, "安装完成");

            return new InstallResult
            {
                Success = process.ExitCode == 0,
                Message = process.ExitCode == 0 ? "安装成功" : $"安装失败，退出码: {process.ExitCode}",
                InstallPath = installPath
            };
        }

        private async Task<InstallResult> InstallPluginToolAsync(ToolInfo tool)
        {
            OnInstallProgressChanged(20, "正在检查宿主程序...");

            // 检查宿主程序是否已安装
            var hostPath = tool.Id switch
            {
                "vscode-copilot" => DetectToolPath("vscode"),
                "jetbrains-ai" => DetectJetBrainsIde(),
                _ => null
            };

            if (string.IsNullOrEmpty(hostPath))
            {
                return new InstallResult { Success = false, Message = "请先安装宿主程序" };
            }

            OnInstallProgressChanged(50, "正在安装插件...");

            // 执行插件安装命令
            var installCommand = tool.Id switch
            {
                "vscode-copilot" => $"code --install-extension GitHub.copilot",
                "jetbrains-ai" => "idea plugins --install AIAssistant",
                _ => null
            };

            if (installCommand == null)
            {
                return new InstallResult { Success = false, Message = "不支持自动安装此插件" };
            }

            var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c {installCommand}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });

            if (process == null)
            {
                return new InstallResult { Success = false, Message = "无法启动插件安装命令" };
            }

            await process.WaitForExitAsync();

            OnInstallProgressChanged(100, "安装完成");

            return new InstallResult
            {
                Success = process.ExitCode == 0,
                Message = process.ExitCode == 0 ? "插件安装成功" : "插件安装失败",
                InstallPath = hostPath
            };
        }

        private async Task<InstallResult> InstallRuntimeToolAsync(ToolInfo tool, string? targetPath)
        {
            OnInstallProgressChanged(10, "正在下载...");

            var tempPath = Path.Combine(Path.GetTempPath(), $"{tool.Id}-setup.exe");
            var downloadResult = await DownloadInstallerAsync(tool.Id, tempPath, 10, 60);
            if (!downloadResult.Success)
            {
                return downloadResult;
            }

            OnInstallProgressChanged(70, "正在安装...");

            var installPath = targetPath ?? GetDefaultInstallPath(tool.Id);
            var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = tempPath,
                Arguments = $"/S /D={installPath}",
                UseShellExecute = true
            });

            if (process == null)
            {
                File.Delete(tempPath);
                return new InstallResult { Success = false, Message = "无法启动安装程序" };
            }

            await process.WaitForExitAsync();

            try
            {
                File.Delete(tempPath);
            }
            catch
            {
                // 忽略删除临时文件的错误
            }

            OnInstallProgressChanged(100, "安装完成");

            return new InstallResult
            {
                Success = process.ExitCode == 0,
                Message = process.ExitCode == 0 ? "安装成功" : $"安装失败，退出码: {process.ExitCode}",
                InstallPath = installPath
            };
        }

        private async Task<InstallResult> InstallCliToolAsync(ToolInfo tool, string? targetPath)
        {
            OnInstallProgressChanged(20, "正在检查环境...");

            var packageManager = ResolvePackageManagerExecutable("npm");
            if (string.IsNullOrEmpty(packageManager))
            {
                var nodeInstallResult = await InstallNodeJsWithWingetAsync();
                if (!nodeInstallResult.Success)
                {
                    return nodeInstallResult;
                }

                packageManager = ResolvePackageManagerExecutable("npm");
                if (string.IsNullOrEmpty(packageManager))
                {
                    return new InstallResult { Success = false, Message = "Node.js 已安装但仍未找到 npm，请重启应用后重试" };
                }
            }

            OnInstallProgressChanged(50, "正在通过 npm 安装...");

            var installArguments = tool.Id switch
            {
                "codex-cli" => "install -g @openai/codex --registry=https://registry.npmmirror.com",
                "claude-code-cli" => "install -g @anthropic-ai/claude-code --registry=https://registry.npmmirror.com",
                "opencode" => "install -g opencode-ai --registry=https://registry.npmmirror.com",
                "qwen-code" => "install -g @qwen-code/qwen-code --registry=https://registry.npmmirror.com",
                _ => $"install -g {tool.Id} --registry=https://registry.npmmirror.com"
            };

            try
            {
                using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = packageManager,
                    Arguments = installArguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                });

                if (process == null)
                {
                    return new InstallResult { Success = false, Message = "无法启动 npm" };
                }

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();
                var output = await outputTask;
                var error = await errorTask;

                OnInstallProgressChanged(100, "安装完成");

                if (process.ExitCode == 0)
                {
                    return new InstallResult { Success = true, Message = "CLI工具安装成功" };
                }

                var details = string.Join(" ", new[] { output, error }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
                return new InstallResult
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(details)
                        ? $"CLI工具安装失败，退出码: {process.ExitCode}"
                        : $"CLI工具安装失败，退出码: {process.ExitCode}，详情: {details}"
                };
            }
            catch (Exception ex)
            {
                _logService.Error($"CLI工具安装失败: {ex.Message}", "ToolInstallManager", ex);
                return new InstallResult { Success = false, Message = $"CLI工具安装失败: {ex.Message}" };
            }
        }

        private async Task<InstallResult> InstallPythonCliToolAsync(ToolInfo tool)
        {
            OnInstallProgressChanged(20, "正在检查 Python 环境...");

            var python = ResolvePackageManagerExecutable("python") ?? ResolvePackageManagerExecutable("py");
            if (string.IsNullOrEmpty(python))
            {
                return new InstallResult { Success = false, Message = "未找到 Python。请先安装 Python 3.10+ 后重试" };
            }

            var packageName = tool.Id switch
            {
                "aider" => "aider-chat",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(packageName))
            {
                return new InstallResult { Success = false, Message = "未配置 Python 包名" };
            }

            OnInstallProgressChanged(50, "正在通过 pip 安装...");

            var result = await RunProcessAsync(
                python,
                $"-m pip install -U {packageName} -i https://pypi.tuna.tsinghua.edu.cn/simple",
                "Python CLI工具安装失败");

            if (!result.Success)
            {
                return result;
            }

            OnInstallProgressChanged(100, "安装完成");
            return new InstallResult
            {
                Success = true,
                Message = "Python CLI工具安装成功",
                InstallPath = DetectToolPath(tool.Id) ?? string.Empty
            };
        }

        private async Task<InstallResult> InstallAppToolAsync(ToolInfo tool, string? targetPath)
        {
            OnInstallProgressChanged(20, "正在通过命令行安装应用...");

            var packageId = GetWingetPackageId(tool.Id);
            if (string.IsNullOrEmpty(packageId))
            {
                return OpenDownloadPage(tool, $"{tool.Name} 暂未配置可靠的命令行安装包，已打开官方下载页");
            }

            var wingetResult = await InstallWithWingetAsync(tool, targetPath, "命令行安装不可用");
            if (wingetResult.Success)
            {
                return wingetResult;
            }

            _logService.Warning($"{tool.Name} 命令行安装失败，打开官方下载页: {wingetResult.Message}", "ToolInstallManager");
            return OpenDownloadPage(tool, $"命令行安装失败，已打开官方下载页: {wingetResult.Message}");
        }

        private async Task<InstallResult> InstallNodeJsWithWingetAsync()
        {
            OnInstallProgressChanged(30, "未找到 npm，正在尝试安装 Node.js LTS...");

            var winget = ResolveWingetExecutable();
            if (string.IsNullOrEmpty(winget))
            {
                return new InstallResult { Success = false, Message = "未找到 npm，且未找到 winget。请先安装 Node.js LTS，或从 Microsoft Store 安装“应用安装程序(App Installer)”后重试" };
            }

            try
            {
                using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = winget,
                    Arguments = "install --id OpenJS.NodeJS.LTS --exact --source winget --accept-package-agreements --accept-source-agreements --silent",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                });

                if (process == null)
                {
                    return new InstallResult { Success = false, Message = "未找到 npm，且无法启动 winget 安装 Node.js。请先安装 Node.js LTS 后重试" };
                }

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();
                var output = await outputTask;
                var error = await errorTask;

                if (process.ExitCode == 0)
                {
                    return new InstallResult { Success = true, Message = "Node.js 安装成功" };
                }

                var details = string.Join(" ", new[] { output, error }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
                return new InstallResult
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(details)
                        ? $"未找到 npm，Node.js 自动安装失败，退出码: {process.ExitCode}。请先安装 Node.js LTS 后重试"
                        : $"未找到 npm，Node.js 自动安装失败，退出码: {process.ExitCode}，详情: {details}"
                };
            }
            catch (Exception ex)
            {
                return new InstallResult { Success = false, Message = $"未找到 npm，且 winget 不可用或启动失败: {ex.Message}。请先安装 Node.js LTS 后重试" };
            }
        }

        private string? ResolvePackageManagerExecutable(string commandName)
        {
            var candidates = new List<string>();
            var extensions = new[] { ".cmd", ".exe", ".bat", string.Empty };

            foreach (var directory in GetPathDirectories())
            {
                foreach (var extension in extensions)
                {
                    candidates.Add(Path.Combine(directory, commandName + extension));
                }
            }

            var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (!string.IsNullOrEmpty(programFiles))
            {
                candidates.Add(Path.Combine(programFiles, "nodejs", commandName + ".cmd"));
                candidates.Add(Path.Combine(programFiles, "nodejs", commandName + ".exe"));
            }

            if (!string.IsNullOrEmpty(appData))
            {
                candidates.Add(Path.Combine(appData, "npm", commandName + ".cmd"));
            }

            return candidates.FirstOrDefault(File.Exists);
        }

        private IEnumerable<string> GetPathDirectories()
        {
            var path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            return path
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim().Trim('"'))
                .Where(Directory.Exists);
        }

        private string[] GetCommandPaths(string commandName)
        {
            var extensions = new[] { ".cmd", ".exe", ".bat", string.Empty };
            var candidates = GetPathDirectories()
                .SelectMany(directory => extensions.Select(extension => Path.Combine(directory, commandName + extension)))
                .ToList();

            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (!string.IsNullOrEmpty(appData))
            {
                candidates.AddRange(extensions.Select(extension => Path.Combine(appData, "npm", commandName + extension)));
                candidates.Add(Path.Combine(appData, "Python", "Scripts", commandName + ".exe"));
            }

            return candidates.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        }

        private string? ResolveWingetExecutable()
        {
            var candidates = GetCommandPaths("winget").ToList();
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrEmpty(localAppData))
            {
                var windowsApps = Path.Combine(localAppData, "Microsoft", "WindowsApps", "winget.exe");
                candidates.Add(windowsApps);
            }

            var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            if (!string.IsNullOrEmpty(programFiles))
            {
                var windowsAppsRoot = Path.Combine(programFiles, "WindowsApps");
                if (Directory.Exists(windowsAppsRoot))
                {
                    try
                    {
                        candidates.AddRange(Directory.GetFiles(windowsAppsRoot, "winget.exe", SearchOption.AllDirectories));
                    }
                    catch
                    {
                    }
                }
            }

            return candidates.Distinct(StringComparer.OrdinalIgnoreCase).FirstOrDefault(File.Exists);
        }

        private async Task<InstallResult> RunProcessAsync(string fileName, string arguments, string failurePrefix)
        {
            try
            {
                using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                });

                if (process == null)
                {
                    return new InstallResult { Success = false, Message = $"{failurePrefix}: 无法启动进程" };
                }

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();
                var output = await outputTask;
                var error = await errorTask;

                if (process.ExitCode == 0)
                {
                    return new InstallResult { Success = true, Message = "执行成功" };
                }

                var details = string.Join(" ", new[] { output, error }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
                return new InstallResult
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(details)
                        ? $"{failurePrefix}，退出码: {process.ExitCode}"
                        : $"{failurePrefix}，退出码: {process.ExitCode}，详情: {details}"
                };
            }
            catch (Exception ex)
            {
                return new InstallResult { Success = false, Message = $"{failurePrefix}: {ex.Message}" };
            }
        }

        private string GetWingetPackageId(string toolId)
        {
            return toolId switch
            {
                "cursor" => "Anysphere.Cursor",
                "codex-code-app" => "OpenAI.ChatGPT",
                "claude-code-app" => "Anthropic.Claude",
                _ => string.Empty
            };
        }

        private async Task<InstallResult> InstallWithWingetAsync(ToolInfo tool, string? targetPath, string directDownloadError)
        {
            OnInstallProgressChanged(20, "正在通过命令行安装...");

            var packageId = GetWingetPackageId(tool.Id);

            if (string.IsNullOrEmpty(packageId))
            {
                return new InstallResult { Success = false, Message = directDownloadError };
            }

            var winget = ResolveWingetExecutable();
            if (string.IsNullOrEmpty(winget))
            {
                return new InstallResult { Success = false, Message = $"{directDownloadError}; 未找到 winget" };
            }

            var arguments = $"install --id {packageId} --exact --source winget --accept-package-agreements --accept-source-agreements --silent";
            if (!string.IsNullOrWhiteSpace(targetPath))
            {
                arguments += $" --location \"{targetPath}\"";
            }

            try
            {
                using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = winget,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                });

                if (process == null)
                {
                    return new InstallResult { Success = false, Message = $"{directDownloadError}; winget 启动失败" };
                }

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();
                var output = await outputTask;
                var error = await errorTask;

                OnInstallProgressChanged(100, "安装完成");

                if (process.ExitCode == 0)
                {
                    return new InstallResult
                    {
                        Success = true,
                        Message = "已通过 winget 安装成功",
                        InstallPath = DetectToolPath(tool.Id) ?? GetDefaultInstallPath(tool.Id)
                    };
                }

                var details = string.Join(" ", new[] { output, error }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
                return new InstallResult
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(details)
                        ? $"{directDownloadError}; winget 安装失败，退出码: {process.ExitCode}"
                        : $"{directDownloadError}; winget 安装失败，退出码: {process.ExitCode}，详情: {details}"
                };
            }
            catch (Exception ex)
            {
                return new InstallResult { Success = false, Message = $"{directDownloadError}; winget 不可用或启动失败: {ex.Message}" };
            }
        }

        private InstallResult OpenDownloadPage(ToolInfo tool, string message)
        {
            try
            {
                var url = string.IsNullOrWhiteSpace(tool.DownloadUrl) ? "https://claude.ai/download" : tool.DownloadUrl;
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });

                OnInstallProgressChanged(100, "已打开官方下载页");
                return new InstallResult
                {
                    Success = true,
                    ShouldSave = false,
                    Message = message,
                    InstallPath = string.Empty
                };
            }
            catch (Exception ex)
            {
                return new InstallResult
                {
                    Success = false,
                    Message = $"无法打开官方下载页: {ex.Message}。请手动访问 {tool.DownloadUrl}"
                };
            }
        }

        private async Task<InstallResult> DownloadInstallerAsync(string toolId, string tempPath, int baseProgress, int progressRange)
        {
            var downloadUrls = GetDownloadUrls(toolId);
            if (downloadUrls.Count == 0)
            {
                return new InstallResult { Success = false, Message = "未配置下载地址" };
            }

            var errors = new List<string>();

            for (var index = 0; index < downloadUrls.Count; index++)
            {
                var url = downloadUrls[index];
                try
                {
                    OnInstallProgressChanged(baseProgress, $"正在下载...({index + 1}/{downloadUrls.Count})");
                    _logService.Info($"开始下载 {toolId}: {url}", "ToolInstallManager");

                    using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = $"{(int)response.StatusCode} {response.ReasonPhrase}: {url}";
                        errors.Add(error);
                        _logService.Warning($"下载地址不可用: {error}", "ToolInstallManager");
                        continue;
                    }

                    var totalBytes = response.Content.Headers.ContentLength ?? 0;
                    var downloadedBytes = 0L;

                    using (var contentStream = await response.Content.ReadAsStreamAsync())
                    using (var fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        var buffer = new byte[8192];
                        int bytesRead;
                        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            await fileStream.WriteAsync(buffer, 0, bytesRead);
                            downloadedBytes += bytesRead;

                            if (totalBytes > 0)
                            {
                                var progress = (int)((double)downloadedBytes / totalBytes * progressRange);
                                OnInstallProgressChanged(baseProgress + progress, "正在下载...");
                            }
                        }
                    }

                    if (new FileInfo(tempPath).Length == 0)
                    {
                        File.Delete(tempPath);
                        errors.Add($"下载文件为空: {url}");
                        continue;
                    }

                    if (!IsWindowsExecutable(tempPath))
                    {
                        File.Delete(tempPath);
                        errors.Add($"下载内容不是有效安装程序: {url}");
                        continue;
                    }

                    return new InstallResult { Success = true, Message = "下载成功" };
                }
                catch (Exception ex)
                {
                    try
                    {
                        if (File.Exists(tempPath))
                        {
                            File.Delete(tempPath);
                        }
                    }
                    catch
                    {
                    }

                    var error = $"{url} - {ex.Message}";
                    errors.Add(error);
                    _logService.Warning($"下载安装程序失败: {error}", "ToolInstallManager");
                }
            }

            var message = errors.Count == 0 ? "没有可用下载地址" : string.Join("; ", errors);
            return new InstallResult { Success = false, Message = $"下载失败: {message}" };
        }

        private bool IsWindowsExecutable(string path)
        {
            try
            {
                using var stream = File.OpenRead(path);
                if (stream.Length < 2)
                {
                    return false;
                }

                return stream.ReadByte() == 'M' && stream.ReadByte() == 'Z';
            }
            catch
            {
                return false;
            }
        }

        private List<string> GetDownloadUrls(string toolId)
        {
            return toolId switch
            {
                "cursor" => new List<string>
                {
                    "https://downloader.cursor.sh/windows/nsis/x64"
                },
                "ollama" => new List<string>
                {
                    "https://gh-proxy.com/https://github.com/ollama/ollama/releases/latest/download/OllamaSetup.exe",
                    "https://gh.llkk.cc/https://github.com/ollama/ollama/releases/latest/download/OllamaSetup.exe",
                    "https://github.com/ollama/ollama/releases/latest/download/OllamaSetup.exe"
                },
                _ => new List<string>()
            };
        }

        private string GetDownloadUrl(string toolId)
        {
            return GetDownloadUrls(toolId).FirstOrDefault() ?? string.Empty;
        }

        private string GetDefaultInstallPath(string toolId)
        {
            return toolId switch
            {
                "cursor" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "cursor"),
                "ollama" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Ollama"),
                _ => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", toolId)
            };
        }

        private string? DetectJetBrainsIde()
        {
            var possiblePaths = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "JetBrains", "IntelliJ IDEA*"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "JetBrains", "IntelliJ IDEA*"),
            };

            foreach (var path in possiblePaths)
            {
                var directory = Path.GetDirectoryName(path);
                var pattern = Path.GetFileName(path).Replace("*", "");
                if (Directory.Exists(directory))
                {
                    var match = Directory.GetDirectories(directory, "*" + pattern + "*").FirstOrDefault();
                    if (!string.IsNullOrEmpty(match))
                    {
                        return match;
                    }
                }
            }

            return null;
        }

        private void SaveInstalledTool(ToolInfo tool, string installPath)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT OR REPLACE INTO InstalledTools (ToolId, Name, InstallPath, InstalledDate, Version)
                VALUES ($toolId, $name, $installPath, $installedDate, $version)";

            command.Parameters.AddWithValue("$toolId", tool.Id);
            command.Parameters.AddWithValue("$name", tool.Name);
            command.Parameters.AddWithValue("$installPath", installPath ?? "");
            command.Parameters.AddWithValue("$installedDate", DateTime.Now.ToString("O"));
            command.Parameters.AddWithValue("$version", tool.Version);

            command.ExecuteNonQuery();
        }

        /// <summary>
        /// 卸载工具
        /// </summary>
        public async Task<InstallResult> UninstallToolAsync(string toolId)
        {
            try
            {
                var installedPath = DetectToolPath(toolId);
                if (string.IsNullOrEmpty(installedPath))
                {
                    return new InstallResult { Success = false, Message = "工具未安装" };
                }

                _logService.Info($"开始卸载工具: {toolId}", "ToolInstallManager");

                // 查找卸载程序
                var uninstaller = FindUninstaller(toolId, installedPath);
                if (uninstaller.HasValue)
                {
                    var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = uninstaller.Value.Path,
                        Arguments = uninstaller.Value.Arguments,
                        UseShellExecute = true
                    });

                    if (process == null)
                    {
                        return new InstallResult { Success = false, Message = "无法启动卸载程序" };
                    }

                    await process.WaitForExitAsync();

                    if (process.ExitCode == 0)
                    {
                        RemoveInstalledTool(toolId);
                        return new InstallResult { Success = true, Message = "卸载成功" };
                    }

                    return new InstallResult { Success = false, Message = "卸载失败" };
                }

                // 手动删除
                if (Directory.Exists(installedPath))
                {
                    Directory.Delete(installedPath, true);
                }
                else if (File.Exists(installedPath))
                {
                    File.Delete(installedPath);
                }

                RemoveInstalledTool(toolId);
                return new InstallResult { Success = true, Message = "已删除工具文件" };
            }
            catch (Exception ex)
            {
                _logService.Error($"卸载工具失败: {toolId}", "ToolInstallManager", ex);
                return new InstallResult { Success = false, Message = ex.Message };
            }
        }

        private (string Path, string Arguments)? FindUninstaller(string toolId, string installPath)
        {
            var installDirectory = Path.GetDirectoryName(installPath);
            if (string.IsNullOrEmpty(installDirectory))
            {
                return null;
            }

            var uninstallerPath = toolId switch
            {
                "cursor" => Path.Combine(installDirectory, "unins000.exe"),
                "ollama" => Path.Combine(installDirectory, "uninstall.exe"),
                _ => null
            };

            if (uninstallerPath != null && File.Exists(uninstallerPath))
            {
                return (uninstallerPath, "/S");
            }

            return null;
        }

        private void RemoveInstalledTool(string toolId)
        {
            using var connection = _dbManager.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM InstalledTools WHERE ToolId = $toolId";
            command.Parameters.AddWithValue("$toolId", toolId);
            command.ExecuteNonQuery();
        }

        protected virtual void OnInstallProgressChanged(int progress, string status)
        {
            InstallProgressChanged?.Invoke(this, new InstallProgressEventArgs
            {
                Progress = progress,
                Status = status
            });
        }
    }

    public class InstallProgressEventArgs : EventArgs
    {
        public int Progress { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class InstallResult
    {
        public bool Success { get; set; }
        public bool ShouldSave { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public string InstallPath { get; set; } = string.Empty;
    }

    public class InstalledTool
    {
        public string ToolId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string InstallPath { get; set; } = string.Empty;
        public DateTime InstalledDate { get; set; }
        public string Version { get; set; } = string.Empty;
    }

    public class ToolInfo
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string DownloadUrl { get; set; } = "";
        public string Version { get; set; } = "";
        public string Category { get; set; } = "";
    }
}