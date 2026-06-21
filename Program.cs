using Launcher.Models;
using Launcher.Services;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Launcher;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(configPath))
        {
            MessageBox.Show(
                "Файл appsettings.json не найден!",
                "Ошибка конфигурации",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        var config = new ConfigurationBuilder()
            .AddJsonFile(configPath, optional: false, reloadOnChange: false)
            .Build();

        var settings = new LauncherSettings
        {
            ConnectionString = config["ConnectionString"] ?? string.Empty,
            GamePath = config["GamePath"] ?? string.Empty,
            SaveFolder = config["SaveFolder"] ?? "Saves"
        };

        if (string.IsNullOrWhiteSpace(settings.ConnectionString) ||
            string.IsNullOrWhiteSpace(settings.GamePath))
        {
            MessageBox.Show(
                "Не заполнены ConnectionString или GamePath в appsettings.json",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        ApplicationConfiguration.Initialize();

        var (login, password) = LoadCredentials();
        if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(password))
        {
            var logger = new FileLogger(Path.Combine(AppContext.BaseDirectory, "launcher.log"));
            var auth = new AuthService(settings, logger);
            var userId = auth.CheckLoginAsync(login, password).GetAwaiter().GetResult();

            if (userId.HasValue)
            {
                var mainForm = new MainForm(settings);
                mainForm.SetAuthenticatedUserId(userId.Value, login);
                Application.Run(mainForm);
                return;
            }
            else
            {
                DeleteCredentials();
            }
        }

        using (var loginForm = new LoginForm(settings))
        {
            var result = loginForm.ShowDialog();
            if (result == DialogResult.OK && loginForm.AuthenticatedUserId != null)
            {
                var mainForm = new MainForm(settings);
                mainForm.SetAuthenticatedUserId(loginForm.AuthenticatedUserId.Value, loginForm.Login ?? string.Empty);
                Application.Run(mainForm);
            }
            else
            {
                return;
            }
        }
    }

    private static (string login, string password) LoadCredentials()
    {
        try
        {
            var file = Path.Combine(AppContext.BaseDirectory, "remember_me.dat");
            if (!File.Exists(file)) return (string.Empty, string.Empty);

            byte[] encrypted = File.ReadAllBytes(file);
            byte[] bytes = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            string data = Encoding.UTF8.GetString(bytes);

            var parts = data.Split('\x01');
            if (parts.Length == 2)
                return (parts[0], parts[1]);

            return (string.Empty, string.Empty);
        }
        catch
        {
            return (string.Empty, string.Empty);
        }
    }

    private static void DeleteCredentials()
    {
        try
        {
            var file = Path.Combine(AppContext.BaseDirectory, "remember_me.dat");
            if (File.Exists(file))
                File.Delete(file);
        }
        catch
        {
        }
    }
}

