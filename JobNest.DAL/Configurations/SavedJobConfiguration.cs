using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JobNest.DAL.Entities;

namespace JobNest.DAL.Configurations
{
    public class SavedJobConfiguration : IEntityTypeConfiguration<SavedJob>
    {
        public void Configure(EntityTypeBuilder<SavedJob> builder)
        {
            builder.HasKey(sj => new { sj.UserId, sj.JobPostId });

            builder.HasOne(sj => sj.User)
                .WithMany(u => u.SavedJobs)
                .HasForeignKey(sj => sj.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sj => sj.JobPost)
                .WithMany(j => j.SavedByUsers)
                .HasForeignKey(sj => sj.JobPostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
