using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JobNest.DAL.Entities;

namespace JobNest.DAL.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Description)
                .HasMaxLength(2000);

            builder.Property(c => c.Location)
                .HasMaxLength(150);

            builder.Property(c => c.Industry)
                .HasMaxLength(100);

            builder.HasOne(c => c.Employer)
                .WithMany(u => u.OwnedCompanies)
                .HasForeignKey(c => c.EmployerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
