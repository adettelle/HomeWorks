namespace HW_17_Task_06
{
    internal class Program
    {
        static int[] GenerateArrayTask(int size)
        {
            Console.WriteLine("Array generation...");
            var rnd = new Random();
            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = rnd.Next(0, 10);
                Console.Write($"{array[i]} ");
                Thread.Sleep(1000);
            }

            Console.WriteLine("\nArray is generated!");
            return array;
        }
        static async Task<int[]> GenerateArrayTaskAsync()
        {
            Console.WriteLine("Method1Async is running");
            int[] res = await Task.Run(() => GenerateArrayTask(10)); // асинхронно можно ждать задачу
            Console.WriteLine("Method1Async is completed");
            return res;
        }

        static async Task<int[]> ConcatAsync()
        {
            var arr1 = GenerateArrayTaskAsync();
            Console.WriteLine("------");
            var arr2 = GenerateArrayTaskAsync();
            Console.WriteLine("****");
            return [.. await arr1, .. await arr2];
        }
        static async Task Main(string[] args)
        {
            Console.WriteLine("Main is running...");
            Console.WriteLine(string.Join(", ", (await ConcatAsync())));
            Console.WriteLine("Main stopped");
        }
    }
}
