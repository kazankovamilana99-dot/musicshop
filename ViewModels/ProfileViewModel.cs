using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicShop.Models;

namespace MusicShop.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    [ObservableProperty] private string _login = string.Empty;
    [ObservableProperty] private string _fullName = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _registeredAt = string.Empty;

    public void SetUser(User user)
    {
        Login = user.Login;
        FullName = user.FullName;
        Email = user.Email;
        RegisteredAt = user.RegisteredAt.ToString("dd.MM.yyyy HH:mm");

    }

}
