using System;
using System.Windows.Forms;
using AIMax.Services;

namespace AIMax.Forms
{
    public class PluginInstallDialog : Form
    {
        private readonly PluginService _pluginService;
        private readonly LogService _logService;

        private TextBox txtId = null!;
        private TextBox txtName = null!;
        private TextBox txtVersion = null!;
        private TextBox txtInstallPath = null!;
        private Button btnBrowse = null!;
        private Button btnInstall = null!;
        private Button btnCancel = null!;
        private Label lblId = null!;
        private Label lblName = null!;
        private Label lblVersion = null!;
        private Label lblInstallPath = null!;

        public PluginInstallDialog(PluginService pluginService, LogService logService)
        {
            _pluginService = pluginService;
            _logService = logService;

            InitializeDialog();
        }

        private void InitializeDialog()
        {
            this.Text = "安装插件";
            this.Size = new System.Drawing.Size(500, 280);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            lblId = new Label { Text = "插件ID:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            txtId = new TextBox { Location = new System.Drawing.Point(100, 17), Size = new System.Drawing.Size(360, 23) };

            lblName = new Label { Text = "插件名称:", Location = new System.Drawing.Point(20, 50), AutoSize = true };
            txtName = new TextBox { Location = new System.Drawing.Point(100, 47), Size = new System.Drawing.Size(360, 23) };

            lblVersion = new Label { Text = "版本:", Location = new System.Drawing.Point(20, 80), AutoSize = true };
            txtVersion = new TextBox { Location = new System.Drawing.Point(100, 77), Size = new System.Drawing.Size(360, 23) };

            lblInstallPath = new Label { Text = "安装路径:", Location = new System.Drawing.Point(20, 110), AutoSize = true };
            txtInstallPath = new TextBox { Location = new System.Drawing.Point(100, 107), Size = new System.Drawing.Size(320, 23) };

            btnBrowse = new Button { Text = "浏览...", Location = new System.Drawing.Point(430, 105), Size = new System.Drawing.Size(50, 26) };
            btnBrowse.Click += BtnBrowse_Click;

            btnInstall = new Button { Text = "安装", Location = new System.Drawing.Point(100, 150), Size = new System.Drawing.Size(100, 30) };
            btnInstall.Click += BtnInstall_Click;

            btnCancel = new Button { Text = "取消", Location = new System.Drawing.Point(360, 150), Size = new System.Drawing.Size(100, 30) };
            btnCancel.Click += BtnCancel_Click;

            this.Controls.AddRange(new Control[] { lblId, txtId, lblName, txtName, lblVersion, txtVersion, lblInstallPath, txtInstallPath, btnBrowse, btnInstall, btnCancel });
        }

        private void BtnBrowse_Click(object? sender, EventArgs e)
        {
            using var folderDialog = new FolderBrowserDialog();
            folderDialog.Description = "选择插件安装目录";
            if (folderDialog.ShowDialog(this) == DialogResult.OK)
            {
                txtInstallPath.Text = folderDialog.SelectedPath;
            }
        }

        private void BtnInstall_Click(object? sender, EventArgs e)
        {
            var id = txtId.Text.Trim();
            var name = txtName.Text.Trim();
            var version = txtVersion.Text.Trim();
            var installPath = txtInstallPath.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("请输入插件ID", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("请输入插件名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(installPath))
            {
                MessageBox.Show("请输入安装路径", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _pluginService.InstallPlugin(id, name, version, installPath);
                _logService.Info($"插件安装: {name}", "PluginInstallDialog");
                MessageBox.Show($"插件 {name} 安装成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"安装失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logService.Error($"插件安装失败: {name}", "PluginInstallDialog", ex);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}