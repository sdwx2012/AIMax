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
        private readonly ModelProfileService _modelProfileService;
        private readonly SkillInstallService _skillInstallService;

        private List<InstalledTool> _installedTools = new();
        private List<ToolInfo> _supportedTools = new();
        private ListView? _listViewModelProfiles;
        private Label? _lblModelProfilesStatus;
        private TextBox? _txtSkillSearchKeyword;
        private ListView? _listViewSkillResults;
        private Label? _lblSkillStatus;
        private Button? _btnSearchSkills;
        private Button? _btnInstallSkill;
        private string _lastInstallProgressLog = string.Empty;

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
            _modelProfileService = new ModelProfileService(_configService, _apiKeyService, _logService);
            _skillInstallService = new SkillInstallService(_configService, _logService);

            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // 绑定事件
            _toolInstallManager.InstallProgressChanged += OnInstallProgressChanged;
            _logService.LogWritten += OnLogWritten;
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

            InitializeModelManagementPage();
            InitializeSkillManagementPage();
            ConfigureUiLayout();

            // 加载数据
            LoadTools();
            LoadConfigs();
            LoadPlugins();
            LoadModelProfiles();
            LoadThemeSetting();
            LoadRecentLogs();

            // 应用主题
            var theme = _configService.GetConfig("Theme", "跟随系统");
            _themeService.ApplyTheme(this, theme);

            _logService.Info("AIMax 启动完成", "MainForm");
            UpdateStatus("就绪");

            // 启动后自动检查更新（后台，不阻塞UI）
            _ = AutoCheckUpdatesAsync();
        }

        private void ConfigureUiLayout()
        {
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(980, 640);
            ClientSize = new Size(1100, 700);
            Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            tabControl.Padding = new Point(12, 5);
            txtLog.BackColor = Color.FromArgb(250, 250, 250);
            txtLog.BorderStyle = BorderStyle.FixedSingle;

            ConfigureResponsiveLayout();
            Resize += (_, _) => ConfigureResponsiveLayout();
        }

        private void ConfigureResponsiveLayout()
        {
            ConfigureToolsLayout();
            ConfigureConfigLayout();
            ConfigurePluginLayout();
            ConfigureModelManagementLayout();
            ConfigureSkillManagementLayout();
        }

        private static int ContentWidth(Control parent) => Math.Max(320, parent.ClientSize.Width - 32);

        private static int ContentHeight(Control parent) => Math.Max(260, parent.ClientSize.Height - 32);

        private void ConfigureToolsLayout()
        {
            var width = ContentWidth(tabPageTools);
            var height = ContentHeight(tabPageTools);
            var listHeight = Math.Max(280, height - 150);
            var bottomY = tabPageTools.ClientSize.Height - 42;

            chkSelectAll.Location = new Point(16, 14);
            listViewTools.Location = new Point(16, 42);
            listViewTools.Size = new Size(width, listHeight);
            progressBarInstall.Location = new Point(16, listViewTools.Bottom + 10);
            progressBarInstall.Size = new Size(width, 20);
            lblStatus.Location = new Point(16, progressBarInstall.Bottom + 6);
            lblStatus.Size = new Size(width, 24);

            btnInstall.Location = new Point(16, bottomY);
            btnUninstall.Location = new Point(124, bottomY);
            btnRefresh.Location = new Point(232, bottomY);
            btnBatchInstall.Location = new Point(364, bottomY);
            btnBatchUninstall.Location = new Point(482, bottomY);

            columnHeaderPath.Width = Math.Max(420, width - 350);
        }

        private void ConfigureConfigLayout()
        {
            var width = ContentWidth(panelConfig);
            var height = ContentHeight(panelConfig);
            dgvConfigs.Location = new Point(16, 16);
            dgvConfigs.Size = new Size(width, Math.Max(280, height - 80));
            dgvConfigs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConfigs.RowHeadersVisible = false;
            dgvConfigs.BackgroundColor = Color.White;

            var bottomY = panelConfig.ClientSize.Height - 42;
            btnSaveConfig.Location = new Point(16, bottomY);
            btnTestConnection.Location = new Point(124, bottomY);
            cmbTheme.Location = new Point(panelConfig.ClientSize.Width - 150, bottomY + 2);
            lblTheme.Location = new Point(cmbTheme.Left - 56, bottomY + 5);
        }

        private void ConfigurePluginLayout()
        {
            var width = ContentWidth(tabPagePlugins);
            var height = ContentHeight(tabPagePlugins);
            listViewPlugins.Location = new Point(16, 16);
            listViewPlugins.Size = new Size(width, Math.Max(280, height - 78));
            colPluginPath.Width = Math.Max(380, width - 490);

            var bottomY = tabPagePlugins.ClientSize.Height - 42;
            btnPluginInstall.Location = new Point(16, bottomY);
            btnPluginUninstall.Location = new Point(124, bottomY);
            btnPluginEnable.Location = new Point(232, bottomY);
            btnPluginDisable.Location = new Point(340, bottomY);
            btnPluginRefresh.Location = new Point(448, bottomY);
            lblPluginStatus.Location = new Point(570, bottomY + 5);
            lblPluginStatus.Size = new Size(Math.Max(240, tabPagePlugins.ClientSize.Width - 590), 22);
        }

        private void ConfigureModelManagementLayout()
        {
            if (_listViewModelProfiles == null || _lblModelProfilesStatus == null)
            {
                return;
            }

            var page = _listViewModelProfiles.Parent;
            if (page == null)
            {
                return;
            }

            var width = ContentWidth(page);
            var height = ContentHeight(page);
            var hint = page.Controls.Cast<Control>().FirstOrDefault(control => control is Label && control.Name != "lblModelProfilesStatus");
            if (hint != null)
            {
                hint.Location = new Point(16, 14);
                hint.Size = new Size(width, 34);
            }

            _listViewModelProfiles.Location = new Point(16, 58);
            _listViewModelProfiles.Size = new Size(width, Math.Max(280, height - 140));
            _listViewModelProfiles.Columns[3].Width = Math.Max(220, width - 730);

            var bottomY = page.ClientSize.Height - 74;
            var buttons = page.Controls.OfType<Button>().OrderBy(button => button.Left).ToList();
            for (var index = 0; index < buttons.Count; index++)
            {
                buttons[index].Location = new Point(16 + index * 96, bottomY);
                buttons[index].Size = new Size(88, 28);
            }

            _lblModelProfilesStatus.Location = new Point(16, page.ClientSize.Height - 36);
            _lblModelProfilesStatus.Size = new Size(width, 24);
        }

        private void ConfigureSkillManagementLayout()
        {
            if (_listViewSkillResults == null)
            {
                return;
            }

            if (_listViewSkillResults.Columns.Count >= 4)
            {
                var availableWidth = Math.Max(320, _listViewSkillResults.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);
                _listViewSkillResults.Columns[0].Width = 220;
                _listViewSkillResults.Columns[1].Width = 80;
                _listViewSkillResults.Columns[2].Width = 130;
                _listViewSkillResults.Columns[3].Width = Math.Max(260, availableWidth - 450);
            }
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

            var progressLog = $"安装进度 {Math.Min(e.Progress, 100)}%：{e.Status}";
            var progressKey = e.Status == "正在下载..." ? e.Status : progressLog;
            if (_lastInstallProgressLog != progressKey)
            {
                _lastInstallProgressLog = progressKey;
                _logService.Info(progressLog, "InstallProgress");
            }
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

        private void LoadRecentLogs()
        {
            txtLog.Clear();

            foreach (var entry in _logService.GetRecentLogs())
            {
                AppendLog(entry);
            }
        }

        private void OnLogWritten(object? sender, LogEntryWrittenEventArgs e)
        {
            AppendLog(e.Entry);
        }

        private void AppendLog(LogEntry entry)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AppendLog(entry)));
                return;
            }

            txtLog.AppendText(FormatLogEntry(entry));
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }

        public void AppendLog(string level, string message)
        {
            AppendLog(new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = level,
                Message = message
            });
        }

        private static string FormatLogEntry(LogEntry entry)
        {
            var prefix = entry.Level switch
            {
                "Error" => "[ERR]",
                "Warning" => "[WRN]",
                "Debug" => "[DBG]",
                _ => "[INF]"
            };

            var source = string.IsNullOrWhiteSpace(entry.Source) ? string.Empty : $" [{entry.Source}]";
            return $"[{entry.Timestamp:yyyy-MM-dd HH:mm:ss}] {prefix}{source} {entry.Message}{Environment.NewLine}";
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

        #region Skill管理

        private void InitializeSkillManagementPage()
        {
            var tabPageSkillManagement = new TabPage
            {
                Name = "tabPageSkillManagement",
                Text = "Skill管理",
                UseVisualStyleBackColor = true,
                Padding = new Padding(12),
                AutoScroll = true
            };

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(0),
                AutoSize = false,
                Margin = new Padding(0)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblHint = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                MinimumSize = new Size(0, 34),
                Padding = new Padding(0, 0, 0, 4),
                Margin = new Padding(0, 0, 0, 8),
                Text = "从 GitHub 在线搜索热门 Skill 仓库，并下载安装到本机 Skills 目录。默认按 Star 数排序，安装前请确认仓库来源可信。"
            };

            var searchLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(0),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var lblKeyword = new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 7, 8, 0),
                Text = "关键词:"
            };

            _txtSkillSearchKeyword = new TextBox
            {
                Dock = DockStyle.Fill,
                Name = "txtSkillSearchKeyword",
                Margin = new Padding(0, 5, 8, 0),
                Text = "ai agent skill"
            };

            _btnSearchSkills = new Button
            {
                Name = "btnSearchSkills",
                Size = new Size(88, 28),
                Margin = new Padding(0, 4, 8, 0),
                Text = "在线搜索",
                UseVisualStyleBackColor = true
            };
            _btnSearchSkills.Click += BtnSearchSkills_Click;

            _btnInstallSkill = new Button
            {
                Name = "btnInstallSkill",
                Size = new Size(88, 28),
                Margin = new Padding(0, 4, 8, 0),
                Text = "安装",
                UseVisualStyleBackColor = true
            };
            _btnInstallSkill.Click += BtnInstallSkill_Click;

            searchLayout.Controls.Add(lblKeyword, 0, 0);
            searchLayout.Controls.Add(_txtSkillSearchKeyword, 1, 0);
            searchLayout.Controls.Add(_btnSearchSkills, 2, 0);
            searchLayout.Controls.Add(_btnInstallSkill, 3, 0);

            var actionPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(0),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            var btnOpenSkillHome = new Button
            {
                Name = "btnOpenSkillHome",
                Size = new Size(100, 28),
                Margin = new Padding(0, 0, 8, 0),
                Text = "打开仓库",
                UseVisualStyleBackColor = true
            };
            btnOpenSkillHome.Click += BtnOpenSkillHome_Click;

            var btnOpenInstallFolder = new Button
            {
                Name = "btnOpenSkillFolder",
                Size = new Size(112, 28),
                Margin = new Padding(0),
                Text = "打开安装目录",
                UseVisualStyleBackColor = true
            };
            btnOpenInstallFolder.Click += (_, _) => OpenPath(_skillInstallService.GetInstallDirectory());

            actionPanel.Controls.Add(btnOpenSkillHome);
            actionPanel.Controls.Add(btnOpenInstallFolder);

            _listViewSkillResults = new ListView
            {
                Dock = DockStyle.Fill,
                Name = "listViewSkillResults",
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                HideSelection = false,
                MultiSelect = false,
                Margin = new Padding(0, 0, 0, 0)
            };
            _listViewSkillResults.Columns.AddRange(new ColumnHeader[]
            {
                new ColumnHeader { Text = "仓库", Width = 220 },
                new ColumnHeader { Text = "Stars", Width = 80 },
                new ColumnHeader { Text = "更新时间", Width = 130 },
                new ColumnHeader { Text = "说明", Width = 420 }
            });
            _listViewSkillResults.DoubleClick += BtnOpenSkillHome_Click;
            _listViewSkillResults.Resize += (_, _) => ConfigureSkillManagementLayout();

            _lblSkillStatus = new Label
            {
                Dock = DockStyle.Fill,
                Name = "lblSkillStatus",
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                MinimumSize = new Size(0, 36),
                Margin = new Padding(0, 8, 0, 0),
                Text = $"安装目录: {_skillInstallService.GetInstallDirectory()}"
            };

            mainLayout.Controls.Add(lblHint, 0, 0);
            mainLayout.Controls.Add(searchLayout, 0, 1);
            mainLayout.Controls.Add(actionPanel, 0, 2);
            mainLayout.Controls.Add(_listViewSkillResults, 0, 3);
            mainLayout.Controls.Add(_lblSkillStatus, 0, 4);

            tabPageSkillManagement.Controls.Add(mainLayout);
            tabControl.Controls.Add(tabPageSkillManagement);
            ConfigureSkillManagementLayout();
        }


        private async void BtnSearchSkills_Click(object? sender, EventArgs e)
        {
            if (_txtSkillSearchKeyword == null || _listViewSkillResults == null || _lblSkillStatus == null)
            {
                return;
            }

            SetSkillButtonsEnabled(false);
            _lblSkillStatus.Text = "正在从 GitHub 搜索 Skill...";

            try
            {
                var results = await _skillInstallService.SearchSkillsAsync(_txtSkillSearchKeyword.Text);
                _listViewSkillResults.Items.Clear();

                foreach (var result in results)
                {
                    var item = new ListViewItem(result.FullName);
                    item.SubItems.Add(result.Stars.ToString());
                    item.SubItems.Add(result.UpdatedAt == default ? string.Empty : result.UpdatedAt.ToString("yyyy-MM-dd"));
                    item.SubItems.Add(result.Description);
                    item.Tag = result;
                    _listViewSkillResults.Items.Add(item);
                }

                _lblSkillStatus.Text = results.Count == 0
                    ? "未找到匹配的 Skill 仓库，请换一个关键词。"
                    : $"找到 {results.Count} 个候选 Skill。请选择可信仓库后安装。";
                UpdateStatus("Skill 搜索完成");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"搜索 Skill 失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error("搜索 Skill 失败", "MainForm", ex);
                _lblSkillStatus.Text = "搜索失败，请检查网络或稍后重试。";
            }
            finally
            {
                SetSkillButtonsEnabled(true);
            }
        }

        private async void BtnInstallSkill_Click(object? sender, EventArgs e)
        {
            var skill = GetSelectedSkillSearchResult();
            if (skill == null || _lblSkillStatus == null)
            {
                return;
            }

            var confirm = MessageBox.Show(
                $"即将从 GitHub 下载并安装 Skill：\n\n{skill.FullName}\n\n请确认该仓库来源可信。是否继续？",
                "确认安装",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            SetSkillButtonsEnabled(false);
            _lblSkillStatus.Text = $"正在安装 {skill.FullName}...";

            try
            {
                var result = await _skillInstallService.InstallSkillAsync(skill);
                _lblSkillStatus.Text = result.Message;
                if (result.Success)
                {
                    MessageBox.Show(result.Message, "安装完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateStatus($"Skill 已安装: {skill.FullName}");
                }
                else
                {
                    MessageBox.Show($"安装失败: {result.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetSkillButtonsEnabled(true);
            }
        }

        private void BtnOpenSkillHome_Click(object? sender, EventArgs e)
        {
            var skill = GetSelectedSkillSearchResult(showMessage: false);
            if (skill == null || string.IsNullOrWhiteSpace(skill.HtmlUrl))
            {
                MessageBox.Show("请先选择一个 Skill 仓库", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            OpenPath(skill.HtmlUrl);
        }

        private SkillSearchResult? GetSelectedSkillSearchResult(bool showMessage = true)
        {
            if (_listViewSkillResults == null || _listViewSkillResults.SelectedItems.Count == 0)
            {
                if (showMessage)
                {
                    MessageBox.Show("请先选择一个 Skill 仓库", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return null;
            }

            return _listViewSkillResults.SelectedItems[0].Tag as SkillSearchResult;
        }

        private void SetSkillButtonsEnabled(bool enabled)
        {
            if (_btnSearchSkills != null)
            {
                _btnSearchSkills.Enabled = enabled;
            }

            if (_btnInstallSkill != null)
            {
                _btnInstallSkill.Enabled = enabled;
            }
        }

        private static void OpenPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            if (!path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                System.IO.Directory.CreateDirectory(path);
            }

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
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