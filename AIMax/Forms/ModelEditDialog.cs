using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using AIMax.Services;

namespace AIMax.Forms
{
    public class ModelEditDialog : Form
    {
        private readonly ModelProfileService _modelProfileService;

        private Button btnOpenAi = null!;
        private Button btnAnthropic = null!;
        private TextBox txtDisplayName = null!;
        private TextBox txtModelId = null!;
        private TextBox txtApiKey = null!;
        private Button btnToggleSecret = null!;
        private TextBox txtBaseUrl = null!;
        private TextBox txtContextWindow = null!;
        private TextBox txtMaxOutputTokens = null!;
        private ComboBox cmbReasoningEffort = null!;
        private ComboBox cmbEndpoint = null!;
        private CheckBox chkExtraJson = null!;
        private TextBox txtExtraJson = null!;
        private TextBox txtNotes = null!;
        private Label lblTestResult = null!;
        private Button btnSaveAndTest = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        private string selectedProvider = "openai";

        public ModelProfile Profile { get; private set; }

        public ModelEditDialog(ModelProfileService modelProfileService, ModelProfile? profile = null)
        {
            _modelProfileService = modelProfileService;
            Profile = profile == null ? CreateDefaultProfile() : CloneProfile(profile);

            InitializeDialog();
            LoadProfile(Profile);
        }

        private void InitializeDialog()
        {
            Text = "模型编辑";
            ClientSize = new Size(980, 720);
            MinimumSize = new Size(900, 680);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(245, 245, 245);
            Font = new Font("Microsoft YaHei UI", 9F);

            var title = new Label
            {
                Text = "模型编辑",
                Location = new Point(16, 14),
                Size = new Size(140, 26),
                Font = new Font(Font.FontFamily, 12F, FontStyle.Bold)
            };

            var subtitle = new Label
            {
                Text = "编辑模型配置",
                Location = new Point(16, 48),
                Size = new Size(180, 24),
                Font = new Font(Font.FontFamily, 9.5F, FontStyle.Bold)
            };

            btnCancel = new Button { Text = "取消", Location = new Point(740, 18), Size = new Size(68, 30), DialogResult = DialogResult.Cancel };
            btnSaveAndTest = new Button { Text = "保存并测试", Location = new Point(816, 18), Size = new Size(96, 30) };
            btnSave = new Button { Text = "保存", Location = new Point(920, 18), Size = new Size(44, 30) };
            btnSaveAndTest.Click += BtnSaveAndTest_Click;
            btnSave.Click += BtnSave_Click;

            btnOpenAi = new Button { Text = "OpenAI", Location = new Point(16, 84), Size = new Size(104, 36) };
            btnAnthropic = new Button { Text = "Anthropic", Location = new Point(128, 84), Size = new Size(124, 36) };
            btnOpenAi.Click += (_, _) => SelectProvider("openai");
            btnAnthropic.Click += (_, _) => SelectProvider("anthropic");

            txtDisplayName = AddField("显示名称", 16, 150, 472, "gpt-5.5-a");
            txtModelId = AddField("模型标识", 508, 150, 456, "gpt-5.5");
            txtApiKey = AddField("访问密钥", 16, 222, 424, "");
            txtApiKey.UseSystemPasswordChar = true;
            btnToggleSecret = new Button { Text = "显示", Location = new Point(444, 241), Size = new Size(44, 28) };
            btnToggleSecret.Click += (_, _) => ToggleSecretVisible();
            txtBaseUrl = AddField("接口地址", 508, 222, 456, "https://api.example.com");
            txtContextWindow = AddField("上下文窗口", 16, 294, 472, "例如：200000（留空用默认值）");
            cmbReasoningEffort = AddComboField("推理强度", 508, 294, 456, new[] { "低", "中", "高" });
            txtMaxOutputTokens = AddField("最大输出 Token", 16, 366, 472, "例如：65536（留空用默认值）");
            cmbEndpoint = AddComboField("接口端点", 508, 366, 456, new[] { "/v1/responses", "/v1/chat/completions", "/v1/messages" });

            var extraPanel = new Panel
            {
                Location = new Point(16, 438),
                Size = new Size(948, 44),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250)
            };
            var lblExtra = new Label
            {
                Text = "额外参数 JSON",
                Location = new Point(12, 13),
                Size = new Size(180, 22)
            };
            chkExtraJson = new CheckBox
            {
                Text = "启用",
                Location = new Point(868, 12),
                Size = new Size(64, 22)
            };
            chkExtraJson.CheckedChanged += (_, _) => txtExtraJson.Enabled = chkExtraJson.Checked;
            extraPanel.Controls.Add(lblExtra);
            extraPanel.Controls.Add(chkExtraJson);

