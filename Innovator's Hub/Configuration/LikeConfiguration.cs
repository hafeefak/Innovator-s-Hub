using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Innovator_s_Hub.Models;

namespace Innovator_s_Hub.Configurations
{
    public class LikeConfiguration : IEntityTypeConfiguration<Like>
    {
        public void Configure(EntityTypeBuilder<Like> builder)
        {
            builder.HasKey(l => l.Id);

            builder.HasIndex(l => new { l.IdeaId, l.InvestorId }).IsUnique();

        
            builder.HasOne(l => l.Idea)
                   .WithMany(i => i.Likes)
                   .HasForeignKey(l => l.IdeaId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .HasConstraintName("FK_Likes_Ideas_IdeaId");

            builder.HasOne(l => l.Investor)
                   .WithMany(u => u.Likes)
                   .HasForeignKey(l => l.InvestorId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Likes_Users_InvestorId");
        }
    }
}
