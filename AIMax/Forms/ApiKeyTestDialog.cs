using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using AIMax.Services;

namespace AIMax.Forms
{
    public class ApiKeyTestDialog : Form
    {
        private readonly List<ApiProvider> _providers;
        private readonly ApiKeyService _apiKeyService;

        private ComboBox cmbProvider = null!;
        private TextBox txtApiKey = null!;
        private Button btnTest = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private Label lblResult = null!;
        private Label lblProvider = null!;
        private Label lblApiKey = null!;

        public ApiKeyTestDialog(List<ApiProvider> providers, ApiKeyService apiKeyService)
        {
            _providers = providers;
            _apiKeyService = apiKeyService;

            InitializeDialog();
            LoadProviders();
        }

        private void InitializeDialog()
        {
            this.Text = "API密钥管理";
            this.Size = new Size(500, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            lblProvider = new Label { Text = "提供商:", Location = new Point(20, 20), AutoSize = true };
            cmbProvider = new ComboBox
            {
                Location = new Point(100, 17),
                Size = new Size(360, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProvider.SelectedIndexChanged += CmbProvider_SelectedIndexChanged;

            lblApiKey = new Label { Text = "API Key:", Location = new Point(20, 60), AutoSize = true };
            txtApiKey = new TextBox
            {
                Location = new Point(100, 57),
                Size = new Size(360, 23),
                UseSystemPasswordChar = true
            };

            btnTest = new Button { Text = "测试连接", Location = new Point(100, 100), Size = new Size(100, 30) };
            btnTest.Click += BtnTest_Click;

            btnSave = new Button { Text = "保存密钥", Location = new Point(210, 100), Size = new Size(100, 30) };
            btnSave.Click += BtnSave_Click;

            btnDelete = new Button { Text = "删除密钥", Location = new Point(320, 100), Size = new Size(100, 30) };
            btnDelete.Click += BtnDelete_Click;

            lblResult = new Label
            {
                Location = new Point(100, 145),
                Size = new Size(360, 40),
                ForeColor = Color.Gray
            };

            this.Controls.AddRange(new Control[] { lblProvider, cmbProvider, lblApiKey, txtApiKey, btnTest, btnSave, btnDelete, lblResult });
        }

        private void LoadProviders()
        {
            foreach (var provider in _providers)
            {
                cmbProvider.Items.Add(provider);
            }

            if (cmbProvider.Items.Count > 0)
                cmbProvider.SelectedIndex = 0;
        }

        private void CmbProvider_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var provider = cmbProvider.SelectedItem as ApiProvider;
            if (provider == null) return;

            var existingKey = _apiKeyService.GetApiKey(provider.Id);
            txtApiKey.Text = existingKey;
            lblResult.Text = string.IsNullOrEmpty(existingKey) ? "未配置密钥" : "已有密钥配置";
            lblResult.ForeColor = string.IsNullOrEmpty(existingKey) ? Color.Gray : Color.Green;
        }

        private async void BtnTest_Click(object? sender, EventArgs e)
        {
            var provider = cmbProvider.SelectedItem as ApiProvider;
            if (provider == null) return;

            btnTest.Enabled = false;
            lblResult.Text = "正在测试连接...";
            lblResult.ForeColor = Color.Gray;

            try
            {
                var apiKey = txtApiKey.Text.Trim();
                var result = await _apiKeyService.TestApiConnectionAsync(provider.Id, apiKey);
                lblResult.Text = result.Message;
                lblResult.ForeColor = result.Success ? Color.Green : Color.Red;
            }
            catch (Exception ex)
            {
                lblResult.Text = $"测试失败: {ex.Message}";
                lblResult.ForeColor = Color.Red;
            }
            finally
            {
                btnTest.Enabled = true;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var provider = cmbProvider.SelectedItem as ApiProvider;
            if (provider == null) return;

            var apiKey = txtApiKey.Text.Trim();
            if (string.IsNullOrEmpty(apiKey))
            {
                MessageBox.Show("请输入API密钥", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_apiKeyService.ValidateApiKeyFormat(provider.Id, apiKey))
            {
                var confirm = MessageBox.Show(
                    $"密钥格式可能不正确（{provider.Name} 的密钥通常以 {provider.KeyPrefix} 开头），是否仍然保存？",
                    "格式警告",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;
            }

            try
            {
                _apiKeyService.SaveApiKey(provider.Id, apiKey, provider.Name);
                MessageBox.Show("密钥已保存", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblResult.Text = "密钥已保存";
                lblResult.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            var provider = cmbProvider.SelectedItem as ApiProvider;
            if (provider == null) return;

            var confirm = MessageBox.Show($"确定要删除 {provider.Name} 的密钥吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _apiKeyService.DeleteApiKey(provider.Id);
                txtApiKey.Text = "";
                lblResult.Text = "密钥已删除";
                lblResult.ForeColor = Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}