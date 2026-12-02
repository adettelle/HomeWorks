namespace HW_14_Task_03
{
    internal class Program
    {
        // Делегат для условия фильтрации
        public delegate bool FilterDelegate(int val);
        public static int[] Filter(int[] nums, FilterDelegate condition)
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
        // // вариант 1
        //{
        //    // Использование
        //    var nums = new int[] { 1, 2, 3, 4, 5 };
        //    FilterDelegate filter = OddFilter;
        //    int[] res = Filter(nums, filter); 

        //    Console.WriteLine(string.Join(",", res));
        //}


        //// вместо функции OddFilter и вызова ее в строке FilterDelegate filter = OddFilter;
        //// можно использовать анонимную фнкцию
        //public static bool OddFilter(int n)
        //{
        //    return n % 2 == 0;
        //}

        // --------------------------------
        //// вариант 2 с анонимной функцией
        //{
        //    // Использование
        //    var nums = new int[] { 1, 2, 3, 4, 5 };

        //    //  анонимная функция
        //    FilterDelegate filter = (int n) =>
        //    {
        //        return n % 2 == 0;
        //    };

        //    int[] res = Filter(nums, filter);

        //    Console.WriteLine(string.Join(",", res));
        //}


        // --------------------------------
        // // вариант 3 с лябмда функцией
        //{
        //    // Использование
        //    var nums = new int[] { 1, 2, 3, 4, 5 };
        //    // лямбда функция
        //    FilterDelegate filter = n => n % 2 == 0;
        //    // если несколько аргументов, пишем: n,m
        //    // если нет аргументов, пишем пустые скобки: ()

        //    int[] res = Filter(nums, filter);

        //    Console.WriteLine(string.Join(",", res));
        //}


        // --------------------------------
        // вариант 4 с лябмда функцией
        {
            // Использование
            var nums = new int[] { 1, 2, 3, 4, 5 };

            // лямбда функция
            int[] res = Filter(nums, n => n % 2 == 0); // 2,4
            int[] res2 = Filter(nums, n => n > 3); // 4,5

            Console.WriteLine(string.Join(",", res));
            Console.WriteLine(string.Join(",", res2));
        }
    }
}
