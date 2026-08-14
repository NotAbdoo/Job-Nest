using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobNest.BLL.DTOs;
using JobNest.DAL.Data;
using JobNest.DAL.Entities;

namespace JobNest.BLL.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly JobNestDbContext _context;

        public CompanyService(JobNestDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
        {
            return await _context.Companies
                .Include(c => c.Employer)
                .AsNoTracking()
                .Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Website = c.Website,
                    LogoUrl = c.LogoUrl,
                    Location = c.Location,
                    Industry = c.Industry,
                    CreatedAt = c.CreatedAt,
                    EmployerId = c.EmployerId,
                    EmployerName = c.Employer != null ? c.Employer.FullName : string.Empty,
                    ActiveJobCount = c.JobPosts.Count(j => j.IsActive)
                })
                .ToListAsync();
        }

        public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
        {
            var c = await _context.Companies
                .Include(c => c.Employer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (c == null) return null;

            return new CompanyDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Website = c.Website,
                LogoUrl = c.LogoUrl,
                Location = c.Location,
                Industry = c.Industry,
                CreatedAt = c.CreatedAt,
                EmployerId = c.EmployerId,
                EmployerName = c.Employer != null ? c.Employer.FullName : string.Empty,
                ActiveJobCount = c.JobPosts.Count(j => j.IsActive)
            };
        }

        public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto dto)
        {
            var company = new Company
            {
                Name = dto.Name,
                Description = dto.Description,
                Website = dto.Website,
                LogoUrl = dto.LogoUrl,
                Location = dto.Location,
                Industry = dto.Industry,
                EmployerId = dto.EmployerId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                Description = company.Description,
                Website = company.Website,
                LogoUrl = company.LogoUrl,
                Location = company.Location,
                Industry = company.Industry,
                CreatedAt = company.CreatedAt,
                EmployerId = company.EmployerId,
                ActiveJobCount = 0
            };
        }
    }
}
