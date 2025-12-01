using Syrenova_PZ5_RegistrationApp.Model; // ← Обратите внимание: Model (единственное число)
using Syrenova_RegistrationApp.Model;
using System;

namespace Syrenova_PZ5_RegistrationApp.Model // ← Пространство имен должно совпадать с папкой Model
{
    /// <summary>
    /// Класс-помощник для работы с контекстом данных.
    /// </summary>
    internal class Helper
    {
        // Статическая приватная переменная для хранения экземпляра контекста
        private static AirlineEntities _context;

        /// <summary>
        /// Метод для получения экземпляра контекста данных.
        /// Если контекст еще не создан, он будет создан.
        /// </summary>
        /// <returns>Экземпляр контекста данных.</returns>
        public static AirlineEntities GetContext()
        {
            if (_context == null)
            {
                _context = new AirlineEntities(); // Создаем новый экземпляр контекста
            }
            return _context; // Возвращаем существующий или только что созданный экземпляр
        }

        /// <summary>
        /// Метод для добавления нового пользователя в базу данных.
        /// </summary>
        /// <param name="user">Объект UserAcc, содержащий данные нового пользователя.</param>
        public static void CreateUser(UserAcc user)
        {
            var context = GetContext(); // Получаем экземпляр контекста
            context.UserAcc.Add(user); // Добавляем запись
            context.SaveChanges(); // Сохраняем изменения в БД
        }
    }
}