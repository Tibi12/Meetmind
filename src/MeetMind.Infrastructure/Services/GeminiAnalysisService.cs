using System.Text;
using System.Text.Json;
using MeetMind.Application.DTOs.Meetings;
using MeetMind.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace MeetMind.Infrastructure.Services;

public class GeminiAnalysisService : IAiAnalysisService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiAnalysisService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")
            ?? configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Gemini API key is missing.");
    }

    public async Task<AiMeetingAnalysisDto> AnalyzeMeetingAsync(string transcript)
    {
            var prompt =
        "You are an AI meeting assistant.\n\n" +
        "Analyze this meeting transcript and return ONLY valid JSON.\n\n" +
        "JSON format:\n" +
        "{\n" +
        "  \"summary\": \"short meeting summary\",\n" +
        "  \"actionItems\": [\n" +
        "    {\n" +
        "      \"owner\": \"person name\",\n" +
        "      \"task\": \"clear task\",\n" +
        "      \"deadline\": \"deadline text or null\"\n" +
        "    }\n" +
        "  ],\n" +
        "  \"decisions\": [\"decision text\"]\n" +
        "}\n\n" +
        "Rules:\n" +
        "- Do not include markdown.\n" +
        "- Do not include explanations.\n" +
        "- If there are no action items, return an empty array.\n" +
        "- If there are no decisions, return an empty array.\n\n" +
        "Transcript:\n" +
        transcript;

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var url =
    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
        var response = await _httpClient.PostAsync(
            url,
            new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
        );

        response.EnsureSuccessStatusCode();

        var responseText = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(responseText);

        var aiText = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(aiText))
            return new AiMeetingAnalysisDto();

        var cleanedJson = aiText
            .Replace("```json", "")
            .Replace("```", "")
            .Trim();

        return JsonSerializer.Deserialize<AiMeetingAnalysisDto>(
            cleanedJson,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        ) ?? new AiMeetingAnalysisDto();
    }
}