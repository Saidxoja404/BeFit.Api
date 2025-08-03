using BeFit.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeFit.DataAccess.Configurations
{
    public class MotivationQuoteConfiguration : IEntityTypeConfiguration<MotivationQuote>
    {
        public void Configure(EntityTypeBuilder<MotivationQuote> builder)
        {

            builder.HasKey(q => q.Id);

            builder.Property(q => q.Text)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(q => q.Author)
                .HasMaxLength(100);
        }
    }
}
