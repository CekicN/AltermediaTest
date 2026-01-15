using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AltermediaZadatak.Models.Infrastructure
{
    public class NewspaperConfiguration : IEntityTypeConfiguration<Newspaper>
    {
        public void Configure(EntityTypeBuilder<Newspaper> builder)
        {
            builder.HasKey(n => n.Id);

            builder.Property(n => n.Title)
                   .IsRequired()           
                   .HasMaxLength(100);     

            builder.Property(n => n.Text)
                    .IsRequired()
                    .HasMaxLength(1000);

            builder.HasOne(n => n.CreatedByUser)
                .WithMany(u => u.Newspapers)
                .HasForeignKey(n => n.CreatedByUserId);
        }
    }
}
