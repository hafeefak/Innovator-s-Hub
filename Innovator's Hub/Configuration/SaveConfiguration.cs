using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Innovator_s_Hub.Models;

namespace Innovator_s_Hub.Configurations
{
    public class SaveConfiguration : IEntityTypeConfiguration<Save>
    {
        public void Configure(EntityTypeBuilder<Save> builder)
        {
            builder.HasKey(s => s.Id);

            builder.HasIndex(s => new { s.IdeaId, s.InvestorId }).IsUnique();

            builder.HasOne(s => s.Idea)
                   .WithMany(i => i.Saves)
                   .HasForeignKey(s => s.IdeaId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .HasConstraintName("FK_Saves_Ideas_IdeaId");

            builder.HasOne(s => s.Investor)
                   .WithMany(u => u.Saves)
                   .HasForeignKey(s => s.InvestorId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Saves_Users_InvestorId");
        }
    }
}
