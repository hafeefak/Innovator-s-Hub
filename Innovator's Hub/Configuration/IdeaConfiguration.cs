using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Innovator_s_Hub.Models;

namespace Innovator_s_Hub.Configurations
{
    public class IdeaConfiguration : IEntityTypeConfiguration<Idea>
    {
        public void Configure(EntityTypeBuilder<Idea> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(i => i.Description)
                   .IsRequired();

            builder.Property(i => i.Budget)
                   .HasPrecision(18, 2);

            builder.HasOne(i => i.User)
                   .WithMany(u => u.Ideas)
                   .HasForeignKey(i => i.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.Likes)
                   .WithOne(l => l.Idea)
                   .HasForeignKey(l => l.IdeaId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.Saves)
                   .WithOne(s => s.Idea)
                   .HasForeignKey(s => s.IdeaId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.ChatSessions)
                   .WithOne(cs => cs.Idea)
                   .HasForeignKey(cs => cs.IdeaId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Title).IsRequired().HasMaxLength(200);
            builder.Property(i => i.Description).IsRequired();
            builder.Property(i => i.Tags).HasMaxLength(200);
            builder.Property(i => i.Category).HasMaxLength(100);
            builder.Property(i => i.Budget).HasColumnType("decimal(18,2)");
            builder.Property(i => i.Status).HasDefaultValue("Pending");
            builder.Property(i => i.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
