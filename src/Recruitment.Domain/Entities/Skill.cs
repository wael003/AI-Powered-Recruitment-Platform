namespace Recruitment.Domain.Entities;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<CandidateSkill> CandidateSkills { get; set; } = [];
    public ICollection<JobSkill> JobSkills { get; set; } = [];
}
