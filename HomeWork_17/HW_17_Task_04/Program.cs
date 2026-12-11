namespace HW_17_Task_04
{
    internal class Program
    {
        // в метод мы передаем объект типа CancellationToken (токен отмены).
        // У него есть методы, которые позводяют, хочет ли пользователь отменить операцию.
        // Перед Thread.Sleep(1000) мы проверяем: если токен находится в состоянии IsCancellationRequested
        // (это запрос на отмену), тогда операция прерывается, и мы досрочно выходим из метода

        static void Method1(CancellationToken cancellationToken)
        {
            Console.WriteLine("Method1 запущен");
            for (int i = 0; i < 10; i++)
            {
                if (((CancellationToken)cancellationToken)
                    .IsCancellationRequested)
                {
                    Console.WriteLine("Операция прервана");
                    return;
                }
                Console.WriteLine($"Method1 выводит счетчик = {i}");
                Thread.Sleep(1000);
            }
            Console.WriteLine("Method1 завершен");
        }
        static void Main(string[] args)
        {
            // создаем источник токенов отмены
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            // у этого источника запрашиваем токен
            CancellationToken token = cancellationTokenSource.Token;
            // запускаем задачу
            Task task = Task.Run(() => Method1(token));
            Console.WriteLine("Введите y для отмены или другой символ для ее продолжения");
            string s = Console.ReadLine();
            if (s == "y")
                cancellationTokenSource.Cancel();
            Console.ReadKey();
        }
    }
}
