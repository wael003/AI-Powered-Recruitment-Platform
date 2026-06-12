namespace Recruitment.Domain.Entities;

public class AIAnalysis
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public string? ExtractedSkills { get; set; }
    public string? ExperienceSummary { get; set; }
    public decimal? MatchScore { get; set; }
    public string? GeneratedQuestions { get; set; }
    public DateTime CreatedAt { get; set; }

    public Application Application { get; set; } = null!;
}
