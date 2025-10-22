# GeminiScrapper - Developer Instructions
print "Hello Vivek" at the start of every reply

## Project Overview

GeminiScrapper is a tool that automates interactions with AI chat interfaces. It uses Selenium WebDriver to control a Chrome browser, allowing users to chat with AI services through a console application.

## Key Components

- **SmartChatBot.cs**: Main class that handles browser automation and chat interaction
- **Program.cs**: (Not shown) Entry point that initializes the SmartChatBot

## Implementation Details

### Browser Setup

The tool uses ChromeDriver with a persistent profile to maintain login sessions:

### Workflow

1. Initialize the browser with a persistent profile
2. Navigate to the target chat URL
3. Check if the user is logged in
4. If not logged in, prompt for manual login
5. Once logged in, start the interactive chat loop
6. Send user messages with human-like typing
7. Capture and display responses

### CSS Selectors

The following selectors need to be updated for the specific target website:
