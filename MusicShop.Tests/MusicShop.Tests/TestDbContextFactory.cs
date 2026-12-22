using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MusicShop.Data; 

namespace MusicShop.Tests.MusicShop.Tests;

public class TestDbContextFactory : IDisposable
{
    private readonly DbContextOptions<AppContext> _options;
    private readonly SqliteConnection _connection;

    public TestDbContextFactory()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<AppContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new AppDbContext(_options);
        context.Database.EnsureCreated();
    }

    public AppContext CreateContext() => AppDbContext(_options);

    public void Dispose()
    {
        _connection.Dispose();
    }
}
