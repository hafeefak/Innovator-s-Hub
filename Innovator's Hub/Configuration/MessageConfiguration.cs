using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Innovator_s_Hub.Models;

namespace Innovator_s_Hub.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Content)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.HasOne(m => m.FromUser)
                   .WithMany(u => u.SentMessages)
                   .HasForeignKey(m => m.FromUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.ToUser)
                   .WithMany(u => u.ReceivedMessages)
                   .HasForeignKey(m => m.ToUserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
