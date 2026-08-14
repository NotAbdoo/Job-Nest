using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JobNest.DAL.Entities;

namespace JobNest.DAL.Configurations
{
    public class SkillConfiguration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(s => s.Name)
                .IsUnique();

            // Seed Skills
            builder.HasData(
                new Skill { Id = 1, Name = "C# / .NET" },
                new Skill { Id = 2, Name = "SQL Server / PostgreSQL" },
                new Skill { Id = 3, Name = "JavaScript / TypeScript" },
                new Skill { Id = 4, Name = "React / Next.js" },
                new Skill { Id = 5, Name = "Python" },
                new Skill { Id = 6, Name = "Docker / Kubernetes" },
                new Skill { Id = 7, Name = "Azure / AWS" },
                new Skill { Id = 8, Name = "Figma / UI Design" }
            );
        }
    }
}
