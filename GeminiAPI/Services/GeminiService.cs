using GeminiAPI.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace GeminiAPI.Services;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly GeminiSettings _settings;
    private readonly string _baseUrl;

    public GeminiService(HttpClient httpClient, IOptions<GeminiSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _baseUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{_settings.Model}:generateContent?key={_settings.ApiKey}";
    }

    public async Task<string> GenerateContentAsync(string prompt)
    {
        var request = new GeminiRequest
        {
            Contents = new List<Content>
            {
                new Content
                {
                    Parts = new List<Part>
                    {
                        new Part { Text = prompt }
                    }
                }
            }
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(_baseUrl, request);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return $"Error: {response.StatusCode} - {errorContent}";
            }

            var geminiResponse = await response.Content.ReadFromJsonAsync<GeminiResponse>();
            
            if (geminiResponse?.Candidates?.Count > 0 && 
                geminiResponse.Candidates[0].Content?.Parts?.Count > 0)
            {
                return geminiResponse.Candidates[0].Content.Parts[0].Text;
            }

            return "No response generated.";
        }
        catch (Exception ex)
        {
            return $"Exception: {ex.Message}";
        }
    }

    public async Task<string> RephraseTextAsync(string text, string style = "professional")
    {
        var prompt = $"Rephrase the following text in a {style} tone. Only return the rephrased text without any explanations:\n\n{text}";
        return await GenerateContentAsync(prompt);
    }

    public async Task<ContentModerationResult> ModerateContentAsync(string text)
    {
        var prompt = $@"Analyze the following text for content moderation. 
Determine if it's appropriate or inappropriate.
Provide a score from 0-100 (0 = completely inappropriate, 100 = completely appropriate).
Also provide a brief reason.

Format your response EXACTLY as:
DECISION: [ACCEPT or REJECT]
SCORE: [number]
REASON: [brief explanation]

Text to analyze:
{text}";

        var response = await GenerateContentAsync(prompt);
        return ParseModerationResult(response);
    }

    public async Task<SentimentAnalysisResult> AnalyzeSentimentAsync(string text)
    {
        var prompt = $@"Analyze the sentiment of the following text.
Provide the sentiment (Positive, Negative, or Neutral) and a confidence score from 0-100.

Format your response EXACTLY as:
SENTIMENT: [Positive/Negative/Neutral]
CONFIDENCE: [number]
EXPLANATION: [brief explanation]

Text to analyze:
{text}";

        var response = await GenerateContentAsync(prompt);
        return ParseSentimentResult(response);
    }

    private ContentModerationResult ParseModerationResult(string response)
    {
        var result = new ContentModerationResult();
        
        try
        {
            var lines = response.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var line in lines)
            {
                if (line.StartsWith("DECISION:", StringComparison.OrdinalIgnoreCase))
                {
                    result.Decision = line.Substring(9).Trim().ToUpper() == "ACCEPT" ? "ACCEPT" : "REJECT";
                }
                else if (line.StartsWith("SCORE:", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(line.Substring(6).Trim(), out int score))
                    {
                        result.Score = score;
                    }
                }
                else if (line.StartsWith("REASON:", StringComparison.OrdinalIgnoreCase))
                {
                    result.Reason = line.Substring(7).Trim();
                }
            }
        }
        catch
        {
            result.Decision = "ERROR";
            result.Reason = "Failed to parse response: " + response;
        }

        return result;
    }

    private SentimentAnalysisResult ParseSentimentResult(string response)
    {
        var result = new SentimentAnalysisResult();
        
        try
        {
            var lines = response.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var line in lines)
            {
                if (line.StartsWith("SENTIMENT:", StringComparison.OrdinalIgnoreCase))
                {
                    result.Sentiment = line.Substring(10).Trim();
                }
                else if (line.StartsWith("CONFIDENCE:", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(line.Substring(11).Trim(), out int confidence))
                    {
                        result.Confidence = confidence;
                    }
                }
                else if (line.StartsWith("EXPLANATION:", StringComparison.OrdinalIgnoreCase))
                {
                    result.Explanation = line.Substring(12).Trim();
                }
            }
        }
        catch
        {
            result.Sentiment = "ERROR";
            result.Explanation = "Failed to parse response: " + response;
        }

        return result;
    }
}

public class ContentModerationResult
{
    public string Decision { get; set; } = string.Empty;
    public int Score { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class SentimentAnalysisResult
{
    public string Sentiment { get; set; } = string.Empty;
    public int Confidence { get; set; }
    public string Explanation { get; set; } = string.Empty;
}
