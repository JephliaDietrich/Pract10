namespace Pract10._4
{
    internal class Program
    {
        // замість ru💩, буде de.
        static void Main(string[] args)
        {
            List<string> sites = new List<string>
           {
            "google.com",
            "db.de",
            "ukr.net",
            "rozetka.ua",
            "aldi.de",
            "facebook.com",
            "olx.ua",
            "github.com",
            "kp.ua",
            "bbc.com",
            "bmw.de",
            "prom.ua"
        
            };

            var selectedSites = sites
            .Where(s => s.EndsWith(".de") || s.EndsWith(".ua"));

            Console.WriteLine("Websites .de and .ua:");
            foreach (var s in selectedSites)
            Console.WriteLine(s);

            Console.WriteLine($"\nNumber of such sites: {selectedSites.Count()}");
        }
    }
}
