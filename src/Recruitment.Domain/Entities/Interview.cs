using Recruitment.Domain.Enums;

namespace Recruitment.Domain.Entities;

public class Interview
{
    public Guid Id { get; set; }
    public Guid ApplicationId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public string? MeetingLink { get; set; }
    public string? Notes { get; set; }
    public InterviewStatus Status { get; set; }

    public Application Application { get; set; } = null!;
}
