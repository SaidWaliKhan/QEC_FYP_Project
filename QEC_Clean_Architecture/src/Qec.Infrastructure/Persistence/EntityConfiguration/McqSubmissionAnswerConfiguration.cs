using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class McqSubmissionAnswerConfiguration : IEntityTypeConfiguration<McqSubmissionAnswer>
{
    public void Configure(EntityTypeBuilder<McqSubmissionAnswer> builder)
    {
        builder.HasKey(t => t.Id);
        builder.HasOne(m => m.McqSubmission).WithMany(c => c.McqSubmissionAnswers)
        .HasForeignKey(fk => fk.McqSubmissionId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}