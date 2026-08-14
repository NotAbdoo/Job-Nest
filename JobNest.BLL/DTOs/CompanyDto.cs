using System;

namespace JobNest.BLL.DTOs
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int EmployerId { get; set; }
        public string EmployerName { get; set; } = string.Empty;
        public int ActiveJobCount { get; set; }
    }

    public class CreateCompanyDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public int EmployerId { get; set; }
    }
}
