namespace JobBoard.Application.DTOs.Resume;

public class ResumeResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FileUrl { get; set; }
    public string? RawText { get; set; }
    public string? ContactDetails { get; set; }
    public string? Education { get; set; }
    public string? Summary { get; set; }
    public string? Skills { get; set; }
    public string? Experience { get; set; }
    public string? AiInsights  { get; set; }
    public DateTime CreatedAt { get; set; } 
}