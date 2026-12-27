using JobBoard.Application.DTOs.Resume;

namespace JobBoard.Application.Interfaces;

public interface IAiResumeParserService
{
    Task<ParsedResumeData> ParseAsync(string text);
}