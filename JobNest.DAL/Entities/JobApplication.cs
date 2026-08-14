using System;

namespace JobNest.DAL.Entities
{
    public class JobApplication
    {
        public int Id { get; set; }
        public string ResumeUrl { get; set; } = string.Empty;
        public string? CoverLetter { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StatusUpdatedAt { get; set; }

        // Foreign keys
        public int JobSeekerId { get; set; }
        public User? JobSeeker { get; set; }

        public int JobPostId { get; set; }
        public JobPost? JobPost { get; set; }
    }
}
