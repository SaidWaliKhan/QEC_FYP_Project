using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;
public class FeedbackQuestionsConfiguration : IEntityTypeConfiguration<FeedbackQuestions>
{
    public void Configure(EntityTypeBuilder<FeedbackQuestions> builder)
    {
        builder.HasKey(t => t.Id);
        builder.HasOne(f => f.Feedback)
        .WithMany(q => q.FeedbackQuestions)
        .HasForeignKey(fk => fk.FeedbackId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}