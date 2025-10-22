# GeminiScrapper

A C# application that automates interactions with AI chat interfaces using Selenium WebDriver.

## Features

- **Session Persistence**: Maintains login sessions across multiple runs
- **Human-like Interaction**: Simulates natural typing patterns to avoid detection
- **Simple Console Interface**: Easy-to-use command-line interface for conversations

## Requirements

- .NET 8.0
- Chrome browser
- Required NuGet packages:
  - Selenium.WebDriver
  - Selenium.Support
  - DotNetSeleniumExtras.WaitHelpers

## Setup

1. Clone the repository
2. Install the required NuGet packages
3. Update the CSS selectors in `SmartChatBot.cs` to match your target website
4. Build and run the application

## Usage

## Notes

- The first time you run the application, you'll need to manually log in
- Subsequent runs will reuse your login session
- Type 'exit' to quit the chat loop
