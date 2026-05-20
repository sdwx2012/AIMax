# AIMax 开发日志

## 2026-03-14 开发记录

### 已完成工作

#### 1. 桌面应用安装流程优化
- Cursor、Claude Code App、Codex Code App 等桌面应用优先使用命令行安装。
- Cursor 安装顺序调整为：winget 安装失败后尝试直接下载，下载失败后打开官网。
- Claude Code App、Codex Code App 在命令行安装失败后回退到官网页面。
- `InstallWithWingetAsync` 只返回命令行安装结果，回退策略由调用方统一决定。

#### 2. Claude Code 配置切换
- 新增 Claude Code 配置切换能力，可在程序内维护多套 Base URL、API Key、Auth Token 与模型配置。
- 切换配置时同步写入用户级环境变量与当前进程环境变量。
- API Key 与 Auth Token 复用现有加密能力保存。
- 主界面新增“Claude Code切换”标签页，支持保存配置与一键切换。

#### 3. 关于窗口优化
- “关于 AIMax”由简单提示改为独立窗口。
- 关于窗口支持展示 QQ 群二维码图片，图片路径为 `Assets\qq-group.png`。
- 增加更温和的 QQ 群交流提示：欢迎用户交流使用心得、反馈建议，并共同完善 AIMax。
- 项目已配置 `Assets` 目录内容复制到输出目录，便于后续替换或更新群二维码图片。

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