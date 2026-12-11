namespace HW_17_Task_05
{
    internal class Program
    {
        static void Method1()
        {
            Console.WriteLine("Method1 is running");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Method1 is outputting the counter = {i}");
                Thread.Sleep(1000);
            }
            Console.WriteLine("Method1 is completed");
        }

        static int Method3()
        {
            Console.WriteLine("Method3 is running");
            int s = 0;
            for (int i = 0; i < 10; i++)
            {
                s += i;
                Thread.Sleep(500);
            }
            Console.WriteLine("Method3 is completed");
            return s;
        }

        // в асинхронных методах вместо void по рекомендации Microsoft лучше использовать Task
        // или параметризированный Task<int>
        static async Task Method1Async() 
        {
            Console.WriteLine("Method1Async is running");
            await Task.Run(Method1); // асинхронно можно ждать задачу
            Console.WriteLine("Method1Async is completed");
        }

        // чтобы строка `Console.WriteLine("Main is completed");` выполнилась после всех
        // остальных методов, мы пишем async и ниже await
        static void Main(string[] args)
        {
            Console.WriteLine("Main is running");

            Method1Async();
            // пока внутри метода Method1Async() сработал await, здесь, в Main выполняется код ниже


            Console.WriteLine("Main is completed");
            Console.ReadKey();
        }
    }
}
