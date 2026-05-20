using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AIMax.Services;

namespace AIMax.Forms
{
    public partial class MainForm : Form
    {
        private readonly DatabaseManager _dbManager;
        private readonly ConfigService _configService;
        private readonly ApiKeyService _apiKeyService;
        private readonly ToolInstallManager _toolInstallManager;
        private readonly LogService _logService;
        private readonly ThemeService _themeService;
        private readonly PluginService _pluginService;
        private readonly UpdateService _updateService;
        private readonly ClaudeCodeSwitchService _claudeCodeSwitchService;
        private readonly ModelProfileService _modelProfileService;

        private List<InstalledTool> _installedTools = new();
        private List<ToolInfo> _supportedTools = new();
        private ListView? _listViewModelProfiles;
        private Label? _lblModelProfilesStatus;
        private DataGridView? _dgvClaudeProfiles;
        private ComboBox? _cmbClaudeProfiles;
        private Label? _lblClaudeSwitchStatus;

        public MainForm()
        {
            var dbPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "AIMax", "aimax.db");

            _dbManager = new DatabaseManager(dbPath);
            _logService = new LogService(_dbManager);
            _configService = new ConfigService(_dbManager);
            _apiKeyService = new ApiKeyService(_dbManager, _logService);
            _toolInstallManager = new ToolInstallManager(_dbManager, _logService);
            _themeService = new ThemeService(_configService);
            _pluginService = new PluginService(_dbManager, _logService);
            _updateService = new UpdateService(_logService, _configService);
            _claudeCodeSwitchService = new ClaudeCodeSwitchService(_configService, _logService, _apiKeyService);
            _modelProfileService = new ModelProfileService(_configService, _apiKeyService, _logService);

            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // 绑定事件
            _toolInstallManager.InstallProgressChanged += OnInstallProgressChanged;
            btnInstall.Click += BtnInstall_Click;
            btnUninstall.Click += BtnUninstall_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnSaveConfig.Click += BtnSaveConfig_Click;
            btnTestConnection.Click += BtnTestConnection_Click;
            cmbTheme.SelectedIndexChanged += CmbTheme_SelectedIndexChanged;
            menuExit.Click += MenuExit_Click;
            menuAbout.Click += MenuAbout_Click;
            menuCheckUpdate.Click += MenuCheckUpdate_Click;
            btnBatchInstall.Click += BtnBatchInstall_Click;
            btnBatchUninstall.Click += BtnBatchUninstall_Click;
            chkSelectAll.CheckedChanged += chkSelectAll_CheckedChanged;

            // 插件管理事件绑定
            btnPluginInstall.Click += BtnPluginInstall_Click;
            btnPluginUninstall.Click += BtnPluginUninstall_Click;
            btnPluginEnable.Click += BtnPluginEnable_Click;
            btnPluginDisable.Click += BtnPluginDisable_Click;
            btnPluginRefresh.Click += BtnPluginRefresh_Click;

            InitializeClaudeCodeSwitchPage();
            InitializeModelManagementPage();

            // 加载数据
            LoadTools();
            LoadConfigs();
            LoadPlugins();
            LoadClaudeCodeProfiles();
            LoadModelProfiles();
            LoadThemeSetting();

            // 应用主题
            var theme = _configService.GetConfig("Theme", "跟随系统");
            _themeService.ApplyTheme(this, theme);

            _logService.Info("AIMax 启动完成", "MainForm");
            UpdateStatus("就绪");

            // 启动后自动检查更新（后台，不阻塞UI）
            _ = AutoCheckUpdatesAsync();
        }

        #region 工具管理

        private void LoadTools()
        {
            listViewTools.Items.Clear();
            _supportedTools = _toolInstallManager.GetSupportedTools();
            _installedTools = _toolInstallManager.DetectInstalledTools();

            foreach (var tool in _supportedTools)
            {
                var installed = _installedTools.FirstOrDefault(t => t.ToolId == tool.Id);
                var item = new ListViewItem(tool.Name);
                item.SubItems.Add(installed != null ? "已安装" : "未安装");
                item.SubItems.Add(installed?.Version ?? tool.Version);
                item.SubItems.Add(installed?.InstallPath ?? "");
                item.Tag = tool;
                item.BackColor = installed != null
                    ? Color.FromArgb(230, 255, 230)
                    : Color.FromArgb(255, 245, 230);

                listViewTools.Items.Add(item);
            }
        }

