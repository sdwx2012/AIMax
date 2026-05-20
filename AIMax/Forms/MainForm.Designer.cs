namespace AIMax.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new TabControl();
            this.tabPageTools = new TabPage();
            this.tabPageConfig = new TabPage();
            this.tabPageLogs = new TabPage();
            this.tabPagePlugins = new TabPage();
            this.listViewTools = new ListView();
            this.columnHeaderName = new ColumnHeader();
            this.columnHeaderStatus = new ColumnHeader();
            this.columnHeaderVersion = new ColumnHeader();
            this.columnHeaderPath = new ColumnHeader();
            this.btnInstall = new Button();
            this.btnUninstall = new Button();
            this.btnRefresh = new Button();
            this.btnBatchInstall = new Button();
            this.btnBatchUninstall = new Button();
            this.chkSelectAll = new CheckBox();
            this.progressBarInstall = new ProgressBar();
            this.lblStatus = new Label();
            this.panelConfig = new Panel();
            this.dgvConfigs = new DataGridView();
            this.colKey = new DataGridViewTextBoxColumn();
            this.colValue = new DataGridViewTextBoxColumn();
            this.colDescription = new DataGridViewTextBoxColumn();
            this.btnSaveConfig = new Button();
            this.btnTestConnection = new Button();
            this.cmbTheme = new ComboBox();
            this.lblTheme = new Label();
            this.txtLog = new TextBox();
            this.listViewPlugins = new ListView();
            this.colPluginName = new ColumnHeader();
            this.colPluginVersion = new ColumnHeader();
            this.colPluginStatus = new ColumnHeader();
            this.colPluginPath = new ColumnHeader();
            this.colPluginDate = new ColumnHeader();
            this.btnPluginInstall = new Button();
            this.btnPluginUninstall = new Button();
            this.btnPluginEnable = new Button();
            this.btnPluginDisable = new Button();
            this.btnPluginRefresh = new Button();
            this.lblPluginStatus = new Label();
            this.menuStrip = new MenuStrip();
            this.menuFile = new ToolStripMenuItem();
            this.menuExit = new ToolStripMenuItem();
            this.menuHelp = new ToolStripMenuItem();
            this.menuCheckUpdate = new ToolStripMenuItem();
            this.menuAbout = new ToolStripMenuItem();
            this.statusStrip = new StatusStrip();
            this.toolStripStatusLabel = new ToolStripStatusLabel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvConfigs)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabPageTools.SuspendLayout();
            this.tabPageConfig.SuspendLayout();
            this.panelConfig.SuspendLayout();
            this.tabPageLogs.SuspendLayout();
            this.tabPagePlugins.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageTools);
            this.tabControl.Controls.Add(this.tabPageConfig);
            this.tabControl.Controls.Add(this.tabPageLogs);
            this.tabControl.Controls.Add(this.tabPagePlugins);
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 24);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(900, 526);
            this.tabControl.TabIndex = 0;

            // 
            // tabPageTools
            // 
            this.tabPageTools.Controls.Add(this.chkSelectAll);
            this.tabPageTools.Controls.Add(this.listViewTools);
            this.tabPageTools.Controls.Add(this.progressBarInstall);
            this.tabPageTools.Controls.Add(this.lblStatus);
            this.tabPageTools.Controls.Add(this.btnBatchUninstall);
            this.tabPageTools.Controls.Add(this.btnBatchInstall);
            this.tabPageTools.Controls.Add(this.btnRefresh);
            this.tabPageTools.Controls.Add(this.btnUninstall);
            this.tabPageTools.Controls.Add(this.btnInstall);
            this.tabPageTools.Location = new System.Drawing.Point(4, 24);
            this.tabPageTools.Name = "tabPageTools";
            this.tabPageTools.Padding = new Padding(3);
            this.tabPageTools.Size = new System.Drawing.Size(892, 498);
            this.tabPageTools.TabIndex = 0;
            this.tabPageTools.Text = "AI工具管理";
            this.tabPageTools.UseVisualStyleBackColor = true;

            // 
            // listViewTools
            // 
            this.listViewTools.Columns.AddRange(new ColumnHeader[] {
                this.columnHeaderName,
                this.columnHeaderStatus,
                this.columnHeaderVersion,
                this.columnHeaderPath
            });
            this.listViewTools.CheckBoxes = true;
            this.listViewTools.FullRowSelect = true;
            this.listViewTools.GridLines = true;
            this.listViewTools.Location = new System.Drawing.Point(12, 32);
            this.listViewTools.Name = "listViewTools";
            this.listViewTools.Size = new System.Drawing.Size(868, 360);
            this.listViewTools.TabIndex = 0;
            this.listViewTools.UseCompatibleStateImageBehavior = false;
            this.listViewTools.View = View.Details;

            // 
            // chkSelectAll
            // 
            this.chkSelectAll.AutoSize = true;
            this.chkSelectAll.Location = new System.Drawing.Point(12, 12);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(68, 17);
            this.chkSelectAll.TabIndex = 9;
            this.chkSelectAll.Text = "全选";
            this.chkSelectAll.UseVisualStyleBackColor = true;

            // 
            // columnHeaderName
            // 
            this.columnHeaderName.Text = "工具名称";
            this.columnHeaderName.Width = 150;

            // 
            // columnHeaderStatus
            // 
            this.columnHeaderStatus.Text = "状态";
            this.columnHeaderStatus.Width = 80;

            // 
            // columnHeaderVersion
            // 
            this.columnHeaderVersion.Text = "版本";
            this.columnHeaderVersion.Width = 100;

            // 
            // columnHeaderPath
            // 
            this.columnHeaderPath.Text = "安装路径";
            this.columnHeaderPath.Width = 530;

            // 
            // btnInstall
            // 
            this.btnInstall.Location = new System.Drawing.Point(12, 460);
            this.btnInstall.Name = "btnInstall";
            this.btnInstall.Size = new System.Drawing.Size(100, 26);
            this.btnInstall.TabIndex = 1;
            this.btnInstall.Text = "安装";
            this.btnInstall.UseVisualStyleBackColor = true;

            // 
            // btnUninstall
            // 
            this.btnUninstall.Location = new System.Drawing.Point(118, 460);
            this.btnUninstall.Name = "btnUninstall";
            this.btnUninstall.Size = new System.Drawing.Size(100, 26);
            this.btnUninstall.TabIndex = 2;
            this.btnUninstall.Text = "卸载";
            this.btnUninstall.UseVisualStyleBackColor = true;

            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(224, 460);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 26);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;

            // 
            // btnBatchInstall
            // 
            this.btnBatchInstall.Location = new System.Drawing.Point(440, 460);
            this.btnBatchInstall.Name = "btnBatchInstall";
            this.btnBatchInstall.Size = new System.Drawing.Size(110, 26);
            this.btnBatchInstall.TabIndex = 7;
            this.btnBatchInstall.Text = "批量安装";
            this.btnBatchInstall.UseVisualStyleBackColor = true;

            // 
            // btnBatchUninstall
            // 
            this.btnBatchUninstall.Location = new System.Drawing.Point(556, 460);
            this.btnBatchUninstall.Name = "btnBatchUninstall";
            this.btnBatchUninstall.Size = new System.Drawing.Size(110, 26);
            this.btnBatchUninstall.TabIndex = 8;
            this.btnBatchUninstall.Text = "批量卸载";
            this.btnBatchUninstall.UseVisualStyleBackColor = true;

            // 
            // progressBarInstall
            // 
            this.progressBarInstall.Location = new System.Drawing.Point(12, 400);
            this.progressBarInstall.Name = "progressBarInstall";
            this.progressBarInstall.Size = new System.Drawing.Size(868, 23);
            this.progressBarInstall.TabIndex = 4;
            this.progressBarInstall.Visible = false;

            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(12, 426);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(868, 28);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "就绪";

            // 
            // tabPageConfig
            // 
            this.tabPageConfig.Controls.Add(this.panelConfig);
            this.tabPageConfig.Location = new System.Drawing.Point(4, 24);
            this.tabPageConfig.Name = "tabPageConfig";
            this.tabPageConfig.Padding = new Padding(3);
            this.tabPageConfig.Size = new System.Drawing.Size(892, 498);
            this.tabPageConfig.TabIndex = 1;
            this.tabPageConfig.Text = "配置管理";
            this.tabPageConfig.UseVisualStyleBackColor = true;

            // 
            // panelConfig
            // 
            this.panelConfig.Controls.Add(this.cmbTheme);
            this.panelConfig.Controls.Add(this.lblTheme);
            this.panelConfig.Controls.Add(this.btnTestConnection);
            this.panelConfig.Controls.Add(this.btnSaveConfig);
            this.panelConfig.Controls.Add(this.dgvConfigs);
            this.panelConfig.Dock = DockStyle.Fill;
            this.panelConfig.Location = new System.Drawing.Point(3, 3);
            this.panelConfig.Name = "panelConfig";
            this.panelConfig.Size = new System.Drawing.Size(886, 492);
            this.panelConfig.TabIndex = 0;

            // 
            // dgvConfigs
            // 
            this.dgvConfigs.AllowUserToAddRows = true;
            this.dgvConfigs.AllowUserToDeleteRows = true;
            this.dgvConfigs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConfigs.Columns.AddRange(new DataGridViewColumn[] {
                this.colKey,
                this.colValue,
                this.colDescription
            });
            this.dgvConfigs.Location = new System.Drawing.Point(12, 12);
            this.dgvConfigs.Name = "dgvConfigs";
            this.dgvConfigs.Size = new System.Drawing.Size(862, 380);
            this.dgvConfigs.TabIndex = 0;

            // 
            // colKey
            // 
            this.colKey.HeaderText = "配置项";
            this.colKey.Name = "colKey";
            this.colKey.Width = 150;

            // 
            // colValue
            // 
            this.colValue.HeaderText = "值";
            this.colValue.Name = "colValue";
            this.colValue.Width = 300;

            // 
            // colDescription
            // 
            this.colDescription.HeaderText = "说明";
            this.colDescription.Name = "colDescription";
            this.colDescription.Width = 400;

            // 
            // btnSaveConfig
            // 
            this.btnSaveConfig.Location = new System.Drawing.Point(12, 460);
            this.btnSaveConfig.Name = "btnSaveConfig";
            this.btnSaveConfig.Size = new System.Drawing.Size(100, 26);
            this.btnSaveConfig.TabIndex = 1;
            this.btnSaveConfig.Text = "保存配置";
            this.btnSaveConfig.UseVisualStyleBackColor = true;

            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Location = new System.Drawing.Point(118, 460);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(100, 26);
            this.btnTestConnection.TabIndex = 2;
            this.btnTestConnection.Text = "测试连接";
            this.btnTestConnection.UseVisualStyleBackColor = true;

            // 
            // lblTheme
            // 
            this.lblTheme.Location = new System.Drawing.Point(600, 465);
            this.lblTheme.Name = "lblTheme";
            this.lblTheme.Size = new System.Drawing.Size(50, 20);
            this.lblTheme.TabIndex = 3;
            this.lblTheme.Text = "主题:";

            // 
            // cmbTheme
            // 
            this.cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTheme.FormattingEnabled = true;
            this.cmbTheme.Items.AddRange(new object[] { "浅色", "深色", "跟随系统" });
            this.cmbTheme.Location = new System.Drawing.Point(656, 462);
            this.cmbTheme.Name = "cmbTheme";
            this.cmbTheme.Size = new System.Drawing.Size(100, 23);
            this.cmbTheme.TabIndex = 4;

            // 
            // tabPageLogs
            // 
            this.tabPageLogs.Controls.Add(this.txtLog);
            this.tabPageLogs.Location = new System.Drawing.Point(4, 24);
            this.tabPageLogs.Name = "tabPageLogs";
            this.tabPageLogs.Size = new System.Drawing.Size(892, 498);
            this.tabPageLogs.TabIndex = 2;
            this.tabPageLogs.Text = "日志";
            this.tabPageLogs.UseVisualStyleBackColor = true;

            // 
            // txtLog
            // 
            this.txtLog.Dock = DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.Location = new System.Drawing.Point(0, 0);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = ScrollBars.Both;
            this.txtLog.Size = new System.Drawing.Size(892, 498);
            this.txtLog.TabIndex = 0;
            this.txtLog.WordWrap = false;

            // 
            // tabPagePlugins
            // 
            this.tabPagePlugins.Controls.Add(this.lblPluginStatus);
            this.tabPagePlugins.Controls.Add(this.listViewPlugins);
            this.tabPagePlugins.Controls.Add(this.btnPluginRefresh);
            this.tabPagePlugins.Controls.Add(this.btnPluginDisable);
            this.tabPagePlugins.Controls.Add(this.btnPluginEnable);
            this.tabPagePlugins.Controls.Add(this.btnPluginUninstall);
            this.tabPagePlugins.Controls.Add(this.btnPluginInstall);
            this.tabPagePlugins.Location = new System.Drawing.Point(4, 24);
            this.tabPagePlugins.Name = "tabPagePlugins";
            this.tabPagePlugins.Padding = new Padding(3);
            this.tabPagePlugins.Size = new System.Drawing.Size(892, 498);
            this.tabPagePlugins.TabIndex = 3;
            this.tabPagePlugins.Text = "插件管理";
            this.tabPagePlugins.UseVisualStyleBackColor = true;

            // 
            // listViewPlugins
            // 
            this.listViewPlugins.Columns.AddRange(new ColumnHeader[] {
                this.colPluginName,
                this.colPluginVersion,
                this.colPluginStatus,
                this.colPluginPath,
                this.colPluginDate
            });
            this.listViewPlugins.FullRowSelect = true;
            this.listViewPlugins.GridLines = true;
            this.listViewPlugins.Location = new System.Drawing.Point(12, 12);
            this.listViewPlugins.Name = "listViewPlugins";
            this.listViewPlugins.Size = new System.Drawing.Size(868, 420);
            this.listViewPlugins.TabIndex = 0;
            this.listViewPlugins.UseCompatibleStateImageBehavior = false;
            this.listViewPlugins.View = View.Details;

            // 
            // colPluginName
            // 
            this.colPluginName.Text = "插件名称";
            this.colPluginName.Width = 150;

            // 
            // colPluginVersion
            // 
            this.colPluginVersion.Text = "版本";
            this.colPluginVersion.Width = 80;

            // 
            // colPluginStatus
            // 
            this.colPluginStatus.Text = "状态";
            this.colPluginStatus.Width = 80;

            // 
            // colPluginPath
            // 
            this.colPluginPath.Text = "安装路径";
            this.colPluginPath.Width = 380;

            // 
            // colPluginDate
            // 
            this.colPluginDate.Text = "安装时间";
            this.colPluginDate.Width = 150;

            // 
            // btnPluginInstall
            // 
            this.btnPluginInstall.Location = new System.Drawing.Point(12, 460);
            this.btnPluginInstall.Name = "btnPluginInstall";
            this.btnPluginInstall.Size = new System.Drawing.Size(100, 26);
            this.btnPluginInstall.TabIndex = 1;
            this.btnPluginInstall.Text = "安装插件";
            this.btnPluginInstall.UseVisualStyleBackColor = true;

            // 
            // btnPluginUninstall
            // 
            this.btnPluginUninstall.Location = new System.Drawing.Point(118, 460);
            this.btnPluginUninstall.Name = "btnPluginUninstall";
            this.btnPluginUninstall.Size = new System.Drawing.Size(100, 26);
            this.btnPluginUninstall.TabIndex = 2;
            this.btnPluginUninstall.Text = "卸载插件";
            this.btnPluginUninstall.UseVisualStyleBackColor = true;

            // 
            // btnPluginEnable
            // 
            this.btnPluginEnable.Location = new System.Drawing.Point(224, 460);
            this.btnPluginEnable.Name = "btnPluginEnable";
            this.btnPluginEnable.Size = new System.Drawing.Size(100, 26);
            this.btnPluginEnable.TabIndex = 3;
            this.btnPluginEnable.Text = "启用";
            this.btnPluginEnable.UseVisualStyleBackColor = true;

            // 
            // btnPluginDisable
            // 
            this.btnPluginDisable.Location = new System.Drawing.Point(330, 460);
            this.btnPluginDisable.Name = "btnPluginDisable";
            this.btnPluginDisable.Size = new System.Drawing.Size(100, 26);
            this.btnPluginDisable.TabIndex = 4;
            this.btnPluginDisable.Text = "禁用";
            this.btnPluginDisable.UseVisualStyleBackColor = true;

            // 
            // btnPluginRefresh
            // 
            this.btnPluginRefresh.Location = new System.Drawing.Point(440, 460);
            this.btnPluginRefresh.Name = "btnPluginRefresh";
            this.btnPluginRefresh.Size = new System.Drawing.Size(100, 26);
            this.btnPluginRefresh.TabIndex = 5;
            this.btnPluginRefresh.Text = "刷新";
            this.btnPluginRefresh.UseVisualStyleBackColor = true;

            // 
            // lblPluginStatus
            // 
            this.lblPluginStatus.Location = new System.Drawing.Point(560, 465);
            this.lblPluginStatus.Name = "lblPluginStatus";
            this.lblPluginStatus.Size = new System.Drawing.Size(320, 20);
            this.lblPluginStatus.TabIndex = 6;
            this.lblPluginStatus.Text = "就绪";

            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new ToolStripItem[] {
                this.menuFile,
                this.menuHelp
            });
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(900, 24);
            this.menuStrip.TabIndex = 1;

            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuExit
            });
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(37, 20);
            this.menuFile.Text = "文件";

            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(92, 22);
            this.menuExit.Text = "退出";

            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuCheckUpdate,
                this.menuAbout
            });
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(44, 20);
            this.menuHelp.Text = "帮助";

            // 
            // menuCheckUpdate
            // 
            this.menuCheckUpdate.Name = "menuCheckUpdate";
            this.menuCheckUpdate.Size = new System.Drawing.Size(124, 22);
            this.menuCheckUpdate.Text = "检查更新";

            // 
            // menuAbout
            // 
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Size = new System.Drawing.Size(92, 22);
            this.menuAbout.Text = "关于";

            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new ToolStripItem[] {
                this.toolStripStatusLabel
            });
            this.statusStrip.Location = new System.Drawing.Point(0, 550);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(900, 22);
            this.statusStrip.TabIndex = 2;

            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(885, 17);
            this.toolStripStatusLabel.Text = "就绪";

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 572);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.statusStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.Text = "AIMax - AI工具管理器";
            this.tabControl.ResumeLayout(false);
            this.tabPageTools.ResumeLayout(false);
            this.tabPageTools.PerformLayout();
            this.tabPageConfig.ResumeLayout(false);
            this.panelConfig.ResumeLayout(false);
            this.tabPageLogs.ResumeLayout(false);
            this.tabPageLogs.PerformLayout();
            this.tabPagePlugins.ResumeLayout(false);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConfigs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private TabControl tabControl;
        private TabPage tabPageTools;
        private TabPage tabPageConfig;
        private TabPage tabPageLogs;
        private TabPage tabPagePlugins;
        private ListView listViewTools;
        private ColumnHeader columnHeaderName;
        private ColumnHeader columnHeaderStatus;
        private ColumnHeader columnHeaderVersion;
        private ColumnHeader columnHeaderPath;
        private Button btnInstall;
        private Button btnUninstall;
        private Button btnRefresh;
        private Button btnBatchInstall;
        private Button btnBatchUninstall;
        private CheckBox chkSelectAll;
        private ProgressBar progressBarInstall;
        private Label lblStatus;
        private Panel panelConfig;
        private DataGridView dgvConfigs;
        private DataGridViewTextBoxColumn colKey;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colDescription;
        private Button btnSaveConfig;
        private Button btnTestConnection;
        private ComboBox cmbTheme;
        private Label lblTheme;
        private TextBox txtLog;
        private ListView listViewPlugins;
        private ColumnHeader colPluginName;
        private ColumnHeader colPluginVersion;
        private ColumnHeader colPluginStatus;
        private ColumnHeader colPluginPath;
        private ColumnHeader colPluginDate;
        private Button btnPluginInstall;
        private Button btnPluginUninstall;
        private Button btnPluginEnable;
        private Button btnPluginDisable;
        private Button btnPluginRefresh;
        private Label lblPluginStatus;
        private MenuStrip menuStrip;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuExit;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuCheckUpdate;
        private ToolStripMenuItem menuAbout;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel toolStripStatusLabel;
    }
}