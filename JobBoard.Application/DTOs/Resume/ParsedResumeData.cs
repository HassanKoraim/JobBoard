using System.ComponentModel;

namespace JobBoard.Application.DTOs.Resume;

public record ParsedResumeData(
    // [property: Description("Candidate name, email, phone, location, and links. Null if absent.")]
    string? ContactDetails,
    // [property: Description("Professional summary or objective statement. Null if absent.")]
    string? Summary,
    // [property: Description("Comma-separated list of technical and soft skills. Null if absent.")]
    string? Skills,
    // [property: Description("Work experience roles, companies, dates, and highlights. Null if absent.")]
    string? Experience,
    // [property: Description("Degrees, institutions, and graduation dates. Null if absent.")]
    string? Education,
    // [property: Description("Brief, actionable career and CV improvement feedback.")]
    string? AiInsights = null
);