using Syrenova_PasswordHasher;            // ← Ваша библиотека хеширования
using Syrenova_PZ5_RegistrationApp.Model;    // ← Пространство имен модели (папка Models)
using Syrenova_RegistrationApp.Model;
using System;

namespace Syrenova_PZ5_RegistrationApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Создание новой учетной записи для пользователя ===");

            Console.Write("Введите имя пользователя: ");
            string firstName = Console.ReadLine();

            Console.Write("Введите фамилию пользователя: ");
            string lastName = Console.ReadLine();

            Console.Write("Введите логин пользователя: ");
            string userName = Console.ReadLine();

            Console.Write("Введите пароль пользователя: ");
            string password = Console.ReadLine();

            // Хешируем пароль с помощью библиотеки
            string hashedPassword = PasswordHasher.HashPassword(password);
            Console.WriteLine($"Хешированный пароль пользователя: {hashedPassword}");

            try
            {
                // Создаем объект пользователя
                var newUser = new UserAcc
                {
                    UserName = userName,
                    PasswordHash = hashedPassword
                    // UserAccID — автоинкремент, не заполняем
                };

                // Добавляем пользователя с помощью класса-помощника
                Helper.CreateUser(newUser);

                Console.WriteLine("\n✅ Учетная запись добавлена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Ошибка при регистрации: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}