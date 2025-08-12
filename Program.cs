using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY38
{
    internal class Program
    {
        class ShortUrl
        {
            public string OriginalUrl { get; private set; }
            public string ShortCode { get; private set; }
            private Dictionary<DateTime, int> dailyHits;

            public ShortUrl(string url, string customAlias = null, Func<string, bool> codeExists = null)
            {
                if (!IsValidUrl(url))
                    throw new ArgumentException("Invalid URL format.");

                OriginalUrl = url;
                dailyHits = new Dictionary<DateTime, int>();

                if (!string.IsNullOrWhiteSpace(customAlias))
                {
                    if (codeExists != null && codeExists(customAlias))
                        throw new ArgumentException("Custom alias already exists.");
                    ShortCode = customAlias;
                }
                else
                {
                    do
                    {
                        ShortCode = GenerateBase62Code(6);
                    }
                    while (codeExists != null && codeExists(ShortCode));
                }
            }

            public void Visit()
            {
                var today = DateTime.Today;
                if (!dailyHits.ContainsKey(today))
                    dailyHits[today] = 0;
                dailyHits[today]++;
            }

            public int TotalHits() => dailyHits.Values.Sum();

            public Dictionary<DateTime, int> GetDailyStats()
            {
                return dailyHits.OrderBy(k => k.Key).ToDictionary(k => k.Key, v => v.Value);
            }

            private static bool IsValidUrl(string url)
            {
                return Uri.TryCreate(url, UriKind.Absolute, out Uri _);
            }

            private static string GenerateBase62Code(int length)
            {
                const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
                var sb = new StringBuilder();
                var rng = new Random();
                for (int i = 0; i < length; i++)
                    sb.Append(chars[rng.Next(chars.Length)]);
                return sb.ToString();
            }
        }

            static void Main()
            {
                var urls = new Dictionary<string, ShortUrl>();
                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n URL Shortener Menu ");
                    Console.WriteLine("1. Add URL");
                    Console.WriteLine("2. Visit Short Code");
                    Console.WriteLine("3. View Stats for Code");
                    Console.WriteLine("4. Exit");
                    Console.Write("Choice: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter original URL: ");
                            string url = Console.ReadLine().Trim();

                            Console.Write("Enter custom alias (optional): ");
                            string alias = Console.ReadLine().Trim();
                            if (string.IsNullOrEmpty(alias)) alias = null;

                            try
                            {
                                var shortUrl = new ShortUrl(url, alias, code => urls.ContainsKey(code));
                                urls[shortUrl.ShortCode] = shortUrl;
                                Console.WriteLine($"Short URL created! Code: {shortUrl.ShortCode}");
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                            break;

                        case "2":
                            Console.Write("Enter short code: ");
                            string visitCode = Console.ReadLine().Trim();
                            if (urls.TryGetValue(visitCode, out ShortUrl sUrl))
                            {
                                sUrl.Visit();
                                Console.WriteLine($"Visited {sUrl.OriginalUrl}. Total hits: {sUrl.TotalHits()}");
                            }
                            else
                            {
                                Console.WriteLine("Short code not found.");
                            }
                            break;

                        case "3":
                            Console.Write("Enter short code for stats: ");
                            string statCode = Console.ReadLine().Trim();
                            if (urls.TryGetValue(statCode, out ShortUrl statUrl))
                            {
                                Console.WriteLine($"\nStats for '{statCode}':");
                                Console.WriteLine($"Original URL: {statUrl.OriginalUrl}");
                                Console.WriteLine($"Total visits: {statUrl.TotalHits()}");

                                var daily = statUrl.GetDailyStats();
                                foreach (var kv in daily)
                                {
                                    Console.WriteLine($"{kv.Key:yyyy-MM-dd} -> {kv.Value} hits");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Short code not found.");
                            }
                            break;

                        case "4":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
            }
        
    }
}
