// Разработать метод для формирования массива
// и метод для расчета среднего арифметического всех чисел в массиве
// (в методах сделать искусственную задержку - имитация длительных вычислений).

// В методе Main выполнить проверку работы методов 2мя способами - сначала используя задачи продолжения,
// затем - с помощью async/await.

namespace HW_17_Task_01_2
{
    internal class Program
    {
        static int[] GenerateArray(int size)
        {
            Console.WriteLine("Array generation...");
            var rnd = new Random();
            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = rnd.Next(0, 10);
                Console.Write($"{array[i]} ");
                Thread.Sleep(500);
            }

            Console.WriteLine("\nArray is generated!");
            return array;
        }

        static double FindArrayAverage(int[] array)
        {
            Console.WriteLine("Finding array average...");

            Thread.Sleep(1500); // Искусственная задержка
            double average = array.Average();

            Console.WriteLine("\nArray average is found!");
            return average;
        }
        
        static async Task<int[]> GenerateArrayTaskAsync()
        {
            Console.WriteLine("Method1Async is running");
            int[] res = await Task.Run(() => GenerateArray(10)); // асинхронно можно ждать задачу
            Console.WriteLine("Method1Async is completed");
            return res;
        }

        static async Task<double> FindArrayAverageTaskAsync(int[] array)
        {
            Console.WriteLine("Method2Async is running");
            double res = await Task.Run(() => FindArrayAverage(array)); // асинхронно можно ждать задачу
            Console.WriteLine("Method2Async is completed");
            return res;
        }

        static async Task<double> CallWithAsyncAwait()
        {
            // или разнести в два метода и вызывать их здесь
            //int[] x = await GenerateArrayTaskAsync();
            //double res = await FindArrayAverageTaskAsync(x);

            // или сразу создать две задачи здесь
            int[] x = await Task.Run(() => GenerateArray(10));
            double res = await Task.Run(() => FindArrayAverage(x));

            return res;
        }
        static async Task Main(string[] args)
        {
            Console.WriteLine("Main is running...");
            Console.WriteLine($"{(await CallWithAsyncAwait()):F2}");
            Console.WriteLine("Main stopped");
        }
    }
}
