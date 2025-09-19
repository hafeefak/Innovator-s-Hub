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

          
            builder.Property(i => i.Budget)
                   .HasPrecision(18, 2); 

            builder.HasMany(i => i.Likes)
                   .WithOne(l => l.Idea)
                   .HasForeignKey(l => l.IdeaId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.Saves)
                   .WithOne(s => s.Idea)
                   .HasForeignKey(s => s.IdeaId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
