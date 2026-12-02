namespace HW_14_Task_05
{
    public delegate void MyDelegate(string msg, decimal amount); // BalanceOperationHandler

    public class ATM // Класс, моделирующий банкомат
    {
        private decimal _balance;
        // событие - это элемент класса; это поле типа делегата
        public event MyDelegate BalanceChanged; // BalanceOperationHandler
        public ATM(decimal initialBalance)
        {
            _balance = initialBalance;
        }

        public void Deposit(decimal amount) // Метод для пополнения счета
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть положительной");
            _balance += amount;
            // когда что-то происзодит, например, пополнение, 
            // мы наше событие заставляем в выполниться все методы, которые подписались на это событие
            // подписваться мы будем из основной программы
            BalanceChanged?.Invoke("Пополнение", amount);
        }

        public void Withdraw(decimal amount) // Метод для снятия денег
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной");
            if (amount > _balance)
                throw new InvalidOperationException("Недостаточно средств на счете");
            _balance -= amount;
            BalanceChanged?.Invoke("Снятие", amount);
        }

        public decimal GetBalance() => _balance;
    }

    class Program
    {
        static void Main(string[] args)
        {
            var atm = new ATM(1000m); // Создаем банкомат с начальным балансом 1000

            // теперь у класса есть событие MyDelegate
            // и мы к событию можем прикрепить подписчика, то есть прикрепить метод, который
            // соответствует типу делегата (без возвращаемого значения,
            // но принимающий строку и число) 
            // и далее этот метод что-то будет делать (выводить на консоль информацию)
            // здесь мы прикрепим анонимный меотд
            atm.BalanceChanged += (string msg, decimal amount) =>
            {
                Console.WriteLine($"Произошло {msg} на {amount} руб.");
            };
            Console.WriteLine($"Начальный баланс: {atm.GetBalance()}"); // Выводим начальный баланс
            try
            {
                atm.Deposit(500m);
                //Console.WriteLine($"баланс: {atm.GetBalance()}"); // баланс: 1500
                atm.Withdraw(200m);
                //Console.WriteLine($"баланс: {atm.GetBalance()}"); // баланс: 1300
                atm.Deposit(1000m);
                //Console.WriteLine($"баланс: {atm.GetBalance()}"); // баланс: 2300
                atm.Withdraw(1500m);
                //Console.WriteLine($"баланс: {atm.GetBalance()}"); // баланс: 800
                atm.Withdraw(1000m);  // Попытка снять больше, чем есть на счете
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}