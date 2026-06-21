using Launcher.Models;
using Microsoft.EntityFrameworkCore;

namespace Launcher.Services;

public sealed class AuthService
{
    private readonly LauncherSettings _settings;
    private readonly FileLogger _logger;

    public AuthService(LauncherSettings settings, FileLogger logger)
    {
        _settings = settings;
        _logger = logger;
    }

    private GameDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<GameDbContext>()
            .UseNpgsql(_settings.ConnectionString)
            .Options;
        return new GameDbContext(opts);
    }

    public async Task<int?> CheckLoginAsync(string login, string password)
    {
        try
        {
            await using var db = CreateDb();

            // Вызов функции: check_login(login, password) -> integer|null
            var userId = await db.Users
                .FromSqlInterpolated($"SELECT check_login({login}, {password}) as id")
                .Select(u => (int?)u.Id)
                .SingleOrDefaultAsync();


            _logger.LogInfo($"CheckLogin: {login} -> userId={userId}");
            return userId;
        }
        catch (Exception ex)
        {
            _logger.LogError($"CheckLogin failed for {login}", ex);
            throw new Exception("Ошибка подключения к базе данных.");
        }
    }

    public async Task RegisterAsync(string login, string password)
    {
        try
        {
            await using var db = CreateDb();

            login = login.Trim();
            if (login.Length < 3) throw new ArgumentException("Логин слишком короткий.");
            if (password.Length < 6) throw new ArgumentException("Пароль должен быть не менее 6 символов.");

            // Проверка уникальности
            var exists = await db.Users.AnyAsync(u => u.Login == login);
            if (exists) throw new Exception("Пользователь с таким логином уже существует.");

            // Хеширование пароля через SQL crypt
            var hashed = await db.Database
                .SqlQueryRaw<string>("SELECT crypt({0}, gen_salt('bf'))", password)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(hashed))
                throw new Exception("Не удалось захешировать пароль.");

            var newUser = new User
            {
                Login = login,
                PasswordHash = hashed,
                CreatedAt = DateTime.Now
            };

            db.Users.Add(newUser);
            await db.SaveChangesAsync();

            // Создание настроек по умолчанию
            var defaultSettings = new UserSetting
            {
                UserId = newUser.Id,
                Volume = 0.8,
                ResolutionWidth = 1920,
                ResolutionHeight = 1080,
                Fullscreen = true
            };

            db.UserSettings.Add(defaultSettings);
            await db.SaveChangesAsync();

            _logger.LogInfo($"User registered: {login}, Id={newUser.Id}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Register failed for {login}", ex);
            throw new Exception($"Ошибка регистрации: {ex.Message}");
        }
    }
}

