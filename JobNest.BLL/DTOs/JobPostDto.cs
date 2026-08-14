using System;
using JobNest.DAL.Entities;

namespace JobNest.BLL.DTOs
{
    public class JobPostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public string Currency { get; set; } = "USD";
        public JobType JobType { get; set; }
        public ExperienceLevel ExperienceLevel { get; set; }
        public bool IsActive { get; set; }
        public DateTime PostedAt { get; set; }
        public DateTime? ApplicationDeadline { get; set; }

        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyLogoUrl { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int ApplicationCount { get; set; }
    }

    public class CreateJobPostDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public string Currency { get; set; } = "USD";
        public JobType JobType { get; set; } = JobType.FullTime;
        public ExperienceLevel ExperienceLevel { get; set; } = ExperienceLevel.MidLevel;
        public DateTime? ApplicationDeadline { get; set; }
        public int CompanyId { get; set; }
        public int CategoryId { get; set; }
    }
}
