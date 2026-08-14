using Microsoft.EntityFrameworkCore;
using JobNest.DAL.Entities;

namespace JobNest.DAL.Data
{
    public class JobNestDbContext : DbContext
    {
        public JobNestDbContext(DbContextOptions<JobNestDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<JobPost> JobPosts { get; set; } = null!;
        public DbSet<JobApplication> JobApplications { get; set; } = null!;
        public DbSet<Skill> Skills { get; set; } = null!;
        public DbSet<UserSkill> UserSkills { get; set; } = null!;
        public DbSet<SavedJob> SavedJobs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Automatically apply all IEntityTypeConfiguration classes in the assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(JobNestDbContext).Assembly);
        }
    }
}
