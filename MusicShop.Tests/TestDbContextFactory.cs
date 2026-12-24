using System;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MusicShop.Data; 

namespace MusicShop.Tests;

public class TestDbContextFactory : IDisposable
{
    private readonly SqliteConnection _keepAlive;
    private readonly DbContextOptions<AppDbContext> _options;

    public TestDbContextFactory()
    {
        //_connection = new SqliteConnection("Filename=:memory:");
        //_connection.Open();
        
        var connectionString = $"Data Source=file:memdb{Guid.NewGuid():N}?mode=memory&cache=shared";

        _keepAlive = new SqliteConnection(connectionString) ;
        _keepAlive.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connectionString)
            .Options;

        using var context = new AppDbContext(_options);
        //context.Database.OpenConnection();
        context.Database.EnsureCreated();
    }

    public AppDbContext CreateContext() => new AppDbContext(_options);

    public void Dispose()
    {
        _keepAlive.Dispose();
    }
}
