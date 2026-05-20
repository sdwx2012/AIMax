using System;

namespace AIMax.Services
{
    /// <summary>
    /// 主题服务
    /// </summary>
    public class ThemeService
    {
        private readonly ConfigService _configService;

        public ThemeService(ConfigService configService)
        {
            _configService = configService;
        }

        /// <summary>
        /// 应用主题
        /// </summary>
        public void ApplyTheme(System.Windows.Forms.Form form, string theme)
        {
            switch (theme)
            {
                case "深色":
                    ApplyDarkTheme(form);
                    break;
                case "浅色":
                    ApplyLightTheme(form);
                    break;
                case "跟随系统":
                default:
                    ApplySystemTheme(form);
                    break;
            }
        }

        private void ApplyDarkTheme(System.Windows.Forms.Form form)
        {
            var bgColor = Color.FromArgb(30, 30, 30);
            var textColor = Color.FromArgb(220, 220, 220);
            var controlColor = Color.FromArgb(45, 45, 45);
            var borderColor = Color.FromArgb(60, 60, 60);

            form.BackColor = bgColor;
            form.ForeColor = textColor;

            foreach (var control in form.Controls)
            {
                ApplyThemeToControl(control, bgColor, textColor, controlColor, borderColor);
            }
        }

        private void ApplyLightTheme(System.Windows.Forms.Form form)
        {
            var bgColor = Color.White;
            var textColor = Color.Black;
            var controlColor = Color.FromArgb(240, 240, 240);
            var borderColor = Color.FromArgb(200, 200, 200);

            form.BackColor = bgColor;
            form.ForeColor = textColor;

            foreach (var control in form.Controls)
            {
                ApplyThemeToControl(control, bgColor, textColor, controlColor, borderColor);
            }
        }

        private void ApplySystemTheme(System.Windows.Forms.Form form)
        {
            var isDarkMode = IsDarkModeEnabled();
            if (isDarkMode)
            {
                ApplyDarkTheme(form);
            }
            else
            {
                ApplyLightTheme(form);
            }
        }

        private bool IsDarkModeEnabled()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var value = key?.GetValue("AppsUseLightTheme");
                    return value != null && value.ToString() == "0";
                }
            }
            catch
            {
                return false;
            }
        }

        private void ApplyThemeToControl(object control, Color bgColor, Color textColor, Color controlColor, Color borderColor)
        {
            if (control is System.Windows.Forms.Form form)
            {
                form.BackColor = bgColor;
                form.ForeColor = textColor;
            }

            if (control is System.Windows.Forms.Control ctrl)
            {
                ctrl.BackColor = controlColor;
                ctrl.ForeColor = textColor;

                if (ctrl is System.Windows.Forms.ListView listView)
                {
                    listView.BackColor = controlColor;
                    listView.ForeColor = textColor;
                }

                if (ctrl is System.Windows.Forms.DataGridView dgv)
                {
                    dgv.BackgroundColor = controlColor;
                    dgv.ForeColor = textColor;
                    dgv.GridColor = borderColor;
                }

                if (ctrl is System.Windows.Forms.TextBox textBox)
                {
                    textBox.BackColor = controlColor;
                    textBox.ForeColor = textColor;
                    textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                }

                if (ctrl is System.Windows.Forms.ComboBox comboBox)
                {
                    comboBox.BackColor = controlColor;
                    comboBox.ForeColor = textColor;
                }

                if (ctrl is System.Windows.Forms.Button button)
                {
                    button.BackColor = controlColor;
                    button.ForeColor = textColor;
                }

                if (ctrl is System.Windows.Forms.MenuStrip menuStrip)
                {
                    menuStrip.BackColor = controlColor;
                    menuStrip.ForeColor = textColor;
                }

                if (ctrl is System.Windows.Forms.StatusStrip statusStrip)
                {
                    statusStrip.BackColor = controlColor;
                    statusStrip.ForeColor = textColor;
                }

                if (ctrl is System.Windows.Forms.TabPage tabPage)
                {
                    tabPage.BackColor = bgColor;
                    tabPage.ForeColor = textColor;
                }

                if (ctrl is System.Windows.Forms.TabControl tabControl)
                {
                    tabControl.BackColor = controlColor;
                }

                if (ctrl is System.Windows.Forms.Panel panel)
                {
                    panel.BackColor = controlColor;
                }

                if (ctrl is System.Windows.Forms.GroupBox groupBox)
                {
                    groupBox.BackColor = controlColor;
                    groupBox.ForeColor = textColor;
                }

                foreach (System.Windows.Forms.Control child in ctrl.Controls)
                {
                    ApplyThemeToControl(child, bgColor, textColor, controlColor, borderColor);
                }
            }
        }
    }
}