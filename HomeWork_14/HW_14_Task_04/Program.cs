namespace HW_14_Task_04
{
    internal class Program
    {
        // Делегат для условия фильтрации
        //public delegate bool FilterDelegate(int val);
        public static int[] Filter(int[] nums, Predicate<int> condition) // FilterDelegate
        {
            // Сначала считаем количество элементов, удовлетворяющих условию
            int count = 0;
            foreach (int n in nums)
            {
                if (condition(n))
                    count++;
            }

            // Создаем массив нужного размера
            int[] res = new int[count];
            int i = 0;

            // Заполняем массив
            foreach (int n in nums)
            {
                if (condition(n))
                {
                    res[i] = n;
                    i++;
                }
            }
            return res;
        }
        static void Main(string[] args)
        {
            var nums = new int[] { 1, 2, 3, 4, 5 };

            // лямбда функция
            int[] res = Filter(nums, n => n % 2 == 0); // 2,4
            int[] res2 = Filter(nums, n => n > 3); // 4,5

            Console.WriteLine(string.Join(",", res));
            Console.WriteLine(string.Join(",", res2));
        }
    }
}
