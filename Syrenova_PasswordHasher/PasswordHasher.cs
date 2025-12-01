using System;
using System.Security.Cryptography;
using System.Text;

namespace Syrenova_PasswordHasher // ← Убедитесь, что здесь именно это имя
{
    public class PasswordHasher // ← Имя класса отражает его назначение
    {
        /// <summary>
        /// Хеширует переданный пароль с использованием алгоритма SHA256.
        /// </summary>
        /// <param name="password">Пароль для хеширования.</param>
        /// <returns>Хеш-строка пароля в шестнадцатеричном формате.</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если пароль пустой или null.</exception>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Пароль не может быть пустым.");

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}