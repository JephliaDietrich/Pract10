using System.Linq;

namespace Pract10._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 42, 32, 25, 18, 27, 58, 78 };

            int sum = numbers.Sum();

            int difference = numbers.Aggregate((a, b) => a - b);

            Console.WriteLine($"Sum of numbers: {sum}");
            Console.WriteLine($"Difference between numbers: {difference}");
        }
    }
}
