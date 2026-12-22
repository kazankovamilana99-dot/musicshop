using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MusicShop.Models;

namespace MusicShop.Data;

public class AppDbContext : DbContext
{
    public AppDbContext() { } //для теста
    public AppDbContext(DbContextOptions options) : base(options) { }
    
  
    public DbSet<User> Users => Set<User>();
    public DbSet<Instrument> Instruments => Set<Instrument>();
    public DbSet<Purchase> Purchases => Set<Purchase>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=musicshop.db");

        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=musicshop.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Instrument>().HasData(
            new Instrument
            {
                Id = 1,
                Name = "Акустическая гитара",
                Category = "Струнные",
                Price = 15000m,
                Description = "Классическая акустическая гитара со струнами из металла.",
                Stock = 5,
                ImagePath = "guitar.png",
                AudioPath = "guitar.mp3"
            },
            new Instrument
            {
                Id = 2,
                Name = "Пианино",
                Category = "Клавишные",
                Price = 100000m,
                Description = "88 клавиш, многослойное сэмплирование концертного рояля и компактный корпус для дома или студии.",
                Stock = 2,
                ImagePath = "piano.png",
                AudioPath = "piano.mp3"
            },
            new Instrument
            {
                Id = 3,
                Name = "Альт-саксофон",
                Category = "Духовые",
                Price = 45000m,
                Description = "Лакированный альт-саксофон.",
                Stock = 8,
                ImagePath = "saxophone.png",
                AudioPath = "saxophone.mp3"
            },
            new Instrument
            {
                Id = 4,
                Name = "Ударная установка",
                Category = "Ударные",
                Price = 300000m,
                Description = "Пять барабанов, две тарелки, стойки, педаль для хай-хета, кардан для бас-бочки.",
                Stock = 5,
                ImagePath = "drums.png",
                AudioPath = "drums.mp3"
            },
            new Instrument
            {
                Id = 5,
                Name = "Электрогитара",
                Category = "Струнные",
                Price = 20000m,
                Description = "Электрогитара с черным корпусом и одним хамбекером",
                Stock = 5,
                ImagePath = "electric_guitar.png",
                AudioPath = "electric_guitar.mp3"
            }
        );

    }
}
    

    
