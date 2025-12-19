namespace Pract10._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a word to search for: ");
            string? word = Console.ReadLine();  
            string text = File.ReadAllText("text.txt");
 
            string[] words = text.Split(
                new char[] { ' ', '.', ',', '!', '?', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries
            );

            int count = words.Count(w => w.Equals(word, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"Word \"{word}\" occurs {count} time(s).");
        }
    }
}
