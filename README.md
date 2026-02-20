# Gemini AI Blazor Project Setup

## Configuration

### Step 1: Update your API Key

Open `appsettings.json` and replace `YOUR_GEMINI_API_KEY` with your actual Gemini API key:

```json
{
  "Gemini": {
    "ApiKey": "AI...8",
    "Model": "gemini-2.0-flash-exp"
  }
}
```

**Security Note:** For production, use User Secrets or Environment Variables instead of storing the API key in appsettings.json.

### Step 2: Using User Secrets (Recommended for Development)

Right-click on the project and select "Manage User Secrets", then add:

```json
{
  "Gemini:ApiKey": "YOUR_ACTUAL_API_KEY_HERE"
}
```

## Features Implemented

### 1. ✍️ Text Rephrasing
- Rephrases input text in different styles (professional, casual, formal, friendly, concise)
- Useful for content creation and email drafting

### 2. 🛡️ Content Moderation
- Analyzes text for inappropriate content
- Returns ACCEPT/REJECT decision
- Provides an appropriateness score (0-100)
- Explains the reasoning behind the decision

### 3. 😊 Sentiment Analysis
- Determines if text is Positive, Negative, or Neutral
- Provides confidence score
- Explains the sentiment assessment

## How to Run

1. Set your Gemini API key in `appsettings.json` or User Secrets
2. Run the project: `dotnet run` or press F5 in Visual Studio
3. Navigate to the "GenAI Demo" page in the navigation menu
4. Try out the different AI features!

## Example Use Cases

### Content Moderation Examples
- **Accept:** "Thank you for your great service! I really appreciate it."
- **Reject:** "This product is terrible and I hate everything about it! [offensive language]"

### Sentiment Analysis Examples
- **Positive:** "I absolutely love this product! It exceeded all my expectations."
- **Negative:** "This was a complete waste of money. Very disappointed."
- **Neutral:** "The product arrived on time. It works as described."

### Text Rephrasing Examples
- Input: "Hey, can u send me that file?"
- Professional: "Could you please send me that file at your earliest convenience?"

## Project Structure

```
GeminiAPI/
├── Models/
│   ├── GeminiSettings.cs       # Configuration model
│   ├── GeminiRequest.cs        # API request model
│   └── GeminiResponse.cs       # API response model
├── Services/
│   └── GeminiService.cs        # Main service for Gemini API integration
├── Components/
│   ├── Pages/
│   │   └── GenAI.razor         # Main demo page
│   └── Layout/
│       └── NavMenu.razor       # Navigation (updated)
├── appsettings.json            # Configuration file
└── Program.cs                  # Dependency injection setup
```

## API Documentation

The project uses the Gemini API v1beta endpoint:
- Base URL: `https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent`
- Model: `gemini-2.0-flash-exp` (configurable)

## Troubleshooting

### API Key Issues
- Ensure your API key is valid and has the correct permissions
- Check that the API key is properly set in configuration

### Response Parsing Issues
- The service parses structured responses from Gemini
- If responses don't match the expected format, check the console for raw responses

## Next Steps

You can extend this project by:
1. Adding more AI features (summarization, translation, etc.)
2. Implementing streaming responses for real-time output
3. Adding conversation history for chat-like interactions
4. Creating custom prompts for domain-specific tasks
5. Adding error logging and retry logic
