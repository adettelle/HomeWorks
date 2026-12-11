namespace HW_17_Task_02
{
    internal class Program
    {
        static void Method1()
        {
            Console.WriteLine("Method1 запущен");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Method1 выводит счетчик = {i}");
                Thread.Sleep(1000); // искусственная задержка
            }
            Console.WriteLine("Method1 завершен");
        }

        static void Method2(int n)
        {
            Console.WriteLine("Method2 запущен");
            for (int i = n; i < n + 10; i++)
            {
                Console.WriteLine($"Method2 выводит счетчик = {i}");
                Thread.Sleep(800);
            }
            Console.WriteLine("Method2 завершен");
        }

        static int Method3()
        {
            Console.WriteLine("Method3 запущен");
            int s = 0;
            for (int i = 0; i < 10; i++)
            {
                s += i;
                Thread.Sleep(500);
            }
            Console.WriteLine("Method3 завершен");
            return s;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Main запущен");

            // Вариант 1 - определение делегата вручную
            //// Вызовем Method1 в отдельной задаче:
            //// 1. Создаем экщемпляр делегата:
            //Action action = new Action(Method1);
            //// 2. объектно-ориенторованное представление задачи и аргументом передаем делегат:
            //Task task = new Task(action);
            //task.Start();

            //// Вариант 2
            //// Техника предположения делегата
            //Task task = new Task(Method1);
            //task.Start();

            //// Вариант 3 с анонимным методом
            //Task task = new Task(delegate (){ Console.WriteLine("Здесь должен быть Method1"); });
            //task.Start();

            //// Вариант 4 с лямбда выражением
            //Task task = new Task(() => { Console.WriteLine("Здесь должен быть Method1"); });
            //task.Start();

            //Task task = Task.Factory.StartNew(Method1);

            Task<int> task = Task<int>.Run(Method3);
            Console.WriteLine(task.Result);

            Method1();

            task.Wait(); // Ожидаем завершения Method1

            Console.WriteLine("Main завершен");
        }
    }
}
