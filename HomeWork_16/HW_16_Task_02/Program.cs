namespace HW_16_Task_02
{
    class Door
    {
        public int Id { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Cost { get; set; }
        public string Manufacturer { get; set; }
        public string Material { get; set; }
        public List<string> Composition { get; set; }

    }
    internal class Program 
    {
        static void Main(string[] args)
        {
            List<Door> list = new List<Door>()
            {
                new Door(){
                    Id =1, Width=1000, Height=2000, Cost=10000, 
                    Manufacturer="Заря", Material="Металл", 
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли", "Глазок", "Замок" } },
                new Door(){
                    Id =2, Width=400, Height=1000, Cost=700, 
                    Manufacturer="Красный луч", Material="Дерево", 
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли"} },
                new Door(){
                    Id =3, Width=700, Height=1950, Cost=7200, 
                    Manufacturer="Оконный завод", Material="Пластик", 
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли", "Замок" } },
                new Door(){
                    Id =4, Width=1000, Height=2050, Cost=1500, 
                    Manufacturer="Заветы Ильича", Material="Дерево", 
                    Composition=new List<string>(){"Полотно", "Коробка" } },
                new Door(){
                    Id =5, Width=1100, Height=2000, Cost=1600, 
                    Manufacturer="Заря", Material="Металл", 
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли", "Глазок", "Замок" } },
                new Door(){
                    Id =6, Width=800, Height=1900, Cost=900, 
                    Manufacturer="Оконный завод", Material="Пластик", 
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли" } },
                new Door(){
                    Id =7, Width=1500, Height=2500, Cost=11000, 
                    Manufacturer="Восход", Material="Металл", 
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли", "Глазок" } },
                new Door(){
                    Id =8, Width=900, Height=2100, Cost=6500, 
                    Manufacturer="Красный луч", Material="Дерево", 
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли" } },
                new Door(){
                    Id =9, Width=1200, Height=2000, Cost=1700, 
                    Manufacturer="Заря", Material="Металл",
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли", "Замок" } },
                new Door(){
                    Id =10, Width=1100, Height=1950, Cost=3000, 
                    Manufacturer="Красный луч", Material="Дерево", 
                    Composition=new List<string>(){"Полотно", "Коробка", 
                        "Ручка", "Петли" } },
            };

            // слово var нужно, чтобы описывать переменную анонимного типа
            var doors = list
                .Where(d => d.Width > 10000)
            .FirstOrDefault();
            Console.WriteLine(doors);
            //foreach (var d in doors)
            //{
            //    Console.WriteLine($"{d.Manufacturer} {d.Cost}");
            //}

            //List<Door> doors  = (from door in list 
            //                     where door.Height > 2000 && door.Width > 1000
            //                     select door).ToList();


            //foreach (Door door in doors)
            //{
            //    Console.WriteLine($"{door.Id} {door.Width} {door.Height} " +
            //        $"{door.Cost} {door.Manifacturer} {door.Material}");
            //}
        }
    }
}
