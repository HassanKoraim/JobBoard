using JobBoard.Application.DTOs.Resume;
using JobBoard.Application.Interfaces;
using Microsoft.Extensions.AI;

namespace JobBoard.Infrastructure.Services;

public class AiResumeParserServiceResumeParserService(IChatClient chatClient) : IAiResumeParserService
{
    private const string SystemPrompt =
        """
        You are an accurate resume parsing assistant.
        Extract the requested sections strictly from the provided CV text.
        Return null for any section that is not present in the text.
        Do not invent facts, dates, or skills.
        Keep skills comma-separated, and provide concise CV improvement tips in AiInsights.
        """;

    public async Task<ParsedResumeData> ParseAsync(string rawText)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, SystemPrompt),
            new(ChatRole.User, rawText)
        };

        var options = new ChatOptions
        {
            Temperature = 0f
        };

        var response = await chatClient.GetResponseAsync<ParsedResumeData>(
            messages,
            options,
            cancellationToken: CancellationToken.None);

        if (!response.TryGetResult(out var parsed) || parsed is null)
        {
            throw new InvalidOperationException("Failed to extract structured resume data from the AI response.");
        }

        return parsed;
    }
}