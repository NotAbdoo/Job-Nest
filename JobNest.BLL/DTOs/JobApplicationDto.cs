using System;
using JobNest.DAL.Entities;

namespace JobNest.BLL.DTOs
{
    public class JobApplicationDto
    {
        public int Id { get; set; }
        public string ResumeUrl { get; set; } = string.Empty;
        public string? CoverLetter { get; set; }
        public ApplicationStatus Status { get; set; }
        public DateTime AppliedAt { get; set; }

        public int JobSeekerId { get; set; }
        public string JobSeekerName { get; set; } = string.Empty;
        public string JobSeekerEmail { get; set; } = string.Empty;

        public int JobPostId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
    }

    public class CreateJobApplicationDto
    {
        public int JobSeekerId { get; set; }
        public int JobPostId { get; set; }
        public string ResumeUrl { get; set; } = string.Empty;
        public string? CoverLetter { get; set; }
    }
}
