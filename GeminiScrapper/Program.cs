using OpenQA.Selenium;

namespace GeminiScrapper
{
    public class GeminiScrapper
    {
        static async Task Main(string[] args)
        {
            Console.Title = "Console Chat Bot";

            // --- Configuration ---
            // Create a folder named "ChromeProfile" in the same directory as your .exe
            string profilePath = Path.Combine(AppContext.BaseDirectory, "ChromeProfile");
            string chatUrl = "https://www.perplexity.ai/"; // Change to your target URL

            Console.WriteLine("🚀 Starting Smart Chat Bot...");

            using (var bot = new SmartChatBot(profilePath))
            {
                try
                {
                    bot.Initialize(chatUrl);
                    await bot.StartChatLoop();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nAn unexpected error occurred: {ex.Message}");
                    Console.ResetColor();
                    Console.WriteLine("Press any key to exit.");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("\nBot session ended. Goodbye!");
        }

    }
}
