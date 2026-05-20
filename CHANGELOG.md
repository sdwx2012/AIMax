# AIMax 开发日志

## 2026-03-14 开发记录

### 已完成工作

#### 1. UI 优化与实时日志接入
- **日志页实时刷新**：安装/卸载/配置操作等日志实时写入数据库并同步到日志页。
- **历史日志回放**：启动时加载最近 300 条日志，不再只显示本次运行内存文本。
- **安装进度日志**：安装进度写入日志页，对下载进度做了去重，避免刷屏。
- **主界面自适应布局**：
  - 默认窗口更大（1100x700），最小尺寸 980x640。
  - 列表、按钮、状态栏随窗口尺寸自动调整。
  - 工具、配置、插件、模型、Skill 页面布局更紧凑。
- **日志服务增强**：
  - 新增 `LogEntry` 数据结构。
  - 新增 `LogWritten` 事件，支持订阅实时日志。
  - 新增 `GetRecentLogs()` 方法，支持历史日志回放。
  - 旧数据兼容：字段为空时安全处理。

#### 2. 日志服务重构
- 新增 `LogEntry` 类型，封装日志记录字段。
- 新增 `LogEntryWrittenEventArgs` 事件参数。
- 新增 `LogWritten` 事件，供界面订阅实时日志。
- 新增 `GetRecentLogs(int limit)` 方法，支持历史日志回放。
- 旧数据兼容：字段为空时安全处理。

#### 3. 主界面增强
- 新增 `OnLogWritten` 事件处理器，订阅日志服务实时日志。
- 新增 `LoadRecentLogs()` 方法，启动时加载历史日志。
- 新增 `AppendLog(LogEntry)` 重载，支持直接追加日志条目。
- 新增 `FormatLogEntry()` 方法，格式化日志输出。
- 新增 `ConfigureUiLayout()` 方法，主界面自适应布局。
- 新增 `ConfigureToolsLayout()`、`ConfigureConfigLayout()`、`ConfigurePluginLayout()`、`ConfigureModelManagementLayout()`、`ConfigureSkillManagementLayout()` 等布局方法。
- 新增 `_lastInstallProgressLog` 字段，避免安装进度刷屏。

#### 4. Skill 管理
- 新增 `SkillInstallService.cs`，支持从 GitHub 搜索并安装 Skill。
- 新增 `Skill管理` 标签页，支持在线搜索、安装、打开仓库/目录。
- 支持按 GitHub Star 数排序，默认关键词 `ai agent skill`。

#### 5. 模型管理
- 新增 `模型管理` 标签页，支持新增、编辑、删除、测试模型配置。
- 编辑窗口支持保存、保存并测试。
- 改名时保留覆盖原配置关系。

#### 6. Claude Code 功能页删除
- 删除 `Claude Code切换` 标签页/入口/主界面相关代码。
- 删除 `ClaudeCodeSwitchService.cs`。
- 确认无残留引用。

#### 7. 关于窗口优化
- “关于 AIMax”由简单提示改为独立窗口。
- 关于窗口支持展示 QQ 群二维码图片，图片路径为 `Assets\qq-group.png`。
- 增加更温和的 QQ 群交流提示：欢迎用户交流使用心得、反馈建议，并共同完善 AIMax。
- 项目已配置 `Assets` 目录内容复制到输出目录，便于后续替换或更新群二维码图片。

#### 8. 桌面应用安装流程优化
- Cursor、Claude Code App、Codex Code App 等桌面应用优先使用命令行安装。
- Cursor 安装顺序调整为：winget 安装失败后尝试直接下载，下载失败后打开官网。
- Claude Code App、Codex Code App 在命令行安装失败后回退到官网页面。
- `InstallWithWingetAsync` 只返回命令行安装结果，回退策略由调用方统一决定。

---

## 2024-03-14 开发记录

### 已完成工作

#### 1. 项目初始化
- 创建 .NET 8.0 WinForm 项目结构
- 配置项目依赖：
  - Microsoft.Data.Sqlite 8.0.0
  - Newtonsoft.Json 13.0.3

#### 2. 数据库层实现
- 创建 `DatabaseManager.cs` - SQLite 数据库管理器
- 设计并创建数据表：
  - Configs (配置表)
  - InstalledTools (已安装工具表)
  - ApiKeys (API密钥表)
  - LogEntries (日志表)
  - Plugins (插件表)

#### 3. 服务层实现
- `ConfigService.cs` - 配置管理服务
  - GetConfig/SetConfig/DeleteConfig
  - GetAllConfigs

- `ApiKeyService.cs` - API密钥管理服务
  - AES-256 加密存储
  - 支持 OpenAI/Anthropic/Google/Azure 等提供商
  - API连接测试功能
  - 密钥格式验证

