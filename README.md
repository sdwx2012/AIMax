# AIMax - AI 工具管理器

<div align="center">

![AIMax Logo](https://img.shields.io/badge/AIMax-v1.0.0-blue.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)
![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey.svg)
![License](https://img.shields.io/badge/License-MIT-green.svg)

**一站式 AI 工具安装、配置与管理助手**

[功能特性](#功能特性) • [安装使用](#安装使用) • [界面预览](#界面预览) • [开发指南](#开发指南)

</div>

---

## 项目简介

AIMax 是一款基于 .NET 8.0 WinForms 开发的 Windows 桌面应用，旨在为开发者和 AI 爱好者提供统一的 AI 工具管理入口。无论是安装 Cursor、Claude Code 等 AI 编程助手，还是管理 API 密钥、切换模型配置，AIMax 都能让这些操作变得简单直观。

### 为什么选择 AIMax？

- **统一管理**：告别分散的安装包和配置文件，一个应用管理所有 AI 工具
- **一键安装**：支持 winget 命令行安装，自动处理依赖和路径
- **安全存储**：API 密钥采用 AES-256 加密，本地安全存储
- **配置切换**：多套 Claude Code 配置一键切换，适配不同使用场景
- **中文友好**：原生中文界面，适合国内开发者使用

---

## 功能特性

### 1. AI 工具安装管理

支持主流 AI 开发工具的一键安装、卸载和版本检测：

| 工具 | 说明 | 安装方式 |
|------|------|----------|
| **Cursor** | AI 驱动的代码编辑器 | winget / 直接下载 |
| **Claude Code App** | Anthropic 官方 CLI 工具 | winget / 官网下载 |
| **Codex Code App** | OpenAI ChatGPT 桌面应用 | winget / 官网下载 |
| **VS Code Copilot** | GitHub Copilot 插件 | VS Code 扩展 |
| **Ollama** | 本地大模型运行环境 | 官方安装程序 |
| **Codex CLI** | OpenAI Codex 命令行工具 | npm 全局安装 |

**安装特性**：
- 自动检测已安装工具及版本
- 批量安装/卸载支持
- 安装进度实时显示
- 命令行优先，失败自动回退

### 2. API 密钥管理

安全存储和管理多个 AI 服务商的 API 密钥：

- **支持的服务商**：OpenAI、Anthropic (Claude)、Google AI (Gemini)、Azure OpenAI、Hugging Face、Replicate
- **安全加密**：AES-256 加密存储，密钥文件独立管理
- **格式验证**：自动验证密钥格式，避免配置错误
- **连接测试**：一键测试 API 连接状态

### 3. Claude Code 配置切换

为 Claude Code CLI 用户提供便捷的多配置管理：

- **多配置支持**：保存多套 Base URL、API Key、Auth Token 配置
- **一键切换**：切换后自动写入用户级环境变量
- **模型配置**：支持配置主模型和快速模型
- **加密存储**：敏感信息加密保存

### 4. 模型配置管理

统一管理各类 AI 模型的访问配置：

- **多提供商支持**：OpenAI、Anthropic 及兼容接口
- **自定义端点**：支持 `/v1/responses`、`/v1/chat/completions`、`/v1/messages` 等多种端点
- **参数配置**：上下文窗口、最大输出 Token、推理强度等
- **扩展参数**：支持自定义 JSON 参数注入
- **连接测试**：保存前可测试模型连通性

### 5. 配置与主题

- **全局配置**：可视化管理所有配置项
- **主题切换**：浅色 / 深色 / 跟随系统三种模式
- **配置导入导出**：（规划中）

### 6. 插件管理

- 插件安装 / 卸载
- 插件启用 / 禁用
- 插件版本管理

### 7. 日志系统

- 多级别日志记录（Debug / Info / Warning / Error）
- 日志持久化存储
- 自动清理过期日志（默认保留 30 天）

---

## 安装使用

### 系统要求

- Windows 10 1809+ 或 Windows 11
- .NET 8.0 Runtime（[下载地址](https://dotnet.microsoft.com/download/dotnet/8.0)）

### 快速开始

1. **下载最新版本**
   
   从 [Releases](../../releases) 页面下载最新的 `AIMax.zip`

2. **解压运行**
   
   解压后直接运行 `AIMax.exe`，无需安装

3. **首次使用**
   
   - 数据库和配置文件会自动创建在 `%APPDATA%\AIMax\` 目录
   - 建议先在「配置管理」中设置主题偏好
   - 在「AI工具管理」中安装需要的工具

### 从源码构建

```bash
# 克隆仓库
git clone https://github.com/your-username/AIMax.git
cd AIMax

# 还原依赖
dotnet restore

# 构建项目
dotnet build --configuration Release

# 运行
dotnet run --project AIMax/AIMax.csproj
```

---

## 界面预览

### 主界面

```
┌─────────────────────────────────────────────────────────────┐
│  文件  帮助                                                   │
├─────────────────────────────────────────────────────────────┤
│ [AI工具管理] [配置管理] [日志] [插件管理] [Claude Code切换] [模型管理] │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  ☐ 工具名称      状态      版本      安装路径                  │
│  ☐ Cursor       未安装    0.45.x                              │
│  ☐ Claude Code  已安装    1.0.x    C:\Users\...               │
│  ...                                                         │
│                                                              │
│  [安装] [卸载] [刷新]          [批量安装] [批量卸载]            │
│                                                              │
├─────────────────────────────────────────────────────────────┤
│  就绪                                                        │
└─────────────────────────────────────────────────────────────┘
```

### 模型编辑窗口

支持在独立弹窗中配置模型参数，包括：
- 提供商选择（OpenAI / Anthropic）
- 显示名称与模型标识
- API 密钥与接口地址
- 上下文窗口与输出限制
- 推理强度与端点选择
- 扩展 JSON 参数
- 连接测试

---

## 项目结构

```
AIMax/
├── AIMax/
│   ├── AIMax.csproj          # 项目配置
│   ├── Program.cs            # 程序入口
│   ├── Forms/                # 窗体文件
│   │   ├── MainForm.cs       # 主窗体
│   │   ├── MainForm.Designer.cs
│   │   ├── ApiKeyTestDialog.cs    # API 密钥管理弹窗
│   │   ├── ModelEditDialog.cs     # 模型编辑弹窗
│   │   └── PluginInstallDialog.cs # 插件安装弹窗
│   └── Services/             # 服务层
│       ├── DatabaseManager.cs     # SQLite 数据库管理
│       ├── ConfigService.cs       # 配置管理
│       ├── ApiKeyService.cs       # API 密钥管理
│       ├── ToolInstallManager.cs  # 工具安装管理
│       ├── ClaudeCodeSwitchService.cs  # Claude Code 配置切换
│       ├── ModelProfileService.cs      # 模型配置管理
│       ├── PluginService.cs       # 插件管理
│       ├── LogService.cs          # 日志服务
│       ├── ThemeService.cs        # 主题服务
│       └── UpdateService.cs       # 更新检查服务
├── CHANGELOG.md              # 开发日志
├── README.md                 # 项目说明
└── LICENSE                   # 开源协议
```

---

## 技术栈

- **框架**：.NET 8.0 Windows Desktop
- **UI**：Windows Forms
- **数据库**：SQLite (Microsoft.Data.Sqlite)
- **JSON 处理**：Newtonsoft.Json
- **加密**：AES-256 (系统 DPAPI 保护密钥)

---

## 数据存储

所有数据存储在用户目录下，确保数据安全：

| 文件 | 路径 | 说明 |
|------|------|------|
| 数据库 | `%APPDATA%\AIMax\aimax.db` | SQLite 数据库 |
| 加密密钥 | `%APPDATA%\AIMax\key.bin` | AES 密钥文件 |
| 日志 | 数据库内 | LogEntries 表 |

---

## 开发指南

### 添加新的 AI 工具支持

1. 在 `ToolInstallManager.GetSupportedTools()` 中添加工具定义
2. 在 `DetectToolPath()` 中添加安装检测逻辑
3. 在 `InstallToolAsync()` 中添加安装逻辑（如需要）

### 添加新的 API 提供商

1. 在 `ApiKeyService.GetSupportedProviders()` 中添加提供商信息
2. 在 `ValidateApiKeyFormat()` 中添加密钥格式验证
3. 在 `GetApiTestEndpoint()` 中添加测试端点

### 代码规范

- 使用 nullable 引用类型
- 遵循 C# 编码约定
- 服务层保持无状态
- UI 逻辑与业务逻辑分离

---

## 路线图

- [ ] 支持更多 AI 工具（Windsurf、Trae 等）
- [ ] 配置导入/导出功能
- [ ] 工具使用统计
- [ ] 快捷键支持
- [ ] 跨平台支持（macOS / Linux）
- [ ] 云端配置同步
- [ ] 插件市场

---

## 贡献指南

欢迎提交 Issue 和 Pull Request！

1. Fork 本仓库
2. 创建功能分支 (`git checkout -b feature/amazing-feature`)
3. 提交更改 (`git commit -m 'Add amazing feature'`)
4. 推送到分支 (`git push origin feature/amazing-feature`)
5. 创建 Pull Request

---

## 开源协议

本项目采用 [MIT License](LICENSE) 开源协议。

---

## 交流反馈

如有问题或建议，欢迎通过以下方式联系：

- **Issues**：[GitHub Issues](../../issues)
- **QQ 群**：AI小白装机（群号：512353793）

---

<div align="center">

**如果这个项目对你有帮助，请给一个 ⭐ Star 支持一下！**

Made with ❤️ by AIMax Team

</div>