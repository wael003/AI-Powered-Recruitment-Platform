namespace Recruitment.Domain.Entities;

public class RecruiterCompany
{
    public Guid Id { get; set; }
    public Guid RecruiterId { get; set; }
    public Guid CompanyId { get; set; }

    public User Recruiter { get; set; } = null!;
    public Company Company { get; set; } = null!;
}
