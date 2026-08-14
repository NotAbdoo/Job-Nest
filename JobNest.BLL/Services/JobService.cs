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
    public class JobService : IJobService
    {
        private readonly JobNestDbContext _context;

        public JobService(JobNestDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<JobPostDto>> GetAllJobsAsync(string? search = null, int? categoryId = null, JobType? jobType = null)
        {
            var query = _context.JobPosts
                .Include(j => j.Company)
                .Include(j => j.Category)
                .Include(j => j.Applications)
                .Where(j => j.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.ToLower();
                query = query.Where(j => j.Title.ToLower().Contains(term) ||
                                         j.Description.ToLower().Contains(term) ||
                                         j.Location.ToLower().Contains(term) ||
                                         (j.Company != null && j.Company.Name.ToLower().Contains(term)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(j => j.CategoryId == categoryId.Value);
            }

            if (jobType.HasValue)
            {
                query = query.Where(j => j.JobType == jobType.Value);
            }

            return await query
                .OrderByDescending(j => j.PostedAt)
                .Select(j => new JobPostDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    Description = j.Description,
                    Requirements = j.Requirements,
                    Location = j.Location,
                    MinSalary = j.MinSalary,
                    MaxSalary = j.MaxSalary,
                    Currency = j.Currency,
                    JobType = j.JobType,
                    ExperienceLevel = j.ExperienceLevel,
                    IsActive = j.IsActive,
                    PostedAt = j.PostedAt,
                    ApplicationDeadline = j.ApplicationDeadline,
                    CompanyId = j.CompanyId,
                    CompanyName = j.Company != null ? j.Company.Name : string.Empty,
                    CompanyLogoUrl = j.Company != null ? j.Company.LogoUrl : null,
                    CategoryId = j.CategoryId,
                    CategoryName = j.Category != null ? j.Category.Name : string.Empty,
                    ApplicationCount = j.Applications.Count
                })
                .ToListAsync();
        }

        public async Task<JobPostDto?> GetJobByIdAsync(int id)
        {
            var j = await _context.JobPosts
                .Include(j => j.Company)
                .Include(j => j.Category)
                .Include(j => j.Applications)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (j == null) return null;

            return new JobPostDto
            {
                Id = j.Id,
                Title = j.Title,
                Description = j.Description,
                Requirements = j.Requirements,
                Location = j.Location,
                MinSalary = j.MinSalary,
                MaxSalary = j.MaxSalary,
                Currency = j.Currency,
                JobType = j.JobType,
                ExperienceLevel = j.ExperienceLevel,
                IsActive = j.IsActive,
                PostedAt = j.PostedAt,
                ApplicationDeadline = j.ApplicationDeadline,
                CompanyId = j.CompanyId,
                CompanyName = j.Company != null ? j.Company.Name : string.Empty,
                CompanyLogoUrl = j.Company != null ? j.Company.LogoUrl : null,
                CategoryId = j.CategoryId,
                CategoryName = j.Category != null ? j.Category.Name : string.Empty,
                ApplicationCount = j.Applications.Count
            };
        }

        public async Task<JobPostDto> CreateJobAsync(CreateJobPostDto dto)
        {
            var job = new JobPost
            {
                Title = dto.Title,
                Description = dto.Description,
                Requirements = dto.Requirements,
                Location = dto.Location,
                MinSalary = dto.MinSalary,
                MaxSalary = dto.MaxSalary,
                Currency = dto.Currency,
                JobType = dto.JobType,
                ExperienceLevel = dto.ExperienceLevel,
                ApplicationDeadline = dto.ApplicationDeadline,
                CompanyId = dto.CompanyId,
                CategoryId = dto.CategoryId,
                PostedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.JobPosts.Add(job);
            await _context.SaveChangesAsync();

            return await GetJobByIdAsync(job.Id) ?? new JobPostDto { Id = job.Id, Title = job.Title };
        }

        public async Task<bool> DeleteJobAsync(int id)
        {
            var job = await _context.JobPosts.FindAsync(id);
            if (job == null) return false;

            _context.JobPosts.Remove(job);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
