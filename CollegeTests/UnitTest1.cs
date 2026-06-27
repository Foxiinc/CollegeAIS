using AIS.WebApi.Data;
using AIS.WebApi.Models;
using AIS.WebApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CollegeTests;

public class GreetingTests
{
    private readonly GreetingService _service = new();

    [Theory]
    [InlineData(9, 0, "Доброе утро")]
    [InlineData(8, 30, "Доброе утро")]
    [InlineData(12, 0, "Добрый день")]
    [InlineData(17, 30, "Добрый день")]
    [InlineData(18, 0, "Добрый вечер")]
    [InlineData(19, 30, "Добрый вечер")]
    public void GetGreeting_ReturnsExpected(int hour, int minute, string expected)
    {
        var time = new DateTime(2026, 1, 15, hour, minute, 0);
        Assert.Equal(expected, _service.GetGreeting(time));
    }

    [Fact]
    public void GetGreeting_OutsideHours_ReturnsHello()
    {
        var time = new DateTime(2026, 1, 15, 22, 0, 0);
        Assert.Equal("Здравствуйте", _service.GetGreeting(time));
    }
}

public class CaptchaTests
{
    [Fact]
    public void Generate_ReturnsSixUppercaseOrDigits()
    {
        var captcha = new CaptchaService().Generate();
        Assert.Equal(6, captcha.Length);
        Assert.Matches("^[A-Z0-9]{6}$", captcha);
    }
}

public class AuthServiceTests
{
    private static AuthService CreateService(AppDbContext db)
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        return new AuthService(db, cache, new CaptchaService());
    }

    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);
        db.Roles.Add(new Role { RoleID = 1, RoleName = "Admin" });
        db.Employees.Add(new Employee
        {
            EmployeeID = 1,
            LastName = "Иванов",
            FirstName = "Иван",
            Email = "a@mail.com",
            Login = "admin",
            Password = "admin123",
            RoleID = 1
        });
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsSuccess()
    {
        await using var db = CreateDb();
        var service = CreateService(db);
        var result = await service.LoginAsync(new LoginRequest { Login = "admin", Password = "admin123" });
        Assert.True(result.Success);
    }

    [Fact]
    public async Task Login_FirstFailure_RequiresCaptcha()
    {
        await using var db = CreateDb();
        var service = CreateService(db);
        var result = await service.LoginAsync(new LoginRequest { Login = "admin", Password = "wrong" });
        Assert.False(result.Success);
        Assert.True(result.RequiresCaptcha);
        Assert.NotNull(result.CaptchaText);
    }

    [Fact]
    public async Task Login_SecondFailure_LocksOut()
    {
        await using var db = CreateDb();
        var service = CreateService(db);
        await service.LoginAsync(new LoginRequest { Login = "admin", Password = "wrong" });
        var result = await service.LoginAsync(new LoginRequest { Login = "admin", Password = "wrong", CaptchaInput = "XXXXXX" });
        Assert.Equal(423, result.StatusCode);
        Assert.Equal(10, result.LockoutSecondsRemaining);
    }

    [Fact]
    public void MapRoleDisplay_ReturnsRussianNames()
    {
        Assert.Equal("Администратор", AuthService.MapRoleDisplay("Admin"));
        Assert.Equal("Преподаватель", AuthService.MapRoleDisplay("Teacher"));
        Assert.Equal("Заведующий отделением", AuthService.MapRoleDisplay("DepartmentHead"));
    }
}
