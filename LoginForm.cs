using Launcher.Services;
using System.Security.Cryptography;
using System.Text;

namespace Launcher;

public partial class LoginForm : Form
{
    private readonly LauncherSettings _settings;
    
    private Models.GameDbContext CreateDbContext() => new Models.GameDbContext
    {
    };

    private readonly FileLogger _logger;

    public int? AuthenticatedUserId { get; private set; }
    public string? Login { get; private set; }

    private TextBox loginBox = null!;
    private TextBox passBox = null!;
    private TextBox msgBox = null!;
    private Label progressLabel = null!;
    private CheckBox rememberCheckBox = null!;

    private static readonly string CredentialsFilePath =
        Path.Combine(AppContext.BaseDirectory, "remember_me.dat");

    public LoginForm(LauncherSettings settings)
    {
        _settings = settings;
        _logger = new FileLogger(Path.Combine(AppContext.BaseDirectory, "launcher.log"));

        Text = "Launcher - Вход";
        Width = 540;
        Height = 480;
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
            Text = "Вход в лаунчер",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Left = 20,
            Top = 12,
            AutoSize = true
        };
        headerPanel.Controls.Add(titleLabel);
        Controls.Add(headerPanel);

        Controls.Add(new Label { Left = 30, Top = 85, Width = 100, Text = "Логин:", ForeColor = Color.White, Font = new Font("Segoe UI", 11) });
        loginBox = new TextBox
        {
            Left = 150, Top = 80, Width = 340, Height = 30,
            BackColor = Color.FromArgb(60, 60, 65), ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12),
            Name = "LoginBox"
        };
        Controls.Add(loginBox);

        Controls.Add(new Label { Left = 30, Top = 135, Width = 100, Text = "Пароль:", ForeColor = Color.White, Font = new Font("Segoe UI", 11) });
        passBox = new TextBox
        {
            Left = 150, Top = 130, Width = 340, Height = 30,
            BackColor = Color.FromArgb(60, 60, 65), ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 12),
            UseSystemPasswordChar = true, Name = "PasswordBox"
        };
        Controls.Add(passBox);

        var btnLogin = new Button
        {
            Left = 150, Top = 185, Width = 120, Height = 40,
            Text = "Войти",
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderColor = Color.FromArgb(0, 120, 215), BorderSize = 1 },
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        Controls.Add(btnLogin);

        var btnRegister = new Button
        {
            Left = 290, Top = 185, Width = 130, Height = 40,
            Text = "Регистрация",
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderColor = Color.FromArgb(255, 180, 0), BorderSize = 1 },
            BackColor = Color.FromArgb(255, 180, 0),
            ForeColor = Color.Black,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        Controls.Add(btnRegister);

        var btnExit = new Button
        {
            Left = 150, Top = 240, Width = 100, Height = 35,
            Text = "Закрыть",
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderColor = Color.FromArgb(180, 50, 50), BorderSize = 1 },
            BackColor = Color.FromArgb(180, 50, 50),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10)
        };
        Controls.Add(btnExit);

        rememberCheckBox = new CheckBox
        {
            Left = 150, Top = 285, Width = 200,
            Text = "Запомнить меня",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10),
            BackColor = Color.FromArgb(30, 30, 35),
            FlatStyle = FlatStyle.Flat,
            Checked = File.Exists(CredentialsFilePath)
        };
        Controls.Add(rememberCheckBox);

        msgBox = new TextBox
        {
            Left = 30, Top = 315, Width = 460, Height = 100,
            BackColor = Color.FromArgb(45, 45, 50),
            ForeColor = Color.LightGray,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9),
            Multiline = true, ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Name = "MessageBox"
        };
        Controls.Add(msgBox);

        progressLabel = new Label
        {
            Left = 30, Top = 425, Width = 460, Height = 20,
            ForeColor = Color.LightBlue,
            Font = new Font("Segoe UI", 9, FontStyle.Italic),
            Text = "Введите логин и пароль",
            Name = "ProgressLabel"
        };
        Controls.Add(progressLabel);

        btnExit.Click += (_, _) => Close();
        btnRegister.Click += (_, _) =>
        {
            using var regForm = new RegisterForm(_settings);
            regForm.ShowDialog(this);
        };
        btnLogin.Click += async (_, _) => await DoLoginAsync();

        Load += async (s, e) =>
        {
            var creds = LoadCredentials();
            if (creds != null)
            {
                loginBox.Text = creds.Value.login;
                passBox.Text = creds.Value.password;
                await DoLoginAsync();
            }
        };
    }

    private async Task DoLoginAsync()
    {
        msgBox.Text = "";
        progressLabel.Text = "⏳ Проверка...";

        var login = loginBox.Text.Trim();
        var password = passBox.Text;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
        {
            msgBox.Text = "⚠️ Введите логин и пароль.";
            progressLabel.Text = "Ошибка ввода";
            return;
        }

        try
        {
            progressLabel.Text = "⏳ Проверка входа...";
            var auth = new AuthService(_settings, _logger);
            var userId = await auth.CheckLoginAsync(login, password);

            if (userId == null)
            {
                msgBox.Text = "❌ Неверный логин или пароль.";
                progressLabel.Text = "Ошибка аутентификации";
                return;
            }

            AuthenticatedUserId = userId.Value;
            Login = login;

            if (rememberCheckBox.Checked)
                SaveCredentials(login, password);
            else
                DeleteCredentials();

            DialogResult = DialogResult.OK;
            Hide();
            Close();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Login failed: {ex.Message}");
            msgBox.Text = $"⚠️ Ошибка: {ex.Message}";
            progressLabel.Text = "Ошибка сервера";
        }
    }

    private void SaveCredentials(string login, string password)
    {
        try
        {
            string data = $"{login}\x01{password}";
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            byte[] encrypted = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(CredentialsFilePath, encrypted);
        }
        catch (Exception ex)
        {
            _logger.LogError($"SaveCredentials failed: {ex.Message}");
        }
    }

    private (string login, string password)? LoadCredentials()
    {
        try
        {
            if (!File.Exists(CredentialsFilePath)) return null;
            byte[] encrypted = File.ReadAllBytes(CredentialsFilePath);
            byte[] bytes = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            string data = Encoding.UTF8.GetString(bytes);
            var parts = data.Split('\x01');
            return parts.Length == 2 ? (parts[0], parts[1]) : null;
        }
        catch
        {
            return null;
        }
    }

    private void DeleteCredentials()
    {
        try
        {
            if (File.Exists(CredentialsFilePath)) File.Delete(CredentialsFilePath);
        }
        catch (Exception ex)
        {
            _logger.LogError("DeleteCredentials failed", ex);
        }
    }
}

