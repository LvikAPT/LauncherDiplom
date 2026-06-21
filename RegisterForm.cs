using Launcher.Services;

namespace Launcher;

public partial class RegisterForm : Form
{
    private readonly LauncherSettings _settings;
    private readonly FileLogger _logger;

    private TextBox loginBox = null!;
    private TextBox passBox = null!;
    private TextBox pass2Box = null!;
    private TextBox msgBox = null!;
    private Label progressLabel = null!;

    public RegisterForm(LauncherSettings settings)
    {
        _settings = settings;
        _logger = new FileLogger(Path.Combine(AppContext.BaseDirectory, "launcher.log"));

        Text = "Launcher - Регистрация";
        Width = 540;
        Height = 500;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(30, 30, 35);

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Color.FromArgb(45, 45, 50)
        };
        var titleLabel = new Label
        {
            Text = "Регистрация в лаунчере",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Left = 20,
            Top = 12,
            AutoSize = true
        };
        headerPanel.Controls.Add(titleLabel);
        Controls.Add(headerPanel);

        Controls.Add(new Label { Left = 30, Top = 85, Width = 110, Text = "Логин:", ForeColor = Color.White, Font = new Font("Segoe UI", 11) });
        loginBox = new TextBox
        {
            Left = 150, Top = 80, Width = 340, Height = 30,
            BackColor = Color.FromArgb(60, 60, 65), ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12),
            Name = "LoginBox"
        };
        Controls.Add(loginBox);

        Controls.Add(new Label { Left = 30, Top = 135, Width = 110, Text = "Пароль:", ForeColor = Color.White, Font = new Font("Segoe UI", 11) });
        passBox = new TextBox
        {
            Left = 150, Top = 130, Width = 340, Height = 30,
            BackColor = Color.FromArgb(60, 60, 65), ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12),
            UseSystemPasswordChar = true, Name = "PasswordBox"
        };
        Controls.Add(passBox);

        Controls.Add(new Label { Left = 30, Top = 185, Width = 110, Text = "Подтверждение:", ForeColor = Color.White, Font = new Font("Segoe UI", 11) });
        pass2Box = new TextBox
        {
            Left = 150, Top = 180, Width = 340, Height = 30,
            BackColor = Color.FromArgb(60, 60, 65), ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12),
            UseSystemPasswordChar = true, Name = "Password2Box"
        };
        Controls.Add(pass2Box);

        var btnCreate = new Button
        {
            Left = 150, Top = 235, Width = 160, Height = 40,
            Text = "Создать аккаунт",
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderColor = Color.FromArgb(0, 180, 80), BorderSize = 1 },
            BackColor = Color.FromArgb(0, 180, 80),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        Controls.Add(btnCreate);

        var btnCancel = new Button
        {
            Left = 330, Top = 235, Width = 110, Height = 40,
            Text = "Отмена",
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderColor = Color.FromArgb(180, 50, 50), BorderSize = 1 },
            BackColor = Color.FromArgb(180, 50, 50),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        Controls.Add(btnCancel);

        msgBox = new TextBox
        {
            Left = 30, Top = 295, Width = 460, Height = 120,
            BackColor = Color.FromArgb(45, 45, 50), ForeColor = Color.LightGray,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9),
            Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
            Name = "MessageBox"
        };
        Controls.Add(msgBox);

        progressLabel = new Label
        {
            Left = 30, Top = 425, Width = 460, Height = 20,
            ForeColor = Color.LightBlue,
            Font = new Font("Segoe UI", 9, FontStyle.Italic),
            Text = "Введите данные для регистрации",
            Name = "ProgressLabel"
        };
        Controls.Add(progressLabel);

        btnCancel.Click += (_, _) => Close();
        btnCreate.Click += async (_, _) => await DoRegisterAsync();
    }

    private async Task DoRegisterAsync()
    {
        msgBox.Text = "";
        progressLabel.Text = "⏳ Проверка данных...";

        var login = loginBox.Text.Trim();
        var p1 = passBox.Text;
        var p2 = pass2Box.Text;

        if (string.IsNullOrWhiteSpace(login))
        {
            msgBox.Text = "⚠️ Введите логин.";
            progressLabel.Text = "Ошибка ввода";
            return;
        }
        if (string.IsNullOrEmpty(p1))
        {
            msgBox.Text = "⚠️ Введите пароль.";
            progressLabel.Text = "Ошибка ввода";
            return;
        }
        if (p1 != p2)
        {
            msgBox.Text = "⚠️ Пароли не совпадают.";
            progressLabel.Text = "Ошибка ввода";
            return;
        }

        try
        {
            progressLabel.Text = "⏳ Создание аккаунта...";
            var auth = new AuthService(_settings, _logger);
            await auth.RegisterAsync(login, p1);

            msgBox.Text = "✅ Регистрация успешна! Теперь войдите.";
            progressLabel.Text = "Готово";
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _logger.LogError("Register failed", ex);
            msgBox.Text = $"❌ Ошибка: {ex.Message}";
            progressLabel.Text = "Ошибка регистрации";
        }
    }
}

