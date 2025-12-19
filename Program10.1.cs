namespace Pract10._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of days in the month: ");
            int days = int.Parse(Console.ReadLine());

            int[] temperatures = new int[days];

            for (int i = 0; i < days; i++)
            {
                Console.Write($"Temperature during the day {i + 1}: ");
                temperatures[i] = int.Parse(Console.ReadLine());
            }

            var warmDays = temperatures
            .Select((temp, index) => new { temp, day = index + 1 })
            .Where(x => x.temp > 10);

            Console.WriteLine("\nDays with temperatures above 10°C:");

            foreach (var d in warmDays)
            {
                Console.WriteLine($"Day {d.day}: {d.temp}°C");
            }

            int minTemp = temperatures.Min();
            Console.WriteLine($"\nLowest temperature for the month: {minTemp}°C");

        }
    }
}
