// Продемонстрировать работу со словарем на примере телефонного справочника
namespace HW_15_Task_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> phoneBook = new Dictionary<string, string>();
            phoneBook.Add("Anne", "+7 (111) 123-45-67");
            phoneBook.Add("Clare", "+7 (222) 333-44-77");
            phoneBook.Add("Dave", "+7 (444) 567-89-99");
            Console.WriteLine(" ----- 1 ----- ");
            foreach (KeyValuePair<string, string> phone in phoneBook)
            {
                Console.WriteLine($"{phone.Key} - {phone.Value}");
            }

            Console.WriteLine(" ----- 2 ----- ");
            if (phoneBook.ContainsKey("Anne"))
            {
                string annePhone = phoneBook["Anne"];
                Console.WriteLine($"annePhone: {annePhone}");
            }

            Console.WriteLine(" ----- 3 ----- ");

            if (phoneBook.TryGetValue("Alex", out string alexPhone))
            {
                Console.Write($"alexPhone: {alexPhone}");
            }
            else
            {
                Console.WriteLine("There is no alexPhone");
            }
            Console.WriteLine(" ----- 4 ----- ");

            phoneBook["Dave"] = "+7 (111) 111-11-11";
            phoneBook.Remove("Clare");

            foreach (KeyValuePair<string, string> phone in phoneBook)
            {
                Console.WriteLine($"{phone.Key} - {phone.Value}");
            }
            Console.WriteLine(" ----- 5 ----- ");


            phoneBook.Clear();

            Console.WriteLine(phoneBook.Count);

        }
    }
}
