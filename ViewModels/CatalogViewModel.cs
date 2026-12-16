using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using MusicShop.Data;
using MusicShop.Models;
using MusicShop.Services;

namespace MusicShop.ViewModels
{
    public partial class CatalogViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private readonly AudioService _audio;

        public ObservableCollection<Instrument> Instruments { get; } = new();
        public ObservableCollection<string> Categories { get; } = new() { "Все", "Струнные", "Клавишные", "Духовые", "Ударные" };

        [ObservableProperty] private string _searchText = string.Empty;
        [ObservableProperty] private string _selectedCategory = "Все";

        public event Action<Instrument>? BuyRequested;

        public CatalogViewModel(AppDbContext db, AudioService audio)
        {
            _db = db;
            _audio = audio;
        }
        [RelayCommand]
        public async Task LoadAsync()
        {
            Instruments.Clear();

            var query = _db.Instruments.AsQueryable();

            if (SelectedCategory != "Все")
                query = query.Where(i => i.Category == SelectedCategory);

            if (!string.IsNullOrWhiteSpace(SearchText))
                query = query.Where(i => i.Name.Contains(SearchText));
            
            var list = await query.ToListAsync();
            foreach (var item in list)
                Instruments.Add(item);

            Status = $"Загружено инструментов: {list.Count}";
        }
        [RelayCommand]
        private void PlaySound(Instrument? instrument)
        {
            if (instrument == null || string.IsNullOrEmpty(instrument.AudioPath)) return;

            try
            {
                _audio.Play(instrument.AudioPath);
                Status = $"Воспроизведение: {instrument.Name}";
            }
            catch (Exception ex)
            {
                Status = $"Ошибка звук: {ex.Message}";
            }
        }
        [RelayCommand]
        private void Buy(Instrument? instrument)
        {
            if (instrument == null) return;

            if (instrument.Stock <= 0)
            {
                Status = "Этого товара нет на складе!";
                return;
            }

            BuyRequested?.Invoke(instrument);
        }
    }
}
