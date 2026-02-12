using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using ProjectPromptAI.Core.Domain.Entities;
using ProjectPromptAI.Core.Domain.Interfaces;

namespace ProjectPromptAI.Infrastructure.AI;

public class GeminiAIProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;
    private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=";

    public GeminiAIProvider()
    {
        _httpClient = new HttpClient();
        _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
    }

    public async Task<string> AnalyzeProjectStructureAsync(string fileStructureSummary, string mainFilesContent)
    {
        if (string.IsNullOrEmpty(_apiKey)) return "Intelligence currently limited: No GEMINI_API_KEY found in environment.";

        var prompt = $"Analyze the following project structure and core logic. Provide a 3-sentence high-level summary of the architecture and potential bottlenecks.\n\nSTRUCTURE:\n{fileStructureSummary}\n\nCORE CONTENT:\n{mainFilesContent}";
        
        return await CallGeminiAsync(prompt);
    }

    public async Task<string> ImprovePromptAsync(string currentPrompt, PromptScore currentScore)
    {
        if (string.IsNullOrEmpty(_apiKey)) return currentPrompt;

        var instruction = "You are an AI Prompt Engineer. Refine the following developer prompt to be more concise, actionable, and architecturally accurate. Remove any redundant information and focus on the core logical path.";
        var finalPrompt = $"{instruction}\n\nCURRENT PROMPT:\n{currentPrompt}";

        return await CallGeminiAsync(finalPrompt);
    }

    private async Task<string> CallGeminiAsync(string text)
    {
        try
        {
            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = text } } }
                }
            };

            var response = await _httpClient.PostAsJsonAsync(ApiUrl + _apiKey, requestBody);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            
            // Extract text from Gemini response structure: candidates[0].content.parts[0].text
            return doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "Error: Empty response from AI.";
        }
        catch (Exception ex)
        {
            return $"AI Intelligence Offline: {ex.Message}";
        }
    }
}