        private ListViewItem? GetSelectedOrCheckedToolItem()
        {
            if (listViewTools.SelectedItems.Count > 0)
            {
                return listViewTools.SelectedItems[0];
            }

            return listViewTools.CheckedItems.Count > 0 ? listViewTools.CheckedItems[0] : null;
        }

        private async void BtnInstall_Click(object? sender, EventArgs e)
        {
            var item = GetSelectedOrCheckedToolItem();
            if (item == null)
            {
                MessageBox.Show("请先选择或勾选要安装的工具", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var tool = item.Tag as ToolInfo;
            if (tool == null) return;

            var installed = _installedTools.FirstOrDefault(t => t.ToolId == tool.Id);
            if (installed != null)
            {
                MessageBox.Show($"{tool.Name} 已经安装", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnInstall.Enabled = false;
            btnUninstall.Enabled = false;
            progressBarInstall.Visible = true;

            try
            {
                var result = await _toolInstallManager.InstallToolAsync(tool.Id);
                if (result.Success)
                {
                    MessageBox.Show($"{tool.Name} 安装成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"安装失败: {result.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"安装异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error($"安装异常: {tool.Name}", "MainForm", ex);
            }
            finally
            {
                btnInstall.Enabled = true;
                btnUninstall.Enabled = true;
                progressBarInstall.Visible = false;
                LoadTools();
            }
        }

        private async void BtnUninstall_Click(object? sender, EventArgs e)
        {
            var item = GetSelectedOrCheckedToolItem();
            if (item == null)
            {
                MessageBox.Show("请先选择或勾选要卸载的工具", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var tool = item.Tag as ToolInfo;
            if (tool == null) return;

            var installed = _installedTools.FirstOrDefault(t => t.ToolId == tool.Id);
            if (installed == null)
            {
                MessageBox.Show($"{tool.Name} 未安装", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"确定要卸载 {tool.Name} 吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            btnInstall.Enabled = false;
            btnUninstall.Enabled = false;

            try
            {
                var result = await _toolInstallManager.UninstallToolAsync(tool.Id);
                if (result.Success)
                {
                    MessageBox.Show($"{tool.Name} 卸载成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"卸载失败: {result.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"卸载异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error($"卸载异常: {tool.Name}", "MainForm", ex);
            }
            finally
            {
                btnInstall.Enabled = true;
                btnUninstall.Enabled = true;
                LoadTools();
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadTools();
            UpdateStatus("工具列表已刷新");
        }

        private void OnInstallProgressChanged(object? sender, InstallProgressEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnInstallProgressChanged(sender, e)));
                return;
            }

            progressBarInstall.Value = Math.Min(e.Progress, 100);
            lblStatus.Text = e.Status;
        }

        #endregion

        #region 配置管理

        private void LoadConfigs()
        {
            dgvConfigs.Rows.Clear();
            var configs = _configService.GetAllConfigs();
            foreach (var config in configs.Values)
            {
                dgvConfigs.Rows.Add(config.Key, config.Value, config.Description);
            }
        }

        private void BtnSaveConfig_Click(object? sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvConfigs.Rows)
                {
                    if (row.IsNewRow) continue;
                    var key = row.Cells[0].Value?.ToString();
                    var value = row.Cells[1].Value?.ToString();
                    var desc = row.Cells[2].Value?.ToString();
                    if (!string.IsNullOrEmpty(key))
                    {
                        _configService.SetConfig(key, value ?? "", desc ?? "");
                    }
                }
                MessageBox.Show("配置已保存", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _logService.Info("配置已保存", "MainForm");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error("保存配置失败", "MainForm", ex);
            }
        }

        private void BtnTestConnection_Click(object? sender, EventArgs e)
        {
            var providers = _apiKeyService.GetSupportedProviders();
            using var dialog = new ApiKeyTestDialog(providers, _apiKeyService);
            dialog.ShowDialog(this);
        }

        #endregion

        #region 主题

        private void LoadThemeSetting()
        {
            var theme = _configService.GetConfig("Theme", "跟随系统");
            var index = cmbTheme.Items.IndexOf(theme);
            if (index >= 0)
                cmbTheme.SelectedIndex = index;
            else
                cmbTheme.SelectedIndex = 2; // 默认跟随系统
        }

        private void CmbTheme_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var theme = cmbTheme.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(theme)) return;

            _configService.SetConfig("Theme", theme, "界面主题");
            _themeService.ApplyTheme(this, theme);
            _logService.Info($"主题已切换为: {theme}", "MainForm");
        }

        #endregion

        #region 批量操作

        private void chkSelectAll_CheckedChanged(object? sender, EventArgs e)
        {
            bool isChecked = chkSelectAll.Checked;
            foreach (ListViewItem item in listViewTools.Items)
            {
                item.Checked = isChecked;
            }
        }

        private async void BtnBatchInstall_Click(object? sender, EventArgs e)
        {
            var checkedItems = listViewTools.Items.Cast<ListViewItem>()
                .Where(item => item.Checked)
                .ToList();

            if (checkedItems.Count == 0)
            {
                MessageBox.Show("请先选择要安装的工具", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnInstall.Enabled = false;
            btnUninstall.Enabled = false;
            btnBatchInstall.Enabled = false;
            btnBatchUninstall.Enabled = false;
            chkSelectAll.Enabled = false;
            progressBarInstall.Visible = true;

            int total = checkedItems.Count;
            int successCount = 0;

            try
            {
                foreach (var item in checkedItems)
                {
                    var tool = item.Tag as ToolInfo;
                    if (tool == null) continue;

                    var installed = _installedTools.FirstOrDefault(t => t.ToolId == tool.Id);
                    if (installed != null)
                    {
                        _logService.Info($"工具已安装，跳过: {tool.Name}", "MainForm");
                        successCount++;
                        continue;
                    }

                    try
                    {
                        var result = await _toolInstallManager.InstallToolAsync(tool.Id);
                        if (result.Success)
                        {
                            successCount++;
                            _logService.Info($"批量安装成功: {tool.Name}", "MainForm");
                        }
                        else
                        {
                            _logService.Error($"批量安装失败: {tool.Name} - {result.Message}", "MainForm");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logService.Error($"批量安装异常: {tool.Name} - {ex.Message}", "MainForm");
                    }
                }

                MessageBox.Show($"批量安装完成：成功 {successCount}/{total} 个", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTools();
            }
            finally
            {
                btnInstall.Enabled = true;
                btnUninstall.Enabled = true;
                btnBatchInstall.Enabled = true;
                btnBatchUninstall.Enabled = true;
                chkSelectAll.Enabled = true;
                progressBarInstall.Visible = false;
            }
        }

        private async void BtnBatchUninstall_Click(object? sender, EventArgs e)
        {
            var checkedItems = listViewTools.Items.Cast<ListViewItem>()
                .Where(item => item.Checked)
                .ToList();

            if (checkedItems.Count == 0)
            {
                MessageBox.Show("请先选择要卸载的工具", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"确定要批量卸载 {checkedItems.Count} 个工具吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            btnInstall.Enabled = false;
            btnUninstall.Enabled = false;
            btnBatchInstall.Enabled = false;
            btnBatchUninstall.Enabled = false;
            chkSelectAll.Enabled = false;

            int total = checkedItems.Count;
            int successCount = 0;

            try
            {
                foreach (var item in checkedItems)
                {
                    var tool = item.Tag as ToolInfo;
                    if (tool == null) continue;

                    var installed = _installedTools.FirstOrDefault(t => t.ToolId == tool.Id);
                    if (installed == null)
                    {
                        _logService.Info($"工具未安装，跳过: {tool.Name}", "MainForm");
                        continue;
                    }

                    try
                    {
                        var result = await _toolInstallManager.UninstallToolAsync(tool.Id);
                        if (result.Success)
                        {
                            successCount++;
                            _logService.Info($"批量卸载成功: {tool.Name}", "MainForm");
                        }
                        else
                        {
                            _logService.Error($"批量卸载失败: {tool.Name} - {result.Message}", "MainForm");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logService.Error($"批量卸载异常: {tool.Name} - {ex.Message}", "MainForm");
                    }
                }

                MessageBox.Show($"批量卸载完成：成功 {successCount}/{total} 个", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTools();
            }
            finally
            {
                btnInstall.Enabled = true;
                btnUninstall.Enabled = true;
                btnBatchInstall.Enabled = true;
                btnBatchUninstall.Enabled = true;
                chkSelectAll.Enabled = true;
            }
        }

        #endregion

        #region 插件管理

        private void LoadPlugins()
        {
            listViewPlugins.Items.Clear();
            var plugins = _pluginService.GetAllPlugins();

            foreach (var plugin in plugins)
            {
                var item = new ListViewItem(plugin.Name);
                item.SubItems.Add(plugin.Version);
                item.SubItems.Add(plugin.Enabled ? "已启用" : "已禁用");
                item.SubItems.Add(plugin.InstallPath);
                item.SubItems.Add(plugin.InstalledDate.ToString("yyyy-MM-dd HH:mm"));
                item.Tag = plugin;
                item.BackColor = plugin.Enabled
                    ? Color.FromArgb(230, 255, 230)
                    : Color.FromArgb(255, 245, 230);
                listViewPlugins.Items.Add(item);
            }

            lblPluginStatus.Text = $"共 {plugins.Count} 个插件";
        }

        private void BtnPluginInstall_Click(object? sender, EventArgs e)
        {
            using var dialog = new PluginInstallDialog(_pluginService, _logService);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadPlugins();
                UpdateStatus("插件已安装");
            }
        }

        private void BtnPluginUninstall_Click(object? sender, EventArgs e)
        {
            if (listViewPlugins.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要卸载的插件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var plugin = listViewPlugins.SelectedItems[0].Tag as Services.PluginInfo;
            if (plugin == null) return;

            var confirm = MessageBox.Show($"确定要卸载插件 {plugin.Name} 吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _pluginService.UninstallPlugin(plugin.Id);
                MessageBox.Show($"{plugin.Name} 已卸载", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPlugins();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"卸载失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error($"插件卸载失败: {plugin.Name}", "MainForm", ex);
            }
        }

        private void BtnPluginEnable_Click(object? sender, EventArgs e)
        {
            if (listViewPlugins.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要启用的插件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var plugin = listViewPlugins.SelectedItems[0].Tag as Services.PluginInfo;
            if (plugin == null) return;

            if (plugin.Enabled)
            {
                MessageBox.Show($"{plugin.Name} 已经是启用状态", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _pluginService.SetPluginEnabled(plugin.Id, true);
                _logService.Info($"插件已启用: {plugin.Name}", "MainForm");
                LoadPlugins();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启用失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error($"插件启用失败: {plugin.Name}", "MainForm", ex);
            }
        }

        private void BtnPluginDisable_Click(object? sender, EventArgs e)
        {
            if (listViewPlugins.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要禁用的插件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var plugin = listViewPlugins.SelectedItems[0].Tag as Services.PluginInfo;
            if (plugin == null) return;

            if (!plugin.Enabled)
            {
                MessageBox.Show($"{plugin.Name} 已经是禁用状态", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _pluginService.SetPluginEnabled(plugin.Id, false);
                _logService.Info($"插件已禁用: {plugin.Name}", "MainForm");
                LoadPlugins();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"禁用失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error($"插件禁用失败: {plugin.Name}", "MainForm", ex);
            }
        }

        private void BtnPluginRefresh_Click(object? sender, EventArgs e)
        {
            LoadPlugins();
            UpdateStatus("插件列表已刷新");
        }

        #endregion

        #region 日志

        public void AppendLog(string level, string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AppendLog(level, message)));
                return;
            }

            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var prefix = level switch
            {
                "Error" => "[ERR]",
                "Warning" => "[WRN]",
                "Debug" => "[DBG]",
                _ => "[INF]"
            };

            txtLog.AppendText($"[{timestamp}] {prefix} {message}{Environment.NewLine}");
        }

        #endregion

        #region 菜单

        private void MenuExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void MenuAbout_Click(object? sender, EventArgs e)
        {
            ShowAboutDialog();
        }

        private void ShowAboutDialog()
        {
            using var aboutForm = new Form
            {
                Text = "关于 AIMax",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                ClientSize = new Size(420, 560),
                Font = Font
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(24, 20, 24, 18)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 270));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var title = new Label
            {
                Text = "AIMax",
                Dock = DockStyle.Top,
                Font = new Font(Font.FontFamily, 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 36
            };

            var description = new Label
            {
                Text = "AI 工具安装、配置与管理助手",
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 28
            };

            var version = new Label
            {
                Text = "版本 1.0.0",
                Dock = DockStyle.Top,
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 26
            };

            var picturePanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 8, 0, 8)
            };

            var groupImagePath = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "qq-group.png");
            if (System.IO.File.Exists(groupImagePath))
            {
                var groupImage = Image.FromFile(groupImagePath);
                var pictureBox = new PictureBox
                {
                    Image = groupImage,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Fill
                };
                picturePanel.Controls.Add(pictureBox);
                aboutForm.FormClosed += (_, _) => groupImage.Dispose();
            }
            else
            {
                var imageHint = new Label
                {
                    Text = "QQ群二维码图片待加入\n请将图片保存为 Assets\\qq-group.png",
                    Dock = DockStyle.Fill,
                    BorderStyle = BorderStyle.FixedSingle,
                    ForeColor = Color.DimGray,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                picturePanel.Controls.Add(imageHint);
            }

            var invite = new Label
            {
                Text = "若愿与同好交流使用心得、反馈建议，欢迎加入 QQ 群「AI小白装机」，与我们一同完善 AIMax。\n\n群号：512353793",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter,
                AutoSize = false
            };

            var closeButton = new Button
            {
                Text = "确定",
                DialogResult = DialogResult.OK,
                Anchor = AnchorStyles.None,
                Size = new Size(88, 30)
            };

            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(description, 0, 1);
            layout.Controls.Add(version, 0, 2);
            layout.Controls.Add(picturePanel, 0, 3);
            layout.Controls.Add(invite, 0, 4);
            layout.Controls.Add(closeButton, 0, 5);

            aboutForm.Controls.Add(layout);
            aboutForm.AcceptButton = closeButton;
            aboutForm.CancelButton = closeButton;
            aboutForm.ShowDialog(this);
        }

        private async void MenuCheckUpdate_Click(object? sender, EventArgs e)
        {
            menuCheckUpdate.Enabled = false;
            try
            {
                var updateInfo = await _updateService.CheckForUpdatesAsync();
                if (updateInfo != null)
                {
                    var result = MessageBox.Show(
                        $"发现新版本 {updateInfo.Version}\n\n{updateInfo.ReleaseNotes}\n\n是否下载更新？",
                        "发现新版本",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = updateInfo.DownloadUrl,
                            UseShellExecute = true
                        });
                    }
                }
                else
                {
                    MessageBox.Show("已是最新版本", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"检查更新失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error("检查更新失败", "MainForm", ex);
            }
            finally
            {
                menuCheckUpdate.Enabled = true;
            }
        }

        private async Task AutoCheckUpdatesAsync()
        {
            try
            {
                await _updateService.CheckUpdatesAutomaticallyAsync();
            }
            catch (Exception ex)
            {
                _logService.Error($"自动检查更新失败: {ex.Message}", "MainForm");
            }
        }

        #endregion

        #region Claude Code切换

        private void InitializeClaudeCodeSwitchPage()
        {
            var tabPageClaudeSwitch = new TabPage
            {
                Name = "tabPageClaudeSwitch",
                Text = "Claude Code切换",
                UseVisualStyleBackColor = true
            };

            var lblHint = new Label
            {
                Location = new Point(12, 12),
                Size = new Size(868, 36),
                Text = "管理多套 Claude Code 配置。切换后会写入用户级环境变量，新打开的终端和 Claude Code 进程会使用当前配置。"
            };

            _dgvClaudeProfiles = new DataGridView
            {
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                Location = new Point(12, 54),
                Name = "dgvClaudeProfiles",
                Size = new Size(868, 350),
                TabIndex = 0
            };

            _dgvClaudeProfiles.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "配置名", Name = "colClaudeName", Width = 120 },
                new DataGridViewTextBoxColumn { HeaderText = "Base URL", Name = "colClaudeBaseUrl", Width = 180 },
                new DataGridViewTextBoxColumn { HeaderText = "API Key", Name = "colClaudeApiKey", Width = 160 },
                new DataGridViewTextBoxColumn { HeaderText = "Auth Token", Name = "colClaudeAuthToken", Width = 160 },
                new DataGridViewTextBoxColumn { HeaderText = "主模型", Name = "colClaudeModel", Width = 120 },
                new DataGridViewTextBoxColumn { HeaderText = "快速模型", Name = "colClaudeSmallFastModel", Width = 120 },
                new DataGridViewTextBoxColumn { HeaderText = "说明", Name = "colClaudeDescription", Width = 180 }
            });

            var btnSaveClaudeProfiles = new Button
            {
                Location = new Point(12, 424),
                Name = "btnSaveClaudeProfiles",
                Size = new Size(100, 26),
                Text = "保存配置",
                UseVisualStyleBackColor = true
            };
            btnSaveClaudeProfiles.Click += BtnSaveClaudeProfiles_Click;

            var lblActive = new Label
            {
                Location = new Point(132, 429),
                Size = new Size(70, 20),
                Text = "当前配置:"
            };

            _cmbClaudeProfiles = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(204, 426),
                Name = "cmbClaudeProfiles",
                Size = new Size(220, 23),
                TabIndex = 1
            };

            var btnApplyClaudeProfile = new Button
            {
                Location = new Point(436, 424),
                Name = "btnApplyClaudeProfile",
                Size = new Size(100, 26),
                Text = "切换配置",
                UseVisualStyleBackColor = true
            };
            btnApplyClaudeProfile.Click += BtnApplyClaudeProfile_Click;

            _lblClaudeSwitchStatus = new Label
            {
                Location = new Point(12, 462),
                Name = "lblClaudeSwitchStatus",
                Size = new Size(868, 24),
                Text = "就绪"
            };

            tabPageClaudeSwitch.Controls.Add(lblHint);
            tabPageClaudeSwitch.Controls.Add(_dgvClaudeProfiles);
            tabPageClaudeSwitch.Controls.Add(btnSaveClaudeProfiles);
            tabPageClaudeSwitch.Controls.Add(lblActive);
            tabPageClaudeSwitch.Controls.Add(_cmbClaudeProfiles);
            tabPageClaudeSwitch.Controls.Add(btnApplyClaudeProfile);
            tabPageClaudeSwitch.Controls.Add(_lblClaudeSwitchStatus);
            tabControl.Controls.Add(tabPageClaudeSwitch);
        }

        private void LoadClaudeCodeProfiles()
        {
            if (_dgvClaudeProfiles == null || _cmbClaudeProfiles == null || _lblClaudeSwitchStatus == null)
            {
                return;
            }

            _dgvClaudeProfiles.Rows.Clear();
            var profiles = _claudeCodeSwitchService.GetProfiles();
            foreach (var profile in profiles)
            {
                _dgvClaudeProfiles.Rows.Add(
                    profile.Name,
                    profile.BaseUrl,
                    profile.ApiKey,
                    profile.AuthToken,
                    profile.Model,
                    profile.SmallFastModel,
                    profile.Description);
            }

            var activeProfile = _claudeCodeSwitchService.GetActiveProfileName();
            _cmbClaudeProfiles.Items.Clear();
            foreach (var profile in profiles)
            {
                _cmbClaudeProfiles.Items.Add(profile.Name);
            }

            if (!string.IsNullOrWhiteSpace(activeProfile) && _cmbClaudeProfiles.Items.Contains(activeProfile))
            {
                _cmbClaudeProfiles.SelectedItem = activeProfile;
                _lblClaudeSwitchStatus.Text = $"当前配置: {activeProfile}";
            }
            else if (_cmbClaudeProfiles.Items.Count > 0)
            {
                _cmbClaudeProfiles.SelectedIndex = 0;
                _lblClaudeSwitchStatus.Text = "请选择要切换的配置";
            }
            else
            {
                _lblClaudeSwitchStatus.Text = "请先新增 Claude Code 配置";
            }
        }

        private List<ClaudeCodeProfile> ReadClaudeCodeProfilesFromGrid()
        {
            var profiles = new List<ClaudeCodeProfile>();
            if (_dgvClaudeProfiles == null)
            {
                return profiles;
            }

            foreach (DataGridViewRow row in _dgvClaudeProfiles.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                var name = row.Cells[0].Value?.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                profiles.Add(new ClaudeCodeProfile
                {
                    Name = name,
                    BaseUrl = row.Cells[1].Value?.ToString() ?? string.Empty,
                    ApiKey = row.Cells[2].Value?.ToString() ?? string.Empty,
                    AuthToken = row.Cells[3].Value?.ToString() ?? string.Empty,
                    Model = row.Cells[4].Value?.ToString() ?? string.Empty,
                    SmallFastModel = row.Cells[5].Value?.ToString() ?? string.Empty,
                    Description = row.Cells[6].Value?.ToString() ?? string.Empty
                });
            }

            return profiles;
        }

        private void BtnSaveClaudeProfiles_Click(object? sender, EventArgs e)
        {
            try
            {
                var profiles = ReadClaudeCodeProfilesFromGrid();
                _claudeCodeSwitchService.SaveProfiles(profiles);
                LoadClaudeCodeProfiles();
                _lblClaudeSwitchStatus!.Text = "Claude Code 配置已保存";
                UpdateStatus("Claude Code 配置已保存");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存 Claude Code 配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error("保存 Claude Code 配置失败", "MainForm", ex);
            }
        }

        private void BtnApplyClaudeProfile_Click(object? sender, EventArgs e)
        {
            if (_cmbClaudeProfiles == null || _lblClaudeSwitchStatus == null)
            {
                return;
            }

            try
            {
                var profiles = ReadClaudeCodeProfilesFromGrid();
                _claudeCodeSwitchService.SaveProfiles(profiles);

                var profileName = _cmbClaudeProfiles.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(profileName))
                {
                    MessageBox.Show("请先选择要切换的 Claude Code 配置", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = _claudeCodeSwitchService.ApplyProfile(profileName);
                if (result.Success)
                {
                    LoadClaudeCodeProfiles();
                    _lblClaudeSwitchStatus.Text = result.Message;
                    MessageBox.Show(result.Message, "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateStatus($"Claude Code 已切换到: {profileName}");
                }
                else
                {
                    MessageBox.Show($"切换失败: {result.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"切换 Claude Code 配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error("切换 Claude Code 配置失败", "MainForm", ex);
            }
        }

        #endregion

        #region 模型管理

        private void InitializeModelManagementPage()
        {
            var tabPageModelManagement = new TabPage
            {
                Name = "tabPageModelManagement",
                Text = "模型管理",
                UseVisualStyleBackColor = true
            };

            var lblHint = new Label
            {
                Location = new Point(12, 12),
                Size = new Size(868, 36),
                Text = "模型配置统一放在独立窗口中维护。新增、编辑和测试都会打开编辑弹窗，避免在主界面直接堆叠表单。"
            };

            _listViewModelProfiles = new ListView
            {
                Location = new Point(12, 54),
                Name = "listViewModelProfiles",
                Size = new Size(868, 350),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                HideSelection = false,
                MultiSelect = false
            };

            _listViewModelProfiles.Columns.AddRange(new ColumnHeader[]
            {
                new ColumnHeader { Text = "显示名称", Width = 150 },
                new ColumnHeader { Text = "提供商", Width = 90 },
                new ColumnHeader { Text = "模型标识", Width = 150 },
                new ColumnHeader { Text = "接口地址", Width = 220 },
                new ColumnHeader { Text = "推理强度", Width = 100 },
                new ColumnHeader { Text = "最近测试", Width = 120 },
                new ColumnHeader { Text = "更新时间", Width = 120 }
            });
            _listViewModelProfiles.DoubleClick += BtnEditModel_Click;

            var btnAddModel = new Button
            {
                Location = new Point(12, 424),
                Name = "btnAddModel",
                Size = new Size(88, 26),
                Text = "新增",
                UseVisualStyleBackColor = true
            };
            btnAddModel.Click += BtnAddModel_Click;

            var btnEditModel = new Button
            {
                Location = new Point(106, 424),
                Name = "btnEditModel",
                Size = new Size(88, 26),
                Text = "编辑",
                UseVisualStyleBackColor = true
            };
            btnEditModel.Click += BtnEditModel_Click;

            var btnDeleteModel = new Button
            {
                Location = new Point(200, 424),
                Name = "btnDeleteModel",
                Size = new Size(88, 26),
                Text = "删除",
                UseVisualStyleBackColor = true
            };
            btnDeleteModel.Click += BtnDeleteModel_Click;

            var btnTestModel = new Button
            {
                Location = new Point(294, 424),
                Name = "btnTestModel",
                Size = new Size(88, 26),
                Text = "测试",
                UseVisualStyleBackColor = true
            };
            btnTestModel.Click += BtnTestModel_Click;

            var btnRefreshModel = new Button
            {
                Location = new Point(388, 424),
                Name = "btnRefreshModel",
                Size = new Size(88, 26),
                Text = "刷新",
                UseVisualStyleBackColor = true
            };
            btnRefreshModel.Click += (_, _) =>
            {
                LoadModelProfiles();
                UpdateStatus("模型列表已刷新");
            };

            _lblModelProfilesStatus = new Label
            {
                Location = new Point(12, 462),
                Name = "lblModelProfilesStatus",
                Size = new Size(868, 24),
                Text = "就绪"
            };

            tabPageModelManagement.Controls.Add(lblHint);
            tabPageModelManagement.Controls.Add(_listViewModelProfiles);
            tabPageModelManagement.Controls.Add(btnAddModel);
            tabPageModelManagement.Controls.Add(btnEditModel);
            tabPageModelManagement.Controls.Add(btnDeleteModel);
            tabPageModelManagement.Controls.Add(btnTestModel);
            tabPageModelManagement.Controls.Add(btnRefreshModel);
            tabPageModelManagement.Controls.Add(_lblModelProfilesStatus);
            tabControl.Controls.Add(tabPageModelManagement);
        }

        private void LoadModelProfiles()
        {
            if (_listViewModelProfiles == null || _lblModelProfilesStatus == null)
            {
                return;
            }

            _listViewModelProfiles.Items.Clear();
            var profiles = _modelProfileService.GetProfiles()
                .OrderBy(p => p.DisplayName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var profile in profiles)
            {
                var item = new ListViewItem(profile.DisplayName);
                item.SubItems.Add(string.IsNullOrWhiteSpace(profile.Provider) ? "openai" : profile.Provider);
                item.SubItems.Add(profile.ModelId);
                item.SubItems.Add(profile.BaseUrl);
                item.SubItems.Add(string.IsNullOrWhiteSpace(profile.ReasoningEffort) ? "高" : profile.ReasoningEffort);
                item.SubItems.Add(string.IsNullOrWhiteSpace(profile.LastTestResult) ? "尚未测试" : profile.LastTestResult);
                item.SubItems.Add(profile.UpdatedAt == default
                    ? string.Empty
                    : profile.UpdatedAt.ToString("yyyy-MM-dd HH:mm"));
                item.Tag = profile;
                item.BackColor = profile.LastTestResult.Contains("通过", StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(230, 255, 230)
                    : profile.LastTestResult.Contains("失败", StringComparison.OrdinalIgnoreCase)
                        ? Color.FromArgb(255, 240, 230)
                        : Color.White;
                _listViewModelProfiles.Items.Add(item);
            }

            _lblModelProfilesStatus.Text = $"共 {profiles.Count} 个模型配置";
        }

        private ModelProfile? GetSelectedModelProfile()
        {
            if (_listViewModelProfiles == null || _listViewModelProfiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择一个模型配置", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            return _listViewModelProfiles.SelectedItems[0].Tag as ModelProfile;
        }

        private void BtnAddModel_Click(object? sender, EventArgs e)
        {
            using var dialog = new ModelEditDialog(_modelProfileService);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadModelProfiles();
                UpdateStatus($"模型已保存: {dialog.Profile.DisplayName}");
            }
        }

        private void BtnEditModel_Click(object? sender, EventArgs e)
        {
            var profile = GetSelectedModelProfile();
            if (profile == null)
            {
                return;
            }

            using var dialog = new ModelEditDialog(_modelProfileService, profile);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadModelProfiles();
                UpdateStatus($"模型已更新: {dialog.Profile.DisplayName}");
            }
        }

        private void BtnDeleteModel_Click(object? sender, EventArgs e)
        {
            var profile = GetSelectedModelProfile();
            if (profile == null)
            {
                return;
            }

            var confirm = MessageBox.Show($"确定要删除模型配置「{profile.DisplayName}」吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _modelProfileService.DeleteProfile(profile.DisplayName);
                LoadModelProfiles();
                UpdateStatus($"模型已删除: {profile.DisplayName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除模型配置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error($"删除模型配置失败: {profile.DisplayName}", "MainForm", ex);
            }
        }

        private void BtnTestModel_Click(object? sender, EventArgs e)
        {
            var profile = GetSelectedModelProfile();
            if (profile == null)
            {
                return;
            }

            using var dialog = new ModelEditDialog(_modelProfileService, profile);
            dialog.ShowDialog(this);
            LoadModelProfiles();
            UpdateStatus($"模型测试完成: {profile.DisplayName}");
        }

        #endregion

        private void UpdateStatus(string message)
        {
            toolStripStatusLabel.Text = message;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _logService.Info("AIMax 关闭", "MainForm");
            _dbManager.Dispose();
            base.OnFormClosing(e);
        }
    }
}