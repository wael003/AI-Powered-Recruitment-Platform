namespace Recruitment.Domain.Entities;

public class CandidateProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    public int? YearsOfExperience { get; set; }
    public string? CurrentPosition { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? GithubUrl { get; set; }

    public User User { get; set; } = null!;
    public ICollection<CandidateSkill> CandidateSkills { get; set; } = [];
}
