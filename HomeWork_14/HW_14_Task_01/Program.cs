// Реализуйте метод Transform, который принимает массив чисел и делегат для преобразования элементов.
// Метод должен возвращать новый массив с преобразованными значениями.
// Требования:
//    Создайте делегат Transformer, принимающий число и возвращающий число.
//    Реализуйте метод Transform, который:
//        Принимает массив int[] и делегат Transformer
//        Возвращает новый массив, где каждый элемент преобразован через делегат
//    Продемонстрируйте работу:
//        Удвоение всех чисел
//        Возведение в квадрат
//        Вычетание 100 (Замена чисел на их модули)
namespace HW_14_Task_01
{
    internal class Program
    {
        // Делегат для преобразования чисел массива
        public delegate int Transformer(int a);

        // задача — именно последовательно преобразовывать числа
        // (сначала удваивать, затем возводить в квадрат, вычитать 100), значит,
        // нужно вручную извлекать методы из делегата и применять каждый к результату предыдущего.

        public static int[] Transform(int[] arr, Transformer transformer)
        {
            int[] newArr = new int[arr.Length];

            for (int i = 0; i < arr.Length; i++)
            {
                int result = arr[i];
                foreach (Transformer method in transformer.GetInvocationList())
                {
                    result = method(result);
                }
                newArr[i] = result;
            }
            return newArr;
        }

        public static int Double(int a)
        {
            return 2 * a;
        }

        public static int Square(int a)
        {
            return a * a;
        }

        public static int Substract(int a)
        {
            return a - 100; // Math.Abs(a)
        }
        static void Main(string[] args)
        {
            int[] arr = { -1, -2, -3, -4, -5, 6, 7, 8, 9, 10 };

            // Если нужно последовательно преобразовать число
            // Можно явно объединить преобразования в один делегат с помощью лямбда-выражения:
            Transformer transform = Double;
            transform += Square;
            transform += Substract;

            int[] res = Transform(arr, transform);
            Console.WriteLine($"total: {string.Join(", ", res)}");
        }
    }
}
