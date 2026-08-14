using System;
using System.Collections.Generic;

namespace JobNest.DAL.Entities
{
    public class JobPost
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public string Currency { get; set; } = "USD";
        public JobType JobType { get; set; } = JobType.FullTime;
        public ExperienceLevel ExperienceLevel { get; set; } = ExperienceLevel.MidLevel;
        public bool IsActive { get; set; } = true;
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ApplicationDeadline { get; set; }

        // Foreign Keys
        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Navigation Properties
        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
        public ICollection<SavedJob> SavedByUsers { get; set; } = new List<SavedJob>();
    }
}
