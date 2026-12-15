using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MusicShop.Data;
using MusicShop.Models;
using User = MusicShop.Models.User;

namespace MusicShop.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;

        public AuthService(AppDbContext db)
        {
            _db = db;
        }

        public static string HashPassword(string password)
        {
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }

        public async Task<(bool Ok, string Message, User? User)> RegisterAsync(string login, string password, string fullName, string email)
        {
            if (string.IsNullOrWhiteSpace(login))
                return (false, "Введите логин", null);

            if (string.IsNullOrWhiteSpace(password))
                return (false, "Введите пароль", null);

            if (password.Length < 6)
                return (false, "Не менее 6 символов в пароле", null);

            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Введите ФИО", null);

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                return (false, "Введите корректный e-mail", null);
            if (await _db.Users.AnyAsync(u => u.Login == login))
                return (false, "Пользователь с таким логином уже существует", null);

            var user = new User
            {
                Login = login,
                PasswordHash = HashPassword(password),
                FullName = fullName,
                Email = email
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return (true, "Регистрация успешна", user);
        }

        public async Task<(bool Ok, string Message, User? User)> LoginAsync(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return (false, "Введите логин и пароль", null);

            var hash = HashPassword(password);
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == login && u.PasswordHash == hash);

            if (user == null)
                return (false, "Неверный логин или ппароль", null);

            return (true, "Успешный вход", user);
        }
    }
}