- `ToolInstallManager.cs` - 工具安装管理器
  - 支持 Cursor/VS Code Copilot/Ollama/JetBrains AI/Codex CLI
  - 自动检测已安装工具
  - 安装/卸载功能
  - 进度回调

- `LogService.cs` - 日志服务
  - 多级别日志 (Debug/Info/Warning/Error)
  - 持久化存储
  - 日志清理功能

- `ThemeService.cs` - 主题服务
  - 浅色/深色/跟随系统三种模式
  - 自动检测系统主题

- `PluginService.cs` - 插件服务
  - 安装/卸载/启用/禁用插件
  - GetAllPlugins/GetPlugin

- `UpdateService.cs` - 更新检查服务
  - GitHub Release 检查
  - 自动检查（7天间隔）

#### 4. 界面层实现
- `MainForm.cs` / `MainForm.Designer.cs`
  - 工具管理标签页
    - 工具列表 (ListView)
    - 安装/卸载/刷新按钮
    - 批量安装/卸载支持
    - 全选复选框
    - 进度条显示
  - 配置管理标签页
    - 配置项表格 (DataGridView)
    - 保存/测试按钮
    - 主题选择
  - 日志标签页
    - 日志文本框
  - 插件管理标签页
    - 插件列表 (ListView)
    - 安装/卸载/启用/禁用/刷新按钮
    - 插件状态标签
  - 菜单栏（退出、关于、检查更新）
  - 状态栏

- `ApiKeyTestDialog.cs` - API密钥管理对话框
  - 提供商选择
  - 密钥输入/保存/删除
  - 连接测试

- `PluginInstallDialog.cs` - 插件安装对话框
  - 插件ID/名称/版本/路径输入
  - 浏览目录选择

#### 5. 模型定义
- ToolInfo、InstalledTool、InstallResult、InstallProgressEventArgs（定义在 ToolInstallManager.cs）
- PluginInfo（定义在 PluginService.cs）
- ConfigItem（定义在 ConfigService.cs）
- ApiKeyInfo、ApiProvider、ApiTestResult（定义在 ApiKeyService.cs）
- UpdateInfo、GitHubRelease（定义在 UpdateService.cs）

### 代码清理（本次完成）

#### 删除的未使用文件
- `Form1.cs` / `Form1.Designer.cs` — 项目模板残留，Program.cs 已改为启动 MainForm
- `Models/AIPlugin.cs` — 无任何引用
- `Models/ApiKeyConfig.cs` — 无任何引用（ApiKeyService 用自己的 ApiKeyInfo）
- `Models/AppConfig.cs` — 无任何引用（ConfigService 用自己的 ConfigItem）
- `Models/Models.cs` — ToolInfo/PluginInfo 未被引用（各 Service 有自己的定义）
- `AIMax.csproj.user` — 引用了已删除的 Form1.cs

#### 清理的冗余代码
- 移除 `MainForm.cs` 中 `using AIMax.Models`
- 移除 `ToolInstallManager.cs` 中 `using AIMax.Models`
- 移除 `UpdateService.cs` 中 `using AIMax.Models`
- 移除 `LogService.cs` 中 `using AIMax.Models`
- 移除 `ThemeService.cs` 中未使用的 `ColorExtensions` 类

### 待完成工作

#### 中期任务
1. 支持更多 AI 工具
2. 添加工具配置导入/导出
3. 实现工具使用统计
4. 添加快捷键支持

#### 长期任务
1. 跨平台支持 (macOS/Linux)
2. 云端配置同步
3. 插件市场
4. 社区集成

### 技术债务
- ToolInstallManager 中的安装逻辑需要根据实际安装程序参数调整
- ThemeService 的系统主题检测在某些 Windows 版本可能不准确
- API 连接测试需要更完善的错误处理

### 注意事项
- 数据库文件存储在 `%APPDATA%\AIMax\aimax.db`
- 加密密钥存储在 `%APPDATA%\AIMax\key.bin`
- 日志默认保留 30 天

---

## 后续开发指南

### 如何添加新的 AI 工具支持
1. 在 `ToolInstallManager.GetSupportedTools()` 中添加工具信息
2. 在 `DetectToolPath()` 中添加检测逻辑
3. 在 `GetDownloadUrl()` 中添加下载地址
4. 如需特殊安装逻辑，在 `InstallToolAsync()` 中添加分支

### 如何添加新的 API 提供商
1. 在 `ApiKeyService.GetSupportedProviders()` 中添加提供商信息
2. 在 `ValidateApiKeyFormat()` 中添加密钥格式验证
3. 在 `GetApiTestEndpoint()` 中添加测试端点

### 如何扩展主题
1. 在 `ThemeService` 中添加新的主题方法
2. 在 `MainForm` 的 `cmbTheme` 中添加选项

---

*此开发日志用于记录开发进度，便于 AI 持续开发功能。*