            txtExtraJson = new TextBox
            {
                Location = new Point(16, 492),
                Size = new Size(948, 54),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Enabled = false
            };

            var lblNotes = new Label { Text = "备注", Location = new Point(16, 558), Size = new Size(120, 22) };
            txtNotes = new TextBox
            {
                Location = new Point(16, 582),
                Size = new Size(948, 64),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            var testPanel = new Panel
            {
                Location = new Point(16, 658),
                Size = new Size(948, 46),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250)
            };
            var lblTestTitle = new Label
            {
                Text = "模型测试",
                Location = new Point(12, 8),
                Size = new Size(120, 18),
                Font = new Font(Font.FontFamily, 9F, FontStyle.Bold)
            };
            lblTestResult = new Label
            {
                Text = "尚未测试",
                Location = new Point(12, 26),
                Size = new Size(920, 18),
                ForeColor = Color.DimGray
            };
            testPanel.Controls.Add(lblTestTitle);
            testPanel.Controls.Add(lblTestResult);

            Controls.AddRange(new Control[]
            {
                title, subtitle, btnCancel, btnSaveAndTest, btnSave, btnOpenAi, btnAnthropic,
                txtDisplayName, txtModelId, txtApiKey, btnToggleSecret, txtBaseUrl,
                txtContextWindow, cmbReasoningEffort, txtMaxOutputTokens, cmbEndpoint,
                extraPanel, txtExtraJson, lblNotes, txtNotes, testPanel
            });

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private TextBox AddField(string label, int x, int y, int width, string placeholder)
        {
            var lbl = new Label { Text = label, Location = new Point(x, y), Size = new Size(width, 22) };
            var txt = new TextBox { Location = new Point(x, y + 24), Size = new Size(width, 28) };
            txt.PlaceholderText = placeholder;
            Controls.Add(lbl);
            return txt;
        }

        private ComboBox AddComboField(string label, int x, int y, int width, string[] options)
        {
            var lbl = new Label { Text = label, Location = new Point(x, y), Size = new Size(width, 22) };
            var combo = new ComboBox
            {
                Location = new Point(x, y + 24),
                Size = new Size(width, 28),
                DropDownStyle = ComboBoxStyle.DropDown
            };
            combo.Items.AddRange(options);
            Controls.Add(lbl);
            return combo;
        }

        private void LoadProfile(ModelProfile profile)
        {
            SelectProvider(profile.Provider);
            txtDisplayName.Text = profile.DisplayName;
            txtModelId.Text = profile.ModelId;
            txtApiKey.Text = profile.ApiKey;
            txtBaseUrl.Text = profile.BaseUrl;
            txtContextWindow.Text = profile.ContextWindow?.ToString() ?? string.Empty;
            txtMaxOutputTokens.Text = profile.MaxOutputTokens?.ToString() ?? string.Empty;
            cmbReasoningEffort.Text = string.IsNullOrWhiteSpace(profile.ReasoningEffort) ? "高" : profile.ReasoningEffort;
            cmbEndpoint.Text = string.IsNullOrWhiteSpace(profile.Endpoint) ? "/v1/responses" : profile.Endpoint;
            chkExtraJson.Checked = profile.ExtraJsonEnabled;
            txtExtraJson.Enabled = chkExtraJson.Checked;
            txtExtraJson.Text = profile.ExtraJson;
            txtNotes.Text = profile.Notes;
            lblTestResult.Text = string.IsNullOrWhiteSpace(profile.LastTestResult) ? "尚未测试" : profile.LastTestResult;
        }

        private void SelectProvider(string provider)
        {
            selectedProvider = string.Equals(provider, "anthropic", StringComparison.OrdinalIgnoreCase) ? "anthropic" : "openai";
            btnOpenAi.BackColor = selectedProvider == "openai" ? Color.FromArgb(0, 122, 204) : SystemColors.Control;
            btnOpenAi.ForeColor = selectedProvider == "openai" ? Color.White : SystemColors.ControlText;
            btnAnthropic.BackColor = selectedProvider == "anthropic" ? Color.FromArgb(0, 122, 204) : SystemColors.Control;
            btnAnthropic.ForeColor = selectedProvider == "anthropic" ? Color.White : SystemColors.ControlText;

            if (selectedProvider == "anthropic" && string.IsNullOrWhiteSpace(cmbEndpoint.Text))
            {
                cmbEndpoint.Text = "/v1/messages";
            }
            else if (selectedProvider == "openai" && string.IsNullOrWhiteSpace(cmbEndpoint.Text))
            {
                cmbEndpoint.Text = "/v1/responses";
            }
        }

