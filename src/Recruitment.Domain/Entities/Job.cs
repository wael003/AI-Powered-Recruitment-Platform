using Recruitment.Domain.Enums;

namespace Recruitment.Domain.Entities;

public class Job
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Requirements { get; set; }
    public string? Location { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public bool IsRemote { get; set; }
    public JobStatus Status { get; set; }
    public Guid PostedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public Company Company { get; set; } = null!;
    public User Recruiter { get; set; } = null!;
    public ICollection<JobSkill> JobSkills { get; set; } = [];
    public ICollection<Application> Applications { get; set; } = [];
}
