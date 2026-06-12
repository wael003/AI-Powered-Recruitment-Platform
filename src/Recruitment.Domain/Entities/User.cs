namespace Recruitment.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public int RoleId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public Role Role { get; set; } = null!;
    public CandidateProfile? CandidateProfile { get; set; }
    public ICollection<RecruiterCompany> RecruiterCompanies { get; set; } = [];
    public ICollection<CVFile> CVFiles { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<Application> Applications { get; set; } = [];
    public ICollection<Job> PostedJobs { get; set; } = [];
}