        private void ToggleSecretVisible()
        {
            txtApiKey.UseSystemPasswordChar = !txtApiKey.UseSystemPasswordChar;
            btnToggleSecret.Text = txtApiKey.UseSystemPasswordChar ? "显示" : "隐藏";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!TryReadProfile(out var profile))
            {
                return;
            }

            _modelProfileService.SaveProfile(profile);
            Profile = profile;
            DialogResult = DialogResult.OK;
            Close();
        }

        private async void BtnSaveAndTest_Click(object? sender, EventArgs e)
        {
            if (!TryReadProfile(out var profile))
            {
                return;
            }

            btnSaveAndTest.Enabled = false;
            btnSave.Enabled = false;
            lblTestResult.Text = "正在保存并测试模型...";
            lblTestResult.ForeColor = Color.DimGray;

            try
            {
                _modelProfileService.SaveProfile(profile);
                var result = await _modelProfileService.TestModelAsync(profile);
                profile.LastTestResult = result.Message;
                _modelProfileService.SaveProfile(profile);
                Profile = profile;
                lblTestResult.Text = result.Message;
                lblTestResult.ForeColor = result.Success ? Color.Green : Color.Red;

                if (result.Success)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            finally
            {
                btnSaveAndTest.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private bool TryReadProfile(out ModelProfile profile)
        {
            profile = new ModelProfile();

            var displayName = txtDisplayName.Text.Trim();
            var modelId = txtModelId.Text.Trim();
            if (string.IsNullOrWhiteSpace(displayName))
            {
                MessageBox.Show("请输入显示名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (string.IsNullOrWhiteSpace(modelId))
            {
                MessageBox.Show("请输入模型标识", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (!TryReadOptionalInt(txtContextWindow.Text, "上下文窗口", out var contextWindow))
            {
                return false;
            }

            if (!TryReadOptionalInt(txtMaxOutputTokens.Text, "最大输出 Token", out var maxOutputTokens))
            {
                return false;
            }

            profile = new ModelProfile
            {
                Provider = selectedProvider,
                DisplayName = displayName,
                ModelId = modelId,
                ApiKey = txtApiKey.Text.Trim(),
                BaseUrl = txtBaseUrl.Text.Trim(),
                ContextWindow = contextWindow,
                MaxOutputTokens = maxOutputTokens,
                ReasoningEffort = cmbReasoningEffort.Text.Trim(),
                Endpoint = cmbEndpoint.Text.Trim(),
                ExtraJsonEnabled = chkExtraJson.Checked,
                ExtraJson = txtExtraJson.Text.Trim(),
                Notes = txtNotes.Text.Trim(),
                LastTestResult = lblTestResult.Text.Trim(),
                OriginalDisplayName = string.IsNullOrWhiteSpace(Profile.OriginalDisplayName)
                    ? Profile.DisplayName
                    : Profile.OriginalDisplayName
            };

            return true;
        }

        private static bool TryReadOptionalInt(string value, string fieldName, out int? result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            if (int.TryParse(value.Trim(), out var parsed) && parsed > 0)
            {
                result = parsed;
                return true;
            }

            MessageBox.Show($"{fieldName} 请输入正整数，或留空使用默认值", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private static ModelProfile CreateDefaultProfile()
        {
            return new ModelProfile
            {
                Provider = "openai",
                ReasoningEffort = "高",
                Endpoint = "/v1/responses",
                LastTestResult = "尚未测试"
            };
        }

        private static ModelProfile CloneProfile(ModelProfile profile)
        {
            return new ModelProfile
            {
                Provider = profile.Provider,
                DisplayName = profile.DisplayName,
                ModelId = profile.ModelId,
                ApiKey = profile.ApiKey,
                BaseUrl = profile.BaseUrl,
                ContextWindow = profile.ContextWindow,
                MaxOutputTokens = profile.MaxOutputTokens,
                ReasoningEffort = profile.ReasoningEffort,
                Endpoint = profile.Endpoint,
                ExtraJsonEnabled = profile.ExtraJsonEnabled,
                ExtraJson = profile.ExtraJson,
                Notes = profile.Notes,
                LastTestResult = profile.LastTestResult,
                UpdatedAt = profile.UpdatedAt
            };
        }
    }
}