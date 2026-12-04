// Разработайте систему управления подписчиками, используя HashSet<string> для хранения email-адресов.
// Система должна обеспечивать уникальность подписчиков и поддерживать основные операции с множествами.
// Требования:
//    Создайте HashSet для хранения email-подписчиков с регистронезависимым сравнением
//    Реализуйте следующий функционал:
//        Добавление новых подписчиков:
//            alice@example.com
//            bob@example.com
//            charlie@example.com
//        Попытку добавления дубликата с выводом результата операции
//        Проверку наличия подписчиков в системе
//    Создайте второе множество newSubscribers с подписчиками:
//        bob@example.com (существующий)
//        dave@example.com (новый)
//        eve@example.com (новый)
//    Выполните операции с множествами:
//        Объединение множеств (добавление новых подписчиков)
//        Поиск пересечения (общих подписчиков)
//    Реализуйте:
//        Удаление подписчика
//        Проверку на подмножество
//        Очистку всей коллекции

// Пример вывода:
// Дубликат alice@example.com добавлен? False
// Есть ли bob@example.com в подписчиках? True
// Есть ли dave@example.com в подписчиках? False
// Подписчики после объединения:
// - alice@example.com
// - bob@example.com
// - charlie@example.com
// - dave@example.com
// - eve@example.com
// Общие подписчики:
// - bob@example.com
// Удалили charlie@example.com? True
// Всего подписчиков: 4
// testGroup является подмножеством? True
// Подписчиков после очистки: 0
namespace HW_15_Task_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // StringComparer.OrdinalIgnoreCase — это специальный способ сравнения строк,
            // при котором регистр букв не учитывается.
            HashSet<string> subscribers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Добавление подписчиков
            subscribers.Add("alice@example.com");
            subscribers.Add("bob@example.com");
            subscribers.Add("charlie@example.com");
            subscribers.Add("CHARLIE@example.com");
            foreach (string subscriber in subscribers) Console.WriteLine(subscriber);


            // Попытка добавления дубликата с выводом результата операции
            bool addDuplicate = subscribers.Add("alice@example.com");
            Console.WriteLine($"Duplicate of 'alice@example.com' is added? {(addDuplicate ? "Yes" : "No")}");

            // Проверка наличия подписчиков
            Console.WriteLine($"Is there a subscriber 'bob'? {subscribers.Contains("bob@example.com")}");
            Console.WriteLine($"Is there a subscriber 'bob'? {subscribers.Contains("dave@example.com")}");

            // Создание второго множества
            HashSet<string> newSubscribers = new HashSet<string>
            {
                "bob@example.com", "dave@example.com", "eve@example.com"
            };

            // Объединение множеств (добавление новых подписчиков)
            HashSet<string> allSubscribers = new HashSet<string>(subscribers);
            allSubscribers.UnionWith(newSubscribers);

            Console.WriteLine("\nAll subscribers after union:");
            foreach (string subscriber in allSubscribers) Console.WriteLine(subscriber);

            // Поиск пересечения (общих подписчиков)
            HashSet<string> commonSubscribers = new HashSet<string>(subscribers);
            commonSubscribers.IntersectWith(newSubscribers);
            Console.WriteLine("\nCommon subscribers:");

            foreach (string subscriber in commonSubscribers)
            {
                Console.WriteLine(subscriber);
            }

            // Удаление подписчика
            Console.WriteLine($"Subscriber 'alice@example.com' " +
                $"is removed? {(subscribers.Remove("alice@example.com") ? "Yes" : "No")}");

            // Проверка на подмножество
            HashSet<string> testSet = new HashSet<string>
            {
                "dave@example.com", "eve@example.com"
            };
            Console.WriteLine($"\n{"dave@example.com"} and {"eve@example.com"} is " +
                $"subset of newSubscribers? {testSet.IsSubsetOf(newSubscribers)}");

            // Очистка коллекции
            subscribers.Clear();
            Console.WriteLine($"Amoun of subscribers after clear: {subscribers.Count}");
        }
    }
}
