using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public class CandidateSkillConfiguration : IEntityTypeConfiguration<CandidateSkill>
{
    public void Configure(EntityTypeBuilder<CandidateSkill> builder)
    {
        builder.HasKey(cs => new { cs.CandidateProfileId, cs.SkillId });

        builder.HasOne(cs => cs.CandidateProfile)
            .WithMany(cp => cp.CandidateSkills)
            .HasForeignKey(cs => cs.CandidateProfileId);

        builder.HasOne(cs => cs.Skill)
            .WithMany(s => s.CandidateSkills)
            .HasForeignKey(cs => cs.SkillId);
    }
}
