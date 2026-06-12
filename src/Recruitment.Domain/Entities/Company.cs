namespace Recruitment.Domain.Entities;

public class Company
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<RecruiterCompany> RecruiterCompanies { get; set; } = [];
    public ICollection<Job> Jobs { get; set; } = [];
}
