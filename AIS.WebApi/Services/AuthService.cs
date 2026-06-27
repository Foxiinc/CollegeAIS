using AIS.WebApi.Data;
using AIS.WebApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AIS.WebApi.Services;

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? CaptchaInput { get; set; }
}

public class LoginResult
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public bool RequiresCaptcha { get; set; }
    public string? CaptchaText { get; set; }
    public int? LockoutSecondsRemaining { get; set; }
    public object? User { get; set; }
}

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly CaptchaService _captcha;

    public AuthService(AppDbContext db, IMemoryCache cache, CaptchaService captcha)
    {
        _db = db;
        _cache = cache;
        _captcha = captcha;
    }

    public async Task<LoginResult> LoginAsync(LoginRequest request)
    {
        var login = request.Login.Trim();
        var failKey = $"auth:fail:{login}";
        var captchaKey = $"auth:captcha:{login}";
        var lockKey = $"auth:lock:{login}";

        if (_cache.TryGetValue(lockKey, out DateTime lockoutEnd))
        {
            var remaining = (int)Math.Ceiling((lockoutEnd - DateTime.UtcNow).TotalSeconds);
            if (remaining > 0)
            {
                return new LoginResult
                {
                    Success = false,
                    StatusCode = 423,
                    Message = $"Вход заблокирован на {remaining} сек.",
                    LockoutSecondsRemaining = remaining
                };
            }
            _cache.Remove(lockKey);
        }

        var employee = await _db.Employees
            .Include(e => e.Role)
            .FirstOrDefaultAsync(e => e.Login == login);

        if (employee == null || employee.Password != request.Password)
        {
            return await HandleFailedLoginAsync(login, failKey, captchaKey, lockKey, request);
        }

        var failCount = _cache.Get<int?>(failKey) ?? 0;
        if (failCount > 0)
        {
            if (!_cache.TryGetValue(captchaKey, out string? expectedCaptcha))
            {
                var newCaptcha = _captcha.Generate();
                _cache.Set(captchaKey, newCaptcha, TimeSpan.FromMinutes(10));
                return new LoginResult
                {
                    Success = false,
                    StatusCode = 400,
                    Message = "Требуется ввод CAPTCHA",
                    RequiresCaptcha = true,
                    CaptchaText = newCaptcha
                };
            }

            var input = (request.CaptchaInput ?? "").Trim().ToUpperInvariant();
            if (!string.Equals(input, expectedCaptcha, StringComparison.Ordinal))
            {
                return await HandleFailedLoginAsync(login, failKey, captchaKey, lockKey, request, captchaRequired: true);
            }
        }

        _cache.Remove(failKey);
        _cache.Remove(captchaKey);
        _cache.Remove(lockKey);

        var roleName = employee.Role?.RoleName ?? "Admin";
        var fio = $"{employee.LastName} {employee.FirstName} {employee.MiddleName}".Trim();

        return new LoginResult
        {
            Success = true,
            StatusCode = 200,
            User = new
            {
                employeeId = employee.EmployeeID,
                fio,
                role = roleName,
                roleDisplay = MapRoleDisplay(roleName),
                login = employee.Login
            }
        };
    }

    private Task<LoginResult> HandleFailedLoginAsync(
        string login,
        string failKey,
        string captchaKey,
        string lockKey,
        LoginRequest request,
        bool captchaRequired = false)
    {
        var failCount = _cache.Get<int?>(failKey) ?? 0;
        failCount++;
        _cache.Set(failKey, failCount, TimeSpan.FromMinutes(30));

        if (failCount >= 2 || captchaRequired)
        {
            var lockoutEnd = DateTime.UtcNow.AddSeconds(10);
            _cache.Set(lockKey, lockoutEnd, TimeSpan.FromSeconds(10));
            _cache.Remove(captchaKey);

            return Task.FromResult(new LoginResult
            {
                Success = false,
                StatusCode = 423,
                Message = "Неверный логин, пароль или CAPTCHA. Вход заблокирован на 10 сек.",
                LockoutSecondsRemaining = 10
            });
        }

        var captcha = _captcha.Generate();
        _cache.Set(captchaKey, captcha, TimeSpan.FromMinutes(10));

        return Task.FromResult(new LoginResult
        {
            Success = false,
            StatusCode = 400,
            Message = "Неверный логин или пароль",
            RequiresCaptcha = true,
            CaptchaText = captcha
        });
    }

    public static string MapRoleDisplay(string roleName) => roleName switch
    {
        "Admin" => "Администратор",
        "Teacher" => "Преподаватель",
        "DepartmentHead" => "Заведующий отделением",
        _ => roleName
    };
}
