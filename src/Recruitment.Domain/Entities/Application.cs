using Recruitment.Domain.Enums;

namespace Recruitment.Domain.Entities;

public class Application
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public Guid CandidateId { get; set; }
    public Guid CVFileId { get; set; }
    public ApplicationStatus Status { get; set; }
    public decimal? MatchScore { get; set; }
    public DateTime AppliedAt { get; set; }

    public Job Job { get; set; } = null!;
    public User Candidate { get; set; } = null!;
    public CVFile CVFile { get; set; } = null!;
    public ICollection<Interview> Interviews { get; set; } = [];
    public AIAnalysis? AIAnalysis { get; set; }
}
