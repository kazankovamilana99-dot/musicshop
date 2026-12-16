using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using MusicShop.Data;
using MusicShop.Models;
using MusicShop.Services;
using Microsoft.EntityFrameworkCore;

namespace MusicShop.ViewModels;

public partial class HistoryViewModel : BaseViewModel
{
    private readonly AppDbContext _db;
    private readonly CsvExportService _csv;
    private readonly int _userId;

    public ObservableCollection<Purchase> Purchases { get; } = new();

    public HistoryViewModel(AppDbContext db, CsvExportService csv, int userId, ObservableCollection<Purchase> purchases)
    {
        _db = db;
        _csv = csv;
        _userId = userId;
    }

    [RelayCommand]
    public async Task LoadAsync()
    
    {
        Purchases.Clear();
        var list = await _db.Purchases
            .Include(p => p.Instrument)
            .Where(p => p.UserId == _userId)
            .OrderByDescending(p => p.PurchaseAt)
            .ToListAsync();

        foreach (var p in list) 
            Purchases.Add(p);

        Status = $"Записей в истории: {list.Count}";
    }

        [RelayCommand]
    void Export()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "CSV файл (*.csv)|*.csv",
            FileName = "purchase.csv"
        };

        if (dialog.ShowDialog() == true)
        {
            _csv.ExportPurchases(dialog.FileName, Purchases);
            Status = $"Экспортировано : {dialog.FileName}";
        }
    }
    
}
