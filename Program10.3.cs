namespace Pract10._3
{
   public class Auto
    {
        public string? Model { get; set; }
        public int Price { get; set; }
        public int Year { get; set; }
        public string? MadeIn { get; set; }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            List<Auto> autos = new List<Auto>
        {
            new Auto { Model="Hyundai Elantra", Price=14000, Year=2015, MadeIn="Korea" },
            new Auto { Model="Kia Rio", Price=13000, Year=2018, MadeIn="Korea" },
            new Auto { Model="Kia Ceed", Price=15000, Year=2016, MadeIn="Korea" },
            new Auto { Model="Toyota Corolla", Price=16000, Year=2017, MadeIn="Japan" },
            new Auto { Model="Hyundai Sonata", Price=14500, Year=2014, MadeIn="Korea" },
            new Auto { Model="BMW 3", Price=20000, Year=2012, MadeIn="Germany" },
            new Auto { Model="Kia Sportage", Price=15000, Year=2019, MadeIn="Korea" },
            new Auto { Model="Ford Focus", Price=14000, Year=2013, MadeIn="United States" },
            new Auto { Model="Hyundai i30", Price=13500, Year=2016, MadeIn="Korea" },
            new Auto { Model="Audi A4", Price=21000, Year=2015, MadeIn="Germany" }
        };

            var selectedAutos = autos
            .Where(a => a.Price <= 15000 &&
                        a.Year > 2010 &&
                        a.MadeIn == "Korea")
            .OrderBy(a => a.Model);

            Console.WriteLine("Selected cars:");
            foreach (var a in selectedAutos)
            {
                Console.WriteLine($"{a.Model}, {a.Year}, {a.Price}$, {a.MadeIn}");
            }

            Auto oldestAuto = autos.OrderBy(a => a.Year).First();

            Console.WriteLine($"\nThe oldest car: {oldestAuto.Model}, {oldestAuto.Year}");
        }
    }
}
