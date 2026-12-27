namespace JobBoard.Domain.Entities;

public class Resume
{
    public Guid Id  { get; set; }
    public string FileName { get; set; }
    public string FileUrl { get; set; }
    public string? RawText { get; set; }
    public string? ContactDetails { get; set; }
    public string? Education { get; set; }
    public string? Summary { get; set; }
   public string? Skills { get; set; }
   public string? Experience { get; set; }
   public string? AiInsights  { get; set; }
   public Guid UserId { get; set; }
   public User User { get; set; }
   
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
   public DateTime? UpdatedAt { get; set; }
   public DateTime? DeletedAt { get; set; }
}