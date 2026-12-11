// Разработать метод для формирования массива
// и метод для расчета среднего арифметического всех чисел в массиве
// (в методах сделать искусственную задержку - имитация длительных вычислений).

// В методе Main выполнить проверку работы методов 2мя способами - сначала используя задачи продолжения,
// затем - с помощью async/await.

namespace HW_17_Task_01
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

        static int FindArrayAverageTask(int[] array)
        {
            Console.WriteLine("Finding array average...");
            int ress = 0;

            foreach (int item in array)
            {
                ress += item;
                Thread.Sleep(500);
            }

            Console.WriteLine("\nArray average is found!");
            return ress / array.Length;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Main is running...");

            Task<int[]> task1 = Task.Run(() => GenerateArrayTask(10));
            Task<int> task2 = task1.ContinueWith(t =>
            {
                int[] arr = t.Result;
                return FindArrayAverageTask(arr);
            });
            Console.WriteLine($"Array average: {task2.Result}");

            Console.WriteLine("Main stopped");
        }

    }
}
