using System.Text.Json;

namespace ECommercePlatform.Extensions
{
    // Допоміжний клас для збереження та отримання об'єктів із сесії
    public static class SessionExtensions
    {
        // Метод для збереження об'єкта в сесію
        public static void Set<T>(this ISession session, string key, T value)
        {
            // Серіалізуємо об'єкт в JSON-рядок та зберігаємо в сесію
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // Метод для отримання об'єкта з сесії
        public static T? Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            // Якщо значення є, десеріалізуємо його з JSON в об'єкт типу T
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
