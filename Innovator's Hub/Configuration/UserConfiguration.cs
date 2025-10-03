using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Innovator_s_Hub.Models;

namespace Innovator_s_Hub.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.HasIndex(u => u.Email).IsUnique();

            builder.Property(u => u.Username)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(u => u.PasswordHash)
                   .IsRequired()
                   .HasMaxLength(200); 

            builder.Property(u => u.Role)
                   .IsRequired()
                   .HasMaxLength(50);

            

            builder.HasMany(u => u.Ideas)
                   .WithOne(i => i.User)
                   .HasForeignKey(i => i.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.Likes)
                   .WithOne(l => l.Investor)
                   .HasForeignKey(l => l.InvestorId)
                   .OnDelete(DeleteBehavior.Restrict);

      
            builder.HasMany(u => u.Saves)
                   .WithOne(s => s.Investor)
                   .HasForeignKey(s => s.InvestorId)
                   .OnDelete(DeleteBehavior.Restrict);

         
            builder.HasMany(u => u.SentMessages)
                   .WithOne(m => m.FromUser)
                   .HasForeignKey(m => m.FromUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.ReceivedMessages)
                   .WithOne(m => m.ToUser)
                   .HasForeignKey(m => m.ToUserId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Username).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Email).IsRequired();
            builder.Property(u => u.IsBlocked).HasDefaultValue(false);
        }
    }
}
