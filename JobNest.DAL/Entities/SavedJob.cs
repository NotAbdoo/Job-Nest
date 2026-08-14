using System;

namespace JobNest.DAL.Entities
{
    public class SavedJob
    {
        public int UserId { get; set; }
        public User? User { get; set; }

        public int JobPostId { get; set; }
        public JobPost? JobPost { get; set; }

        public DateTime SavedAt { get; set; } = DateTime.UtcNow;
    }
}
