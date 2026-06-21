using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Launcher;

public sealed class MainForm : Form
{
    private readonly LauncherSettings _settings;

    private readonly Label _label;
    private readonly Button _btnClose;
    private readonly Button _btnBrowse;
    private readonly Button _btnPlay;
    private readonly TextBox _txtGamePath;

    public int AuthenticatedUserId { get; private set; }
    public string AuthenticatedLogin { get; private set; } = string.Empty;

    public MainForm(LauncherSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));

        Text = "Launcher";
        Width = 780;
        Height = 430;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(30, 30, 35);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Color.FromArgb(45, 45, 50)
        };

        var title = new Label
        {
            Text = "Добро пожаловать",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Left = 20,
            Top = 12,
            AutoSize = true
        };
        header.Controls.Add(title);

        _label = new Label
        {
            Left = 30,
            Top = 95,
            Width = 710,
            Height = 60,
            ForeColor = Color.LightGray,
            Font = new Font("Segoe UI", 11),
            Text = ""
        };

        var lblGamePath = new Label
        {
            Left = 30,
            Top = 165,
            Width = 140,
            Height = 20,
            Text = "Путь к игре:",
            ForeColor = Color.LightGray,
            Font = new Font("Segoe UI", 10)
        };

        _txtGamePath = new TextBox
        {
            Left = 170,
            Top = 160,
            Width = 500,
            Height = 30,
            BackColor = Color.FromArgb(60, 60, 65),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Text = _settings.GamePath ?? string.Empty
        };

        _btnBrowse = new Button
        {
            Left = 680,
            Top = 158,
            Width = 60,
            Height = 32,
            Text = "…",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };
        _btnBrowse.FlatAppearance.BorderSize = 0;
        _btnBrowse.Click += (_, _) => BrowseGameExe();

        _btnPlay = new Button
        {
            Left = 30,
            Top = 220,
            Width = 220,
            Height = 45,
            Text = "Запустить игру",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 180, 80),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        _btnPlay.FlatAppearance.BorderSize = 0;
        _btnPlay.Click += (_, _) => LaunchGame();

        _btnClose = new Button
        {
            Left = 270,
            Top = 220,
            Width = 140,
            Height = 45,
            Text = "Выход",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(180, 50, 50),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };
        _btnClose.FlatAppearance.BorderSize = 1;
        _btnClose.FlatAppearance.BorderColor = Color.FromArgb(180, 50, 50);
        _btnClose.Click += (_, _) => Close();

        Controls.Add(header);
        Controls.Add(_label);
        Controls.Add(lblGamePath);
        Controls.Add(_txtGamePath);
        Controls.Add(_btnBrowse);
        Controls.Add(_btnPlay);
        Controls.Add(_btnClose);
    }

    private void BrowseGameExe()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Выберите exe игры",
            Filter = "Executable (*.exe)|*.exe",
            Multiselect = false,
            InitialDirectory = !string.IsNullOrWhiteSpace(_txtGamePath.Text) && Directory.Exists(Path.GetDirectoryName(_txtGamePath.Text))
                ? Path.GetDirectoryName(_txtGamePath.Text)
                : AppContext.BaseDirectory
        };

        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            _txtGamePath.Text = ofd.FileName;
        }
    }

    private void LaunchGame()
    {
        var gameExe = _txtGamePath.Text.Trim();
        if (string.IsNullOrWhiteSpace(gameExe))
        {
            MessageBox.Show("Укажите путь к игре (exe).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!File.Exists(gameExe))
        {
            MessageBox.Show($"Файл не найден:\r\n{gameExe}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = gameExe,
                WorkingDirectory = Path.GetDirectoryName(gameExe) ?? AppContext.BaseDirectory,
                UseShellExecute = true,
                Arguments = BuildGameArguments(gameExe)
            };

            Process.Start(psi);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось запустить игру:\r\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string BuildGameArguments(string gameExe)
    {
        // Передаем в Unity командной строкой.
        // В Unity это будет прочитано LauncherLinkBootstrap.

        // saveFolder лучше всего передать как значение/контейнер.
        // Сейчас в appsettings.json это просто "Saves", так что передаем как есть.
        // (Unity дальше может использовать это для нейминга/подпапки.)
        var saveFolder = _settings.SaveFolder ?? "Saves";

        string Quote(string s) => s == null ? "\"\"" : $"\"{s.Replace("\"", "\\\"") }\"";

        return "--launcherUserId=" + AuthenticatedUserId +
               " --launcherLogin=" + Quote(AuthenticatedLogin) +
               " --saveFolder=" + Quote(saveFolder);
    }

    public void SetAuthenticatedUserId(int userId, string login)
    {
        AuthenticatedUserId = userId;
        AuthenticatedLogin = login ?? string.Empty;
        _label.Text = $"Авторизован: {AuthenticatedLogin} (id: {AuthenticatedUserId})";
    }
}

