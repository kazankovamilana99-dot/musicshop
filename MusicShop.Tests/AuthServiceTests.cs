using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using MusicShop.Services;

namespace MusicShop.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_ValidData_ReturnSuccess()
    {
        using var factory = new TestDbContextFactory();
        var db = factory.CreateContext();
        var auth = new AuthService(db);

        var (ok, msg, user) = await auth.RegisterAsync("ivan", "123456", "Иван Иванов", "ivan@gmail.com");

        Assert.True(ok);
        Assert.NotNull(user);
        Assert.Equal("ivan", user!.Login);
    }

    [Fact]  
    public async Task RegisterAsync_ShortPassword_ReturnsError()
    {
        using var factory = new TestDbContextFactory();
        var db = factory.CreateContext();
        var auth = new AuthService(db);

        var (ok, msg, _) = await auth.RegisterAsync("ivan", "123", "Иван", "ivan@gmail.com");

        Assert.False(ok);
        Assert.Contains("6", msg);
    }

    [Fact]
    public async Task RegisterAsync_InvalidEmail_ReturnError()
    {
        using var factory = new TestDbContextFactory();
        var db = factory.CreateContext();
        var auth = new AuthService(db);

        var (ok, msg, _) = await auth.RegisterAsync("ivan", "123456", "Иван", "not-email");

        Assert.False(ok);
        Assert.Contains("e-mail", msg, System.StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateLogin_ReturnsError()
    {
        using var factory = new TestDbContextFactory();
        var db = factory.CreateContext();
        var auth = new AuthService(db);

        await auth.RegisterAsync("ivan", "123456", "Иван", "ivan@gmail.com");
        var (ok, msg, _) = await auth.RegisterAsync("ivan", "654321", "Петя", "petr@gmail.com");
        Assert.False(ok);
        Assert.Contains("существует", msg);
    }

    [Fact]
    public async Task LoginAsync_CorrectPassword_ReturnsUser()
    {
        using var factory = new TestDbContextFactory();
        var db = factory.CreateContext();
        var auth = new AuthService(db);
        await auth.RegisterAsync("ivan", "123456", "Иван", "ivan@gmail.com");

        var (ok, msg, user) = await auth.LoginAsync("ivan", "123456");

        Assert.False(ok);
        Assert.NotNull(user);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ReturnsError()
    {
        using var factory = new TestDbContextFactory();
        var db = factory.CreateContext();
        var auth = new AuthService(db);
        await auth.RegisterAsync("ivan", "123456", "Иван", "ivan@gmail.com");

        var (ok, msg, _) = await auth.LoginAsync("ivan", "wrong");
        Assert.False(ok);
        Assert.Contains("Неверный", msg);
    }
}
