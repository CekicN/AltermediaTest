using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AltermediaZadatak.Models.Infrastructure
{
    public class NewspaperLockConfiguration : IEntityTypeConfiguration<NewspaperLock>
    {
        public void Configure(EntityTypeBuilder<NewspaperLock> builder)
        {
            builder.HasKey(x => x.Id); 

            builder.HasOne(npl => npl.User)
               .WithOne(u => u.NewspaperLock)
               .HasForeignKey<NewspaperLock>(npl => npl.UserId)
               .IsRequired();

            builder.HasOne(npl => npl.NewsPaper)
               .WithOne(np => np.NewspaperLock)
               .HasForeignKey<NewspaperLock>(npl => npl.NewspaperId)
               .IsRequired();
        }
    }
}
