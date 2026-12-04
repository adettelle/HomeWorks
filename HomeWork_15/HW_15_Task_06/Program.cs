// Продемонстрировать работу с множеством на примере идентификаторов пользователей
namespace HW_15_Task_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Создание HashSet для хранения уникальных ID пользователей
            HashSet<int> userIds = new HashSet<int>();

            // 2. Добавление элементов (Add)
            userIds.Add(101);
            userIds.Add(102);
            userIds.Add(103);

            // Попытка добавить дубликат (не добавится)
            bool addedDuplicate = userIds.Add(101);
            Console.WriteLine($"Added duplicate? {addedDuplicate}"); // False

            // 3. Проверка наличия элемента (Contains)
            Console.WriteLine($"Is there a user with ID 102? {userIds.Contains(102)}"); // True

            // 4. Количество элементов (Count)
            Console.WriteLine($"Total unique users: {userIds.Count}");

            // 5. Удаление элемента (Remove)
            userIds.Remove(103); // 101, 102
            Console.WriteLine($"Total unique users after remove 103 id: {userIds.Count}");

            // 6. Создание второго множества для операций
            HashSet<int> newUsers = new HashSet<int> { 102, 104, 105};

            // 7. Объединение множеств (UnionWith)
            HashSet<int> allUsers = new HashSet<int>(userIds);
            allUsers.UnionWith(newUsers);
            Console.WriteLine("\nAll IDs after union:");

            foreach(int id in allUsers)
            {
                Console.WriteLine(id); // 101, 102, 104, 105
            }

            // 8. Пересечение множеств (IntersectWith)
            HashSet<int> commonIds = new HashSet<int>(userIds); // 101, 102
            commonIds.IntersectWith(newUsers);
            Console.WriteLine("\nCommon IDs:");
            foreach (int id in commonIds)
            {
                Console.WriteLine(id); // 102
            }

            // 9. Проверка на подмножество (IsSubsetOf)
            HashSet<int> testSet = new HashSet<int> { 101, 102};
            Console.WriteLine($"\n{101} and {102} is subset of userIds? {testSet.IsSubsetOf(userIds)}"); // True
            
            // 10. Очистка коллекции (Clear)
            userIds.Clear();
            Console.WriteLine($"Total ids after clear: {userIds.Count}");
        }
    }
}
