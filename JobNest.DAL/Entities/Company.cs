using System;
using System.Collections.Generic;

namespace JobNest.DAL.Entities
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key to Employer User
        public int EmployerId { get; set; }
        public User? Employer { get; set; }

        // Navigation properties
        public ICollection<JobPost> JobPosts { get; set; } = new List<JobPost>();
    }
}
