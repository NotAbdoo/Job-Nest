using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JobNest.DAL.Entities;

namespace JobNest.DAL.Configurations
{
    public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
    {
        public void Configure(EntityTypeBuilder<JobApplication> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.ResumeUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(a => a.CoverLetter)
                .HasMaxLength(4000);

            builder.Property(a => a.Status)
                .HasConversion<int>()
                .IsRequired();

            // Ensure a user can apply to a job post only once
            builder.HasIndex(a => new { a.JobSeekerId, a.JobPostId })
                .IsUnique();

            builder.HasOne(a => a.JobSeeker)
                .WithMany(u => u.JobApplications)
                .HasForeignKey(a => a.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.JobPost)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobPostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
