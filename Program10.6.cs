namespace Pract10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 42, 32, 25, 18, 27, 58, 78 };
            var result = numbers.Skip(2).Take(3);

            Console.WriteLine("Selected numbers:");
            foreach (var n in result)
                Console.WriteLine(n);
        }
    }
}
