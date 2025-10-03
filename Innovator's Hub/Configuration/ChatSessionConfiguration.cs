using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Innovator_s_Hub.Models;

namespace Innovator_s_Hub.Configurations
{
    public class ChatSessionConfiguration : IEntityTypeConfiguration<ChatSession>
    {
        public void Configure(EntityTypeBuilder<ChatSession> builder)
        {
            builder.HasKey(cs => cs.Id);

            builder.HasOne(cs => cs.Idea)
                   .WithMany(i => i.ChatSessions)
                   .HasForeignKey(cs => cs.IdeaId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(cs => cs.Investor)
                   .WithMany(u => u.InvestorChatSessions)
                   .HasForeignKey(cs => cs.InvestorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cs => cs.Entrepreneur)
                   .WithMany(u => u.EntrepreneurChatSessions)
                   .HasForeignKey(cs => cs.EntrepreneurId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(cs => cs.Messages)
                   .WithOne(m => m.ChatSession)
                   .HasForeignKey(m => m.ChatSessionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
