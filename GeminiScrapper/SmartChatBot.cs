// SmartChatBot.cs
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers; // Part of the Selenium.Support package

public class SmartChatBot : IDisposable
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;
    private readonly Random _random = new();

    // Locators for the website elements
    // IMPORTANT: You MUST update these with the correct selectors for your target website!
    private readonly By _chatInputSelector = By.CssSelector("textarea[placeholder*='Ask anything']");
    private readonly By _submitButtonSelector = By.CssSelector("button:has(svg)"); // A button that has an SVG icon inside it
    private readonly By _responseContainerSelector = By.CssSelector("div.prose"); // The container for chat messages

    public SmartChatBot(string profilePath)
    {
        var options = new ChromeOptions();

        // --- Persistent Profile Setup ---
        // This is the key to remembering your login session across multiple runs.
        options.AddArgument($"--user-data-dir={profilePath}");

        // Anti-bot detection measures
        options.AddExcludedArgument("enable-automation");
        options.AddArgument("--user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/116.0.0.0 Safari/537.36");

        // We launch in non-headless mode so the user can log in.
        _driver = new ChromeDriver(options);
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
    }

    /// <summary>
    /// Checks if the user is logged in by looking for a specific element.
    /// </summary>
    public bool IsLoggedIn()
    {
        try
        {
            // We check for the chat input box. If it's there, we're logged in.
            // A short timeout prevents waiting too long if we're on the login page.
            var tempWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            tempWait.Until(ExpectedConditions.ElementIsVisible(_chatInputSelector));
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Navigates to the site and handles the login check.
    /// </summary>
    public void Initialize(string chatUrl)
    {
        _driver.Navigate().GoToUrl(chatUrl);

        if (!IsLoggedIn())
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine("ACTION REQUIRED: You are not logged in.");
            Console.WriteLine("Please log in using the Chrome window that just opened.");
            Console.WriteLine("The bot will automatically take over once you are done.");
            Console.WriteLine("-----------------------------------------------------");
            Console.ResetColor();

            // The bot now waits patiently until the login is successful.
            // It considers the login successful when the chat input box is visible.
            _wait.Until(ExpectedConditions.ElementIsVisible(_chatInputSelector));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Login successful! The bot is now in control.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Already logged in. Session restored successfully!");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// The main interactive chat loop.
    /// </summary>
    public async Task StartChatLoop()
    {
        Console.WriteLine("\nEnter your prompt below (type 'exit' to quit).");
        while (true)
        {
            Console.Write("\nYou > ");
            string prompt = Console.ReadLine() ?? "";

            if (prompt.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(prompt))
            {
                continue;
            }

            var response = await SendMessageAndGetResponseAsync(prompt);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Bot > {response}");
            Console.ResetColor();
        }
    }

    private async Task SimulateHumanTyping(IWebElement element, string text)
    {
        foreach (char c in text)
        {
            element.SendKeys(c.ToString());
            await Task.Delay(_random.Next(20, 70));
        }
    }

    private async Task<string> SendMessageAndGetResponseAsync(string prompt)
    {
        var inputElement = _wait.Until(ExpectedConditions.ElementIsVisible(_chatInputSelector));
        await SimulateHumanTyping(inputElement, prompt);

        // Find and click the submit button
        var submitButton = _wait.Until(ExpectedConditions.ElementToBeClickable(_submitButtonSelector));
        submitButton.Click();

        // Wait for the *new* response to appear. This is more robust.
        // We find the last response element in the container.
        // Note: This selector might need to be very specific for your target site.
        var allResponses = _driver.FindElements(_responseContainerSelector);
        var initialResponseCount = allResponses.Count;

        _wait.Until(driver =>
            driver.FindElements(_responseContainerSelector).Count > initialResponseCount
        );

        // Give a brief moment for the text to fully render.
        await Task.Delay(500);

        return _driver.FindElements(_responseContainerSelector).Last().Text;
    }

    public void Dispose()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}