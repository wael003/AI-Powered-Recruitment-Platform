using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recruitment.Domain.Entities;

namespace Recruitment.Infrastructure.Persistence.Configurations;

public class AIAnalysisConfiguration : IEntityTypeConfiguration<AIAnalysis>
{
    public void Configure(EntityTypeBuilder<AIAnalysis> builder)
    {
        builder.HasIndex(a => a.ApplicationId).IsUnique();

        builder.HasOne(a => a.Application)
            .WithOne(a => a.AIAnalysis)
            .HasForeignKey<AIAnalysis>(a => a.ApplicationId);
    }
}
