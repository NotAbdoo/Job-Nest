using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JobNest.DAL.Entities;

namespace JobNest.DAL.Configurations
{
    public class JobPostConfiguration : IEntityTypeConfiguration<JobPost>
    {
        public void Configure(EntityTypeBuilder<JobPost> builder)
        {
            builder.HasKey(j => j.Id);

            builder.Property(j => j.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(j => j.Description)
                .IsRequired();

            builder.Property(j => j.Location)
                .HasMaxLength(150);

            builder.Property(j => j.MinSalary)
                .HasPrecision(18, 2);

            builder.Property(j => j.MaxSalary)
                .HasPrecision(18, 2);

            builder.Property(j => j.Currency)
                .HasMaxLength(10);

            builder.Property(j => j.JobType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(j => j.ExperienceLevel)
                .HasConversion<int>()
                .IsRequired();

            builder.HasOne(j => j.Company)
                .WithMany(c => c.JobPosts)
                .HasForeignKey(j => j.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(j => j.Category)
                .WithMany(c => c.JobPosts)
                .HasForeignKey(j => j.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
