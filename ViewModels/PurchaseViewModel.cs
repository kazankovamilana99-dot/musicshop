using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusicShop.Data;
using MusicShop.Models;
using MusicShop.Services;


namespace MusicShop.ViewModels 
{
    public partial class PurchaseViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;
        private readonly int _userId;
        [ObservableProperty] private Instrument? _instrument = null!;
        [ObservableProperty] private string _paymentAmount = string.Empty;
        [ObservableProperty] private string _receiptText = string.Empty;

        public event Action? PurchaseCompleted;

        public PurchaseViewModel(AppDbContext db, int userId)
        {
            _db = db;
            _userId = userId;
        }

        public void SetInstrument(Instrument instrument) 
        {
            Instrument = instrument;
            PaymentAmount = instrument.Price.ToString("F2");
            ReceiptText = string.Empty;
            Status = string.Empty;
        }
        [RelayCommand]
        private async Task ConfirmAsync()
        {
            if (Instrument == null) return;

            if(!decimal.TryParse(PaymentAmount, out var amount))
            {
                Status = "Введите корректную сумму";
                return;
            }

            if(amount < Instrument.Price)
            {
                Status = "Недостаточно средств";
                return;
            }

            if (Instrument.Stock <=0)
            {
                Status = "Товара нет на складе";
                return;
            }

            string receiptNum = $"CHK-{DateTime.Now:yyyyMMddHHmmss}";

            var purchase = new Purchase
            {
                UserId = _userId,
                InstrumentId = Instrument.Id,
                Amount = Instrument.Price,
                PurchaseAt = DateTime.Now,
                ReceiptNumber = receiptNum
            };

            Instrument.Stock -= 1;
            _db.Purchases.Add(purchase);

            await _db.SaveChangesAsync();

            ReceiptText = $"Оплата прошла успешно!\nЧек: {receiptNum}\nСумма: {Instrument.Price:C}\nСдача: {(amount - Instrument.Price):C}";
            Status = "Покупка совершена";
            
            PurchaseCompleted?.Invoke();
        }
    }
}
