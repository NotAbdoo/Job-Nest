using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobNest.DAL.Entities;

namespace JobNest.DAL.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(JobNestDbContext context)
        {
            // Ensure database created & migrations applied
            await context.Database.MigrateAsync();

            // Seed Users if none exist
            if (!await context.Users.AnyAsync())
            {
                var employer1 = new User
                {
                    FullName = "Sarah Jenkins",
                    Email = "sarah.jenkins@techcorp.io",
                    PasswordHash = "hashed_pass_123",
                    PhoneNumber = "+1 415 555 0199",
                    Role = UserRole.Employer,
                    Bio = "Head of Talent Acquisition at TechCorp Solutions.",
                    ProfilePictureUrl = "https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?w=150&auto=format&fit=crop&q=80",
                    CreatedAt = DateTime.UtcNow.AddDays(-60)
                };

                var employer2 = new User
                {
                    FullName = "Marcus Vance",
                    Email = "marcus.vance@innovatelabs.com",
                    PasswordHash = "hashed_pass_456",
                    PhoneNumber = "+1 212 555 0144",
                    Role = UserRole.Employer,
                    Bio = "VP of Engineering at Innovate Labs.",
                    ProfilePictureUrl = "https://images.unsplash.com/photo-1560250097-0b93528c311a?w=150&auto=format&fit=crop&q=80",
                    CreatedAt = DateTime.UtcNow.AddDays(-45)
                };

                var jobSeeker = new User
                {
                    FullName = "Alex Rivera",
                    Email = "alex.rivera@devmail.com",
                    PasswordHash = "hashed_pass_789",
                    PhoneNumber = "+1 312 555 0188",
                    Role = UserRole.JobSeeker,
                    Bio = "Full Stack .NET Developer with 4 years experience building scalable Web APIs and React applications.",
                    ProfilePictureUrl = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=150&auto=format&fit=crop&q=80",
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                };

                context.Users.AddRange(employer1, employer2, jobSeeker);
                await context.SaveChangesAsync();

                // Seed Companies
                var company1 = new Company
                {
                    Name = "TechCorp Solutions",
                    Description = "Leading enterprise cloud software provider specializing in scalable AI and SaaS solutions.",
                    Website = "https://techcorp.io",
                    LogoUrl = "https://images.unsplash.com/photo-1618005182384-a83a8bd57fbe?w=200&auto=format&fit=crop&q=80",
                    Location = "San Francisco, CA",
                    Industry = "Cloud & AI Enterprise",
                    EmployerId = employer1.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-55)
                };

                var company2 = new Company
                {
                    Name = "Innovate Labs",
                    Description = "Next-generation digital product studio building fintech and mobile experiences.",
                    Website = "https://innovatelabs.com",
                    LogoUrl = "https://images.unsplash.com/photo-1551434678-e076c223a692?w=200&auto=format&fit=crop&q=80",
                    Location = "New York, NY",
                    Industry = "Fintech & Mobile Development",
                    EmployerId = employer2.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-40)
                };

                var company3 = new Company
                {
                    Name = "Apex Creative Studio",
                    Description = "Award-winning UI/UX design and branding agency for high-growth tech startups.",
                    Website = "https://apexcreative.design",
                    LogoUrl = "https://images.unsplash.com/photo-1572021335469-31706a17aaef?w=200&auto=format&fit=crop&q=80",
                    Location = "Austin, TX",
                    Industry = "Design & Digital Branding",
                    EmployerId = employer1.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                };

                context.Companies.AddRange(company1, company2, company3);
                await context.SaveChangesAsync();

                // Seed Job Posts
                var job1 = new JobPost
                {
                    Title = "Senior Full Stack .NET Engineer",
                    Description = "We are seeking an experienced Senior .NET Engineer to lead the architecture of our cloud microservices platform. You will build high-throughput APIs with ASP.NET Core and Entity Framework Core, integrating with Azure services and React frontends.",
                    Requirements = "• 5+ years with C#, .NET Core, ASP.NET Web API\n• Strong expertise in Entity Framework Core & SQL Server\n• Experience with RESTful APIs, Docker, and CI/CD pipelines\n• Modern frontend experience (React or Vue) is a plus",
                    Location = "Remote (US/Canada)",
                    MinSalary = 130000,
                    MaxSalary = 165000,
                    Currency = "USD",
                    JobType = JobType.Remote,
                    ExperienceLevel = ExperienceLevel.Senior,
                    IsActive = true,
                    CompanyId = company1.Id,
                    CategoryId = 1, // Software & IT
                    PostedAt = DateTime.UtcNow.AddDays(-10),
                    ApplicationDeadline = DateTime.UtcNow.AddDays(20)
                };

                var job2 = new JobPost
                {
                    Title = "Lead AI / ML Data Scientist",
                    Description = "Join Innovate Labs to build recommendation engines and LLM-powered applications. You will process large-scale financial datasets and deploy PyTorch models into production microservices.",
                    Requirements = "• Master's or PhD in Computer Science, Data Science, or related field\n• 4+ years building production ML models in Python\n• Proficient in PyTorch, TensorFlow, Scikit-Learn, SQL\n• Experience deploying models with Docker / FastAPI",
                    Location = "New York, NY (Hybrid)",
                    MinSalary = 145000,
                    MaxSalary = 185000,
                    Currency = "USD",
                    JobType = JobType.Hybrid,
                    ExperienceLevel = ExperienceLevel.Senior,
                    IsActive = true,
                    CompanyId = company2.Id,
                    CategoryId = 2, // Data & AI
                    PostedAt = DateTime.UtcNow.AddDays(-7),
                    ApplicationDeadline = DateTime.UtcNow.AddDays(15)
                };

                var job3 = new JobPost
                {
                    Title = "Product Designer (UI/UX)",
                    Description = "Apex Creative Studio is looking for a passionate UI/UX Designer to craft intuitive, modern interfaces for web and mobile applications. You will create wireframes, interactive Figma prototypes, and design systems.",
                    Requirements = "• 3+ years experience in UI/UX and product design\n• Master of Figma, Adobe Creative Cloud, and design tokens\n• Strong portfolio showcasing web and mobile UX projects\n• Excellent communication and client presentation skills",
                    Location = "Austin, TX (On-site)",
                    MinSalary = 95000,
                    MaxSalary = 120000,
                    Currency = "USD",
                    JobType = JobType.FullTime,
                    ExperienceLevel = ExperienceLevel.MidLevel,
                    IsActive = true,
                    CompanyId = company3.Id,
                    CategoryId = 3, // Design & Creative
                    PostedAt = DateTime.UtcNow.AddDays(-4),
                    ApplicationDeadline = DateTime.UtcNow.AddDays(25)
                };

                var job4 = new JobPost
                {
                    Title = "DevOps & Cloud Infrastructure Engineer",
                    Description = "TechCorp is expanding its DevOps team to manage Kubernetes clusters and automated infrastructure as code using Terraform on Azure.",
                    Requirements = "• 3+ years managing Kubernetes (AKS/EKS) and Terraform\n• Deep understanding of CI/CD pipelines (GitHub Actions, Azure DevOps)\n• Strong shell scripting and security hardening experience",
                    Location = "San Francisco, CA (Hybrid)",
                    MinSalary = 125000,
                    MaxSalary = 155000,
                    Currency = "USD",
                    JobType = JobType.Hybrid,
                    ExperienceLevel = ExperienceLevel.MidLevel,
                    IsActive = true,
                    CompanyId = company1.Id,
                    CategoryId = 1, // Software & IT
                    PostedAt = DateTime.UtcNow.AddDays(-2),
                    ApplicationDeadline = DateTime.UtcNow.AddDays(28)
                };

                context.JobPosts.AddRange(job1, job2, job3, job4);
                await context.SaveChangesAsync();

                // Seed Application
                var application = new JobApplication
                {
                    JobSeekerId = jobSeeker.Id,
                    JobPostId = job1.Id,
                    ResumeUrl = "https://jobnest.io/resumes/alex_rivera_cv.pdf",
                    CoverLetter = "Dear Hiring Manager, I am extremely excited to apply for the Senior Full Stack .NET Engineer role at TechCorp. I have extensive experience building scalable C# APIs...",
                    Status = ApplicationStatus.Reviewed,
                    AppliedAt = DateTime.UtcNow.AddDays(-3)
                };

                context.JobApplications.Add(application);
                await context.SaveChangesAsync();
            }
        }
    }
}
