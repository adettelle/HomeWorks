// Продемонстрировать работу со списками
// Пусть будет список (List) задач (строки)
namespace HW_15_Task_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> tasks = new List<string>();

            tasks.Add("Wash dishes");
            tasks.Add("Buy groceries");
            tasks.Add("Feed the cat");

            tasks.Insert(1, "To do some exercises");

            Console.WriteLine();
            Console.WriteLine(string.Join("; \n", tasks));

            bool hasCat = tasks.Contains("Buy groceries.");
            Console.WriteLine($"Is there a task to feed the cat? {(hasCat ? "YES" : "NO" )}");
            Console.WriteLine();

            tasks.RemoveAt(0);
            Console.WriteLine(string.Join("; \n", tasks));
            Console.WriteLine();

            int idx1 = tasks.IndexOf("To do some exercises");
            Console.WriteLine($"To do some exercises - {idx1}");

            int idx2 = tasks.IndexOf("Check homework");
            Console.WriteLine($"Check homework - {idx2}");
            Console.WriteLine();

            tasks.Sort();
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i}: {tasks[i]}");
            }

            tasks.Clear();
            Console.WriteLine(tasks.Count);

        }
    }
}
