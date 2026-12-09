// Модель компьютера характеризуется кодом и названием марки компьютера, типом процессора,
// частотой работы процессора, объемом оперативной памяти,
// объемом жесткого диска, объемом памяти видеокарты,
// стоимостью компьютера в условных единицах и количеством экземпляров, имеющихся в наличии.
// Создать список, содержащий 6-10 записей с различным набором значений характеристик.

// Определить:
// - все компьютеры с указанным процессором. Название процессора запросить у пользователя;
// - все компьютеры с объемом ОЗУ не ниже, чем указано. Объем ОЗУ запросить у пользователя;
// - вывести весь список, отсортированный по увеличению стоимости;
// - вывести весь список, сгруппированный по типу процессора;
// - найти самый дорогой и самый бюджетный компьютер;
// - есть ли хотя бы один компьютер в количестве не менее 30 штук?

namespace HW_16_Task_01
{
    class Computer
    {
        public string Code { get; set; }
        public string Brand { get; set; }
        public string ProcessorType { get; set; }
        public double ProcessorFrequency { get; set; }
        public int Ram { get; set; }
        public int Hdd { get; set; }
        public int VideoMemory { get; set; }
        public int Price {  get; set; }

        public int Quantity { get; set; }

        public override string ToString()
        {
            return $"{Code} {Brand}, {ProcessorType} {ProcessorFrequency}GHz, " +
                $"{Ram}GB RAM, {Hdd}GB HDD, {VideoMemory}GB VRAM, " +
                $"{Price:C}, {Quantity}";
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Computer> computers = new List<Computer>()
            {
                new Computer { Code = "PC001", Brand = "Dell", ProcessorType = "Intel i5", 
                    ProcessorFrequency = 2.5, Ram = 8, Hdd = 512, VideoMemory = 2, Price = 50000, 
                    Quantity = 15 },
                new Computer { Code = "PC002", Brand = "HP", ProcessorType = "AMD Ryzen 5", 
                    ProcessorFrequency = 3.2, Ram = 16, Hdd = 1000, VideoMemory = 4, Price = 65000, 
                    Quantity = 8 },
                new Computer { Code = "PC003", Brand = "Lenovo", ProcessorType = "Intel i7", 
                    ProcessorFrequency = 3.0, Ram = 32, Hdd = 2000, VideoMemory = 8, Price = 85000, 
                    Quantity = 5 },
                new Computer { Code = "PC004", Brand = "Asus", ProcessorType = "AMD Ryzen 7", 
                    ProcessorFrequency = 3.6, Ram = 16, Hdd = 1000, VideoMemory = 6, Price = 75000, 
                    Quantity = 12 },
                new Computer { Code = "PC005", Brand = "Acer", ProcessorType = "Intel i5", 
                    ProcessorFrequency = 2.8, Ram = 8, Hdd = 512, VideoMemory = 2, Price = 55000, 
                    Quantity = 20 },
                new Computer { Code = "PC006", Brand = "MSI", ProcessorType = "Intel i9", 
                    ProcessorFrequency = 4.0, Ram = 64, Hdd = 2000, VideoMemory = 12, Price = 120000, 
                    Quantity = 3 },
                new Computer { Code = "PC007", Brand = "Apple", ProcessorType = "M1", 
                    ProcessorFrequency = 3.2, Ram = 16, Hdd = 512, VideoMemory = 8, Price = 95000, 
                    Quantity = 30 },
                new Computer { Code = "PC008", Brand = "Samsung", ProcessorType = "AMD Ryzen 5", 
                    ProcessorFrequency = 3.4, Ram = 8, Hdd = 1000, VideoMemory = 4, Price = 60000, 
                    Quantity = 10 }
            };


            // все компьютеры с указанным процессором. Название процессора запросить у пользователя;
            Console.WriteLine("Enter the processor type to search for (for example, ‘M1’):"); 
            string processor = Console.ReadLine();

            List<Computer> compsByProcessor = computers
                .Where(c => c.ProcessorType.Equals(processor, StringComparison.OrdinalIgnoreCase))
                .ToList();

            //foreach (Computer computer in compsByProcessor)
            //{
            //    Console.WriteLine(computer.Code); // PC007
            //}

            compsByProcessor.ForEach(Console.WriteLine); // PC007

            // все компьютеры с объемом ОЗУ не ниже, чем указано. Объем ОЗУ запросить у пользователя;
            Console.WriteLine("\nEnter minimum RAM:"); // 16
            int minRamCapacity = int.Parse(Console.ReadLine());

            var computersByRam = computers
                .Where (c => c.Ram >= minRamCapacity) 
                .ToList();

            Console.WriteLine($"Computers with RAM more than {minRamCapacity} GB:"); // 16
            foreach (Computer computer in computersByRam)
            {
                Console.WriteLine(computer.Code); // PC002 PC003 PC004 PC006 PC007
            }

            // вывести весь список, отсортированный по увеличению стоимости;
            Console.WriteLine("A list sorted in ascending order by cost: ");
            computers.OrderBy(c => c.Price).ToList().ForEach(Console.WriteLine);

            // вывести весь список, сгруппированный по типу процессора; ?????????????
            Console.WriteLine("A list grouped by processor type:");
            foreach (var group in computers.GroupBy(c => c.ProcessorType))
            {
                Console.WriteLine($"\nProcessor: {group.Key}");
                foreach (var computer in group)
                {
                    Console.WriteLine($"{computer}");
                }
            }

            // найти самый дорогой и самый бюджетный компьютер;
            var cheapest = computers.OrderBy(c => c.Price).First();
            Console.WriteLine($"\nCheapest computer: {cheapest}; "); 

            var mostExpensive = computers.OrderBy(c => c.Price).Last();
            Console.WriteLine($"\nMost expensive computer: {mostExpensive}");


            // есть ли хотя бы один компьютер в количестве не менее 30 штук?
            bool has30PlusQuantity = computers 
                .Any(c => c.Quantity >= 30);
            Console.WriteLine($"\nIs there at least one computer in a quantity of more " +
                $"than 30 pieces?{has30PlusQuantity}");

            // Для компьютеров с количеством ≥ 30 (если нужно вывести какие именно)
            var computers30Plus = computers.Where(c => c.Quantity < 30).ToList();

            if (computers30Plus.Any() )
            {
                Console.WriteLine("There are more than 30 of these computers:");
                computers30Plus.ForEach(Console.WriteLine);
            }
        }
    }
}
