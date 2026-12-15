using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MusicShop.Data;
using MusicShop.Services;

namespace MusicShop;

    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; } = null!;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var sc = new ServiceCollection();

            sc.AddDbContext<AppDbContext>();

            sc.AddSingleton<AuthService>();
            sc.AddSingleton<AudioService>();
            sc.AddSingleton<CsvExportService>();

        Services = sc.BuildServiceProvider();

            using (var scope = Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();
            }
            new MainWindow().Show();
        }
    }
