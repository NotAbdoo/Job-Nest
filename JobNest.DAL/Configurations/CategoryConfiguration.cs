using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JobNest.DAL.Entities;

namespace JobNest.DAL.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(c => c.Name)
                .IsUnique();

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            // Seed Categories (Using static data)
            builder.HasData(
                new Category { Id = 1, Name = "Software & IT", Description = "Software Engineering, Cloud, DevOps, and IT Support", IconName = "code-slash" },
                new Category { Id = 2, Name = "Data & AI", Description = "Data Science, Machine Learning, Analytics, and Big Data", IconName = "cpu" },
                new Category { Id = 3, Name = "Design & Creative", Description = "UI/UX Design, Graphic Design, Product Design", IconName = "palette" },
                new Category { Id = 4, Name = "Marketing & Sales", Description = "Digital Marketing, SEO, Sales, Content Strategy", IconName = "graph-up-arrow" },
                new Category { Id = 5, Name = "Finance & Accounting", Description = "Financial Analysis, Accounting, Investment", IconName = "cash-coin" },
                new Category { Id = 6, Name = "Human Resources", Description = "Recruitment, HR Management, People Operations", IconName = "people" },
                new Category { Id = 7, Name = "Others", Description = "Other categories not listed above", IconName = "others" }
            );
        }
    }
}
