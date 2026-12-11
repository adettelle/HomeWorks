namespace HW_17_Task_03
{
    internal class Program
    {
        static int[] GenerateArrayTask(int size)
        {
            Console.WriteLine("Array generation...");
            var ramdom = new Random();
            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = ramdom.Next(1, 10);
                Console.Write($"{array[i]} ");
            }
            Console.WriteLine("\nArray is generated!");
            return array;
        }

        static int CalculateSumTask(int[] array)
        {
            Console.WriteLine("Sum calculation...");
            int sum = 0;

            foreach (int num in array) 
            {
                sum += num;
            }

            return sum;
        }


        static void Main(string[] args)
        {
            Task<int[]> task1 = Task.Run(() => GenerateArrayTask(10));

            Task<int> task2 = task1.ContinueWith(t =>
            {
                int[] arr = t.Result;
                return CalculateSumTask(arr);
            });
            // t - это делегат типа Func, который принимает два аргумента, один из которых задача
            // и возвращает аргументы
            Console.WriteLine(task2.Result);

            Console.ReadKey();
        }
    }
}